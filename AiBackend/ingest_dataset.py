import json
from pathlib import Path

import chromadb
from sentence_transformers import SentenceTransformer

from config import(
    DATA_PATH,
    CHROMA_PATH,
    COLLECTION_NAME,
    EMBED_MODEL,
)


def ingest():
    if not DATA_PATH.is_file():
        raise FileNotFoundError(f"Không tìm thấy dữ liệu: {DATA_PATH}")

    records = []

    with DATA_PATH.open("r", encoding="utf-8-sig") as file:
        for line_number, line in enumerate(file, start=1):
            if not line.strip():
                continue

            item = json.loads(line)

            if not item.get("chunk_id") or not item.get("text", "").strip():
                raise ValueError(
                    f"Dòng {line_number} thiếu chunk_id hoặc text"
                )

            records.append(item)

    if not records:
        raise ValueError("Tệp dữ liệu không có đoạn văn bản nào.")

    ids = [str(item["chunk_id"]) for item in records]
    if len(ids) != len(set(ids)):
        raise ValueError("Dữ liệu có chunk_id trùng nhau.")

    print(f"Đã đọc {len(records)} đoạn tài liệu.")
    print("Đang nạp mô hình embedding...")

    embedder = SentenceTransformer(EMBED_MODEL)

    client = chromadb.PersistentClient(path=CHROMA_PATH)
    collection = client.get_or_create_collection(
        name=COLLECTION_NAME,
        metadata={"hnsw:space": "cosine"},
    )

    batch_size = 32

    for start in range(0, len(records), batch_size):
        batch = records[start:start + batch_size]
        texts = [item["text"] for item in batch]

        embeddings = embedder.encode(
            texts,
            normalize_embeddings=True,
            batch_size=8,
        ).tolist()

        metadatas = [
            {
                "source": str(item.get("title") or "Không rõ"),
                "dataset": str(item.get("source") or ""),
                "passage_id": str(item.get("source_passage_id") or ""),
                "chunk_index": int(item.get("word_start", 0)),
            }
            for item in batch
        ]

        collection.upsert(
            ids=[str(item["chunk_id"]) for item in batch],
            documents=texts,
            embeddings=embeddings,
            metadatas=metadatas,
        )

        completed = min(start + batch_size, len(records))
        print(f"Đã lưu {completed}/{len(records)} đoạn.")

    print(
        f"Hoàn tất! Collection '{COLLECTION_NAME}' "
        f"có {collection.count()} đoạn."
    )


if __name__ == "__main__":
    ingest()