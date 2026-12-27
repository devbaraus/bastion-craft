---
name: asset-autosave
description: Assets gerados (sprites, tiles) podem ser salvos direto no projeto como PNG, sem pedir aprovação da prévia
metadata:
  type: feedback
---

Toda geração de asset pode ser salva automaticamente no projeto, em formato PNG (um arquivo por sprite, dentro de `assets/sprites/<categoria>/`).

**Why:** o usuário disse em 2026-12-27: "Toda geração de asset pode ser salva automaticamente, utilize o formato png". Isso dispensa a etapa de "prévia primeiro, arquivos só após aprovação" da skill codixel.

**How to apply:** ao criar sprites, grave os PNGs finais direto no projeto e mostre a prévia junto; continue aceitando ajustes depois. Exemplo: minérios em `assets/sprites/ores/{iron,gold,diamond}_{1..5}.png` (16x16, base na última linha). Siga a estética do guia Pixel Plains.
