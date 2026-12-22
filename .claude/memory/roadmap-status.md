---
name: roadmap-status
description: Onde o desenvolvimento parou e a ordem combinada das próximas etapas (atualizado em 2026-12-23)
metadata:
  type: project
---

Ordem combinada com o usuário em 2026-12-22: morador saindo da casa → custo de construção → menu de prédios → ciclo dia/noite → Bastion → inimigo → torre → moradores com profissões.

Estado em 2026-12-23:
- Feito e commitado: morador saindo da casa, custo de construção, menu de prédios (também funciona com controle).
- Feito, ainda sem commit: ciclo dia/noite (`DayNightCycle`, `DayClock`, `TimeBanner`).
- Bastion, etapa 1, digitada pelo usuário e ainda não confirmada em teste: `HealthComponent`, `Bastion`, `HealthBar`, `GameManager` (âncora (0,-2), tecla `K` de dano em debug), `GameOverScreen` (botões Reiniciar e Sair) e `BuildManager.Place()`.
- A cena `entities/bastion.tscn` ainda usa uma textura provisória (`Fountain anim.png`). O spritesheet animado `bastion_sheet.png` (4 quadros de 64x64, 150 ms) foi gerado em 2026-12-22, mas não está mais em `assets/sprites/buildings`.
- Próximo: Bastion, etapa 2. Um inimigo nasce na borda do mapa em `NightStarted`, anda até `GameManager.Bastion` e chama `Health.Damage`. Depois, remover a tecla `K`.
- Depois: uma torre; em seguida, moradores com profissões (sprites de fazendeiro, lenhador e mineiro, e as tendas, já existem).

**Why:** evita reexplicar o progresso a cada sessão.

**How to apply:** comece conferindo `git status` e os arquivos citados. Atualize esta nota quando uma etapa terminar. Veja [[bastioncraft-game-design]] e [[user-types-code]].
