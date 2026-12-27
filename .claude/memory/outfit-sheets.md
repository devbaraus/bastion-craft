---
name: outfit-sheets
description: Roupas modulares do personagem usam base_body_with_text.png (512x704, 22 linhas de 64x32) como referência de layout
metadata:
  type: project
---

Desde 2026-12-27, as roupas modulares em `assets/sprites/characters/outfits/` são geradas sobre `base_character.png` (corpo sem mãos), cujas linhas estão rotuladas em `base_body_with_text.png`. O usuário pediu: "agora em diante use o base_body_with_text para criar os outfits" e "não desenhe as mãos".

Linhas (quadros 64x32, 8 colunas): 0 attacking, 1 chopping, 2 mining, 3 hoeing, 4 harvesting, 5 watering, 6 digging, 7-9 fishing, 10 idle, 11 walk, 12-13 death 1, 14-15 death 2, 16 hurt, 17-19 sitting, 20 hammering, 21 planting. As linhas 20 e 21 foram criadas por Claude: hammering copia o golpe de mining; planting agacha a partir do idle.

**Why:** cada peça de roupa é um sheet do mesmo tamanho, sobreposto ao corpo; mudar o layout desalinha todas as peças.

**How to apply:** ao criar ou ajustar uma roupa, ou acrescentar uma animação, mantenha o mesmo layout e gere de novo todas as peças. Não desenhe mãos nas roupas; elas ficam em `base_hands.png`, com o mesmo layout de 22 linhas. As linhas 20 e 21 dele foram criadas por Claude: a 20 copia as mãos de mining; na 21, a mão da frente segura o saquinho de `tools/seeds_*`. O antigo `base_body.png` (512x320) e a pasta `outfits hands/` são do layout anterior.
