"""Process raw datasets into chunks. Placeholder."""
import json, os, glob

def main():
    raw = "datasets/raw"
    out = "datasets/processed"
    os.makedirs(out, exist_ok=True)
    print("Processing raw datasets from", raw)

if __name__ == "__main__":
    main()