from pathlib import Path

PROJECT_DIR = Path(__file__).resolve().parent.parent
DATA_DIR = PROJECT_DIR / "data" / "submission_v3"
CHUNK_SIZE = 200
TOP_K = 3

DATA_PATH = DATA_DIR / f"chunks_w{CHUNK_SIZE}.jsonl"

CHROMA_PATH = str(PROJECT_DIR / "chroma_nlp21")
COLLECTION_NAME = f"nlp21_w{CHUNK_SIZE}"

#Mô hình
EMBED_MODEL = ("sentence-transformers/paraphrase-multilingual-MiniLM-L12-v2")
LLM_MODEL = "llama3.2:1b"

GENERATION_OPTIONS = {
    'temperature': 0,
    'seed': 42,
    'num_predict': 128,
    'num_ctx': 4096,
}