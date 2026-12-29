"""Amharic text normalization (adapted from Ethiopian-Legal-Answer-RAG)."""
import re

def normalize_amharic(text: str) -> str:
    text = re.sub('[ሐሑሒሓሔሕሖ]', 'ሃ', text)
    text = re.sub('[ኀኁኂኃኄኅኈ]', 'ሃ', text)
    text = re.sub('[ሠሡሢሣሤሥሦ]', 'ሳ', text)
    return text

def clean_text(text: str) -> str:
    return re.sub(r'\s+', ' ', text).strip()

def amharic_word_tokenize(text: str):
    return text.split()

AMHARIC_STOPWORDS = ['ነው', 'እና', 'ወደ']