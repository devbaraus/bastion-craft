---
name: step-completion-rule
description: Se o usuário passa para outra etapa sem pedir correção, a etapa anterior está completa e testada
metadata:
  type: feedback
---

Quando eu entrego os scripts de uma etapa e o usuário segue para a próxima sem pedir correção, considere a etapa anterior completa e testada. Não peça confirmação de teste antes de avançar.

**Why:** o usuário pediu isso em 2026-12-23 ("Sempre que você me der os scripts e eu já passar para outra etapa sem pedir qualquer correção considere que a etapa foi completada e testada").

**How to apply:** marque a etapa como feita em [[roadmap-status]] e siga direto para a próxima. Mesmo assim, releia os arquivos reais antes de entregar código novo ([[user-types-code]]).
