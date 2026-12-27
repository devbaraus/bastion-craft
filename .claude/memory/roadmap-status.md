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
- Bastion, etapa 1, feita e testada (sem commit): `HealthComponent`, `Bastion`, `HealthBar`, `GameManager` (âncora (0,-2), tecla `K` de dano em debug), `GameOverScreen` (botões Reiniciar e Sair) e `BuildManager.Place()`.
- A cena `entities/bastion.tscn` ainda usa uma textura provisória (`Fountain anim.png`). O spritesheet animado `bastion_sheet.png` (4 quadros de 64x64, 150 ms) foi gerado em 2026-12-22, mas não está mais em `assets/sprites/buildings`.
- Bastion, etapa 2, feita (sem commit): `Enemy` (layer 5 `enemy`, anda reto até o Bastion, dano por `Timer`, grupo `enemies`), `EnemySpawner` (ondas em `NightStarted`, some em `DayStarted`), `HurtboxComponent` (Area2D na layer 6 `hurtbox`). Tecla `K` removida.
- Em andamento (entregue em 2026-12-23): torre. `Tower : Building` com Area2D de alcance (mask 5), `Timer` de disparo e `Projectile` (hitbox Area2D, mask 6) teleguiado que chama `HurtboxComponent.TakeHit`.
- Torre e canteiro de obras feitos (2026-12-26): prédios nascem em construção (`Building.StartConstruction`, `AddWork`, `IsConstructed`, `BuildingData.BuildWork`), jogador usa `Tool.Hammer` (sprite `assets/sprites/tools/hammer_64x32.png`, derivado da SnowHex).
- Em andamento: pathfinding dos inimigos com `AStarGrid2D` no `GridManager` (ocupantes `PhysicsBody2D` viram células sólidas).
- Limitações conhecidas e priorizadas ficam em `LIMITACOES.md`.
- Depois: moradores com profissões (sprites de fazendeiro, lenhador e mineiro, e as tendas, já existem).

**Why:** evita reexplicar o progresso a cada sessão.

**How to apply:** comece conferindo `git status` e os arquivos citados. Atualize esta nota quando uma etapa terminar. Veja [[bastioncraft-game-design]] e [[user-types-code]].
