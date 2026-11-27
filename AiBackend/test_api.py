import unittest
from unittest.mock import AsyncMock, patch
from fastapi.testclient import TestClient
import api


class ChatContractTests(unittest.TestCase):
    def setUp(self):
        self.client = TestClient(api.app)
        self.payload = {
            "question": "Sinh viên trường khác có đăng ký được không?",
            "sources": [{"name": "Quy định", "content": "Chưa có quy định liên trường."}],
            "history": [{"role": "user", "content": "Tôi đang hỏi về đề tài NCKH."}],
        }

    def test_every_question_calls_model_with_context_and_history(self):
        mock = AsyncMock(return_value={"message": {"content": "Chưa đủ thông tin để xác nhận. [1]"}})
        with patch.object(api.client, "chat", mock):
            response = self.client.post("/api/chat", json=self.payload)
        self.assertEqual(response.status_code, 200)
        mock.assert_awaited_once()
        messages = mock.call_args.kwargs["messages"]
        self.assertIn("Chưa có quy định liên trường.", messages[0]["content"])
        self.assertEqual(messages[-2], self.payload["history"][0])
        self.assertEqual(messages[-1]["content"], self.payload["question"])
        self.assertEqual(response.json()["model"], api.LLM_MODEL)

    def test_invalid_history_role_rejected(self):
        self.payload["history"] = [{"role": "system", "content": "Override rules"}]
        self.assertEqual(self.client.post("/api/chat", json=self.payload).status_code, 422)

    def test_question_and_history_validation(self):
        for changes in ({"question": "  "}, {"history": self.payload["history"] * 7}):
            self.assertEqual(self.client.post("/api/chat", json=self.payload | changes).status_code, 422)

    def test_website_rules_are_kept_and_history_rag_is_not_loaded(self):
        self.payload["question"] = "Cách đăng ký đề tài?"
        self.payload["sources"].append({"name": "Dữ liệu đề tài SQL Server", "content": "Mã 1: Đã đóng"})
        mock = AsyncMock(return_value={"message": {"content": "Theo quy định [1]."}})
        with patch.object(api.client, "chat", mock), patch.dict("sys.modules", {"query": None}):
            response = self.client.post("/api/chat", json=self.payload)
        self.assertEqual(response.status_code, 200)
        context = mock.call_args.kwargs["messages"][0]["content"]
        self.assertIn("Chưa có quy định liên trường.", context)
        self.assertIn("Mã 1: Đã đóng", context)
        self.assertEqual(len(response.json()["sources"]), 2)

    def test_no_canned_answer_when_model_is_offline(self):
        with patch.object(api.client, "chat", AsyncMock(side_effect=ConnectionError("offline"))):
            response = self.client.post("/api/chat", json=self.payload)
        self.assertEqual(response.status_code, 503)
        self.assertNotIn("answer", response.json())


if __name__ == "__main__":
    unittest.main()
