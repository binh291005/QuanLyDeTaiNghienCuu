(() => {
    'use strict';
    const widget = document.querySelector('[data-chat-widget]');
    if (!widget) return;
    const panel = widget.querySelector('.chat-panel');
    const messages = widget.querySelector('[data-chat-messages]');
    const form = widget.querySelector('[data-chat-form]');
    const input = form?.querySelector('textarea');
    const status = widget.querySelector('[data-chat-status]');
    const send = form?.querySelector('[type="submit"]');
    const stop = widget.querySelector('[data-chat-stop]');
    const openers = document.querySelectorAll('[data-chat-open]');
    const key = `research-chat:context-v5:${widget.dataset.chatUser}`;
    let history = [];
    let controller = null;
    let returnFocus = null;
    const scrollToEnd = () => { messages.scrollTop = messages.scrollHeight; };
    const save = () => {
        try { sessionStorage.setItem(key, JSON.stringify({ open: !panel.hidden, messages: history.slice(-16) })); } catch { /* Storage may be disabled. */ }
    };
    const setOpen = (open, focus = true) => {
        panel.hidden = !open;
        openers.forEach(button => button.setAttribute('aria-expanded', String(open)));
        if (open) {
            const navigation = document.getElementById('navbarMain');
            if (navigation?.classList.contains('show') && window.bootstrap?.Collapse)
                window.bootstrap.Collapse.getOrCreateInstance(navigation).hide();
            scrollToEnd();
            if (focus) (input || panel.querySelector('[data-chat-close]')).focus();
        } else if (focus) (returnFocus || widget.querySelector('[data-chat-open]')).focus();
        save();
    };
    openers.forEach(button => button.addEventListener('click', () => { returnFocus = button; setOpen(true); }));
    widget.querySelector('[data-chat-close]').addEventListener('click', () => setOpen(false));
    panel.addEventListener('keydown', event => {
        if (event.key === 'Escape') { event.preventDefault(); setOpen(false); }
    });
    const append = (entry, persist = true) => {
        const bubble = document.createElement('div');
        bubble.className = `chat-message chat-message-${entry.role === 'user' ? 'user' : entry.role === 'error' ? 'error' : 'assistant'}`;
        const text = document.createElement('p');
        text.textContent = entry.text;
        bubble.append(text);
        if (Array.isArray(entry.links) && entry.links.length) {
            const links = document.createElement('div');
            links.className = 'chat-links';
            entry.links.slice(0, 6).forEach(link => {
                if (typeof link.url !== 'string' || !link.url.startsWith('/') || link.url.startsWith('//') || link.url.includes('\\')) return;
                const url = new URL(link.url, location.origin);
                if (url.origin !== location.origin) return;
                const anchor = document.createElement('a');
                anchor.href = url.href;
                anchor.textContent = link.label;
                links.append(anchor);
            });
            bubble.append(links);
        }
        if (entry.mode) {
            const mode = document.createElement('small');
            mode.textContent = entry.mode;
            bubble.append(mode);
        }
        messages.append(bubble);
        while (messages.children.length > 24) messages.children[1].remove();
        scrollToEnd();
        if (persist) { history.push(entry); history = history.slice(-16); save(); }
    };
    try {
        // Remove another account's conversation on shared computers after logout/sign-in.
        Object.keys(sessionStorage).filter(name => name.startsWith('research-chat:') && name !== key).forEach(name => sessionStorage.removeItem(name));
        const saved = JSON.parse(sessionStorage.getItem(key) || 'null');
        if (saved && Array.isArray(saved.messages) && form) {
            history = saved.messages.filter(entry => ['user', 'assistant', 'error'].includes(entry.role) && typeof entry.text === 'string').slice(-16);
            history.forEach(entry => append(entry, false));
            if (history.at(-1)?.role === 'user') append({ role: 'error', text: 'Câu hỏi trước chưa hoàn tất. Bạn có thể gửi lại.' });
        }
        if (saved?.open || new URLSearchParams(location.search).get('chat') === 'open') setOpen(true, false);
    } catch { /* Continue with a fresh chat if stored data is unavailable. */ }
    if (!form) return;
    const setBusy = busy => {
        send.disabled = busy;
        stop.hidden = !busy;
        status.hidden = !busy;
        status.textContent = busy ? 'AI đang phân tích câu hỏi và dữ liệu NCKH…' : '';
        form.setAttribute('aria-busy', String(busy));
        widget.querySelector('[data-chat-clear]').disabled = busy;
        widget.querySelectorAll('[data-chat-question]').forEach(button => { button.disabled = busy; });
    };
    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (controller) return;
        const question = input.value.trim();
        if (question.length < 2 || question.length > 1000) { input.setCustomValidity('Nhập câu hỏi từ 2 đến 1000 ký tự.'); input.reportValidity(); return; }
        input.setCustomValidity('');
        const context = history.filter(entry => entry.role === 'user' || entry.role === 'assistant').slice(-4);
        append({ role: 'user', text: question });
        const body = new FormData(form);
        body.set('Question', question);
        context.forEach((entry, index) => {
            body.set(`History[${index}].Role`, entry.role);
            body.set(`History[${index}].Content`, entry.text.slice(0, 2000));
        });
        input.value = '';
        controller = new AbortController();
        let timedOut = false;
        const timer = setTimeout(() => { timedOut = true; controller?.abort(); }, Number(widget.dataset.chatTimeout) || 95000);
        setBusy(true);
        try {
            const response = await fetch(form.action, { method: 'POST', body, signal: controller.signal, credentials: 'same-origin', headers: { Accept: 'application/json' } });
            if (response.redirected || response.status === 401 || response.status === 403) {
                append({ role: 'error', text: 'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.', links: [{ label: 'Đăng nhập', url: '/Account/Login' }] });
                return;
            }
            if (!response.headers.get('content-type')?.includes('application/json')) throw new Error('Chưa gửi được câu hỏi. Hãy tải lại trang rồi thử lại.');
            const reply = await response.json();
            if (!response.ok) throw new Error(reply.error || 'Trợ lý tạm thời chưa sẵn sàng. Vui lòng thử lại.');
            if (typeof reply.answer !== 'string' || !reply.answer.trim()) throw new Error('Chưa có câu trả lời phù hợp. Bạn thử diễn đạt lại nhé.');
            append({ role: 'assistant', text: reply.answer, links: reply.links, mode: reply.mode });
        } catch (error) {
            append({ role: 'error', text: error.name === 'AbortError' ? (timedOut ? 'Phản hồi quá lâu. Bạn thử câu hỏi ngắn hơn nhé.' : 'Đã dừng câu hỏi. Bạn có thể gửi câu hỏi khác.') : error.message || 'Không kết nối được. Vui lòng thử lại.' });
            if (!input.value) input.value = question;
        } finally {
            clearTimeout(timer);
            controller = null;
            setBusy(false);
            if (!panel.hidden && document.activeElement === send) input.focus();
        }
    });
    input.addEventListener('input', () => input.setCustomValidity(''));
    input.addEventListener('keydown', event => {
        if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) { event.preventDefault(); if (!controller) form.requestSubmit(); }
    });
    widget.querySelectorAll('[data-chat-question]').forEach(button => button.addEventListener('click', () => {
        input.value = button.dataset.chatQuestion;
        input.setCustomValidity('');
        form.requestSubmit();
    }));
    stop.addEventListener('click', () => controller?.abort());
    widget.querySelector('[data-chat-clear]').addEventListener('click', () => {
        if (controller) return;
        history = [];
        while (messages.children.length > 1) messages.lastElementChild.remove();
        save(); input.focus();
    });
    window.addEventListener('pagehide', () => controller?.abort());
})();
