# Language Models

This directory contains model assets used by the AI engine.

## Current Configuration

The AI engine currently uses **Google Gemini** as its cloud-based Large Language Model (LLM), accessed through the API key configured in the `.env` file.

No local LLM weights are currently required or downloaded.

## Embedding Model

The project uses **BAAI/bge-m3** for text embeddings and semantic retrieval.

Location:

`models/embeddings/bge-m3/`

## Future Local LLM Support

The `models/` directory is reserved for potential future local LLM deployments.

If a local LLM is configured in the future, its weights and configuration files can be stored here.

**Note:** Do not commit large model weights or API secrets to Git.
