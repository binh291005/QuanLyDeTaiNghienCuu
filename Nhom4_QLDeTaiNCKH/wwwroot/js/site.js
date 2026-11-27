(() => {
    'use strict';
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const normalizePath = path => path.toLowerCase().replace(/\/index\/?$/, '').replace(/\/$/, '') || '/';
    const current = normalizePath(location.pathname);
    const setActive = (link, active) => {
        link.classList.toggle('active', active);
        if (active) link.setAttribute('aria-current', 'page');
        else link.removeAttribute('aria-current');
    };
    const updateNavigation = () => {
        document.querySelectorAll('a.nav-link-custom:not(.dropdown-toggle), .staff-link').forEach(link => {
            const url = new URL(link.href);
            const path = normalizePath(url.pathname);
            const hasFragmentPeer = !url.hash && Array.from(link.parentElement.parentElement.querySelectorAll('a[href]'))
                .some(peer => { const other = new URL(peer.href); return normalizePath(other.pathname) === path && other.hash && other.hash === location.hash; });
            const active = (current === path || (path === '/detai' && current === '/') || (path !== '/thongke' && current.startsWith(path + '/')))
                && (url.hash ? location.hash === url.hash : !hasFragmentPeer);
            setActive(link, active);
        });
    };
    document.querySelectorAll('[data-ai-form]').forEach(form => {
        const question = form.querySelector('textarea[name="Question"]');
        const count = document.getElementById('ai-question-count');
        const loading = form.querySelector('[data-ai-loading]');
        if (question && count) {
            const updateCount = () => { count.textContent = `${question.value.length}/1000`; };
            question.addEventListener('input', updateCount);
            updateCount();
        }
        form.addEventListener('submit', event => {
            const valid = form.checkValidity() && (!window.jQuery || !window.jQuery.fn.valid || window.jQuery(form).valid());
            if (!valid || event.defaultPrevented) return;
            if (loading) loading.hidden = false;
            form.setAttribute('aria-busy', 'true');
        });
        window.addEventListener('pageshow', () => {
            if (loading) loading.hidden = true;
            form.removeAttribute('aria-busy');
        });
    });
    updateNavigation();
    window.addEventListener('hashchange', updateNavigation);
    document.querySelectorAll('.dropdown-menu a.dropdown-item[href]').forEach(link => {
        const path = normalizePath(new URL(link.href).pathname);
        const active = current === path || (path !== '/thongke' && current.startsWith(path + '/'));
        if (!active) return;
        link.classList.add('active');
        link.setAttribute('aria-current', 'page');
        link.closest('.dropdown')?.querySelector('.dropdown-toggle')?.classList.add('active');
    });
    const navigation = document.getElementById('navbarMain');
    if (navigation && window.bootstrap?.Collapse) {
        navigation.querySelectorAll('a.nav-link, .dropdown-item').forEach(link => link.addEventListener('click', () => {
            if (link.matches('[data-bs-toggle="dropdown"]')) return;
            if (window.matchMedia('(max-width: 1399.98px)').matches && navigation.classList.contains('show')) {
                window.bootstrap.Collapse.getOrCreateInstance(navigation).hide();
            }
        }));
    }
    const header = document.querySelector('body > header');
    document.querySelectorAll('.table-responsive').forEach(region => {
        region.setAttribute('tabindex', '0');
        region.setAttribute('role', 'region');
        if (!region.hasAttribute('aria-label')) region.setAttribute('aria-label', 'Bảng dữ liệu, cuộn ngang để xem thêm');
    });
    if (header && 'ResizeObserver' in window) {
        new ResizeObserver(() => document.documentElement.style.setProperty('--header-height', `${header.offsetHeight}px`)).observe(header);
    }
    document.querySelectorAll('[data-password-toggle]').forEach(button => button.addEventListener('click', () => {
        const input = document.getElementById(button.getAttribute('aria-controls'));
        if (!input) return;
        const visible = input.type === 'password';
        input.type = visible ? 'text' : 'password';
        button.setAttribute('aria-pressed', String(visible));
        button.setAttribute('aria-label', visible ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
        button.querySelector('i')?.classList.toggle('fa-eye-slash', visible);
    }));
    if (!reduced && 'IntersectionObserver' in window) {
        const observer = new IntersectionObserver(entries => entries.forEach(entry => {
            if (entry.isIntersecting) { entry.target.classList.replace('reveal-ready', 'revealed'); observer.unobserve(entry.target); }
        }), { threshold: 0.06 });
        document.querySelectorAll('.topic-card, .metric-card, .filter-card').forEach((card, i) => {
            card.classList.add('reveal-ready'); card.style.transitionDelay = `${(i % 3) * 70}ms`; observer.observe(card);
        });
    }
    document.querySelectorAll('[data-counter]').forEach(el => {
        const target = Number(el.dataset.counter);
        if (reduced || !Number.isFinite(target)) return;
        const start = performance.now();
        const tick = now => {
            const f = Math.min((now - start) / 900, 1);
            el.textContent = Math.round(target * (1 - Math.pow(1 - f, 3))).toLocaleString('vi-VN');
            if (f < 1) requestAnimationFrame(tick);
        }; requestAnimationFrame(tick);
    });
    const back = document.querySelector('.back-to-top');
    if (back) {
        const update = () => { back.hidden = window.scrollY < 450; };
        window.addEventListener('scroll', update, { passive: true });
        back.addEventListener('click', () => window.scrollTo({ top: 0, behavior: reduced ? 'instant' : 'smooth' })); update();
    }
    document.querySelectorAll('form[data-confirm]').forEach(form => form.addEventListener('submit', event => {
        const valid = form.checkValidity() && (!window.jQuery || !window.jQuery.fn.valid || window.jQuery(form).valid());
        if (!valid) return;
        if (!window.confirm(form.dataset.confirm)) event.preventDefault();
    }));
    document.querySelectorAll('form[method="post"]:not([data-chat-form])').forEach(form => form.addEventListener('submit', event => {
        if (form.dataset.submitting === 'true') { event.preventDefault(); return; }
        if (event.defaultPrevented || !form.checkValidity() || (window.jQuery && window.jQuery.fn.valid && !window.jQuery(form).valid())) return;
        // Keep the submitter enabled until the browser constructs the POST payload.
        // Disabling here drops its name/value (for example the selected action).
        form.dataset.submitting = 'true';
        queueMicrotask(() => {
            if (event.defaultPrevented) { delete form.dataset.submitting; return; }
            form.setAttribute('aria-busy', 'true');
            event.submitter?.classList.add('submit-loading');
            event.submitter?.setAttribute('aria-disabled', 'true');
        });
    }));
    window.addEventListener('pageshow', () => document.querySelectorAll('form[data-submitting]').forEach(form => {
        delete form.dataset.submitting;
        form.removeAttribute('aria-busy');
    }));
    window.addEventListener('pageshow', () => document.querySelectorAll('.submit-loading').forEach(button => {
        button.classList.remove('submit-loading');
        button.removeAttribute('aria-busy');
        button.removeAttribute('aria-disabled');
        button.disabled = false;
    }));
})();
