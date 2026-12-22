---
name: bastioncraft-game-design
description: Decisões de design do BastionCraft (city builder + defesa, inspirado em Foundation, Forager e Minecraft)
metadata:
  type: project
---

Decidido pelo usuário em 2026-12-21:
- Jogador controla um personagem (coleta, constrói) e aos poucos delega a moradores.
- Prédios prontos posicionados no grid (não bloco a bloco).
- Moradores são trabalhadores simples: emprego e ciclo coletar/transportar/produzir, sem necessidades.
- Ameaça principal: ondas de ataque à noite (ciclo dia/noite); também há perigos no mapa.
- Mapa finito em lotes comprados, como em Forager.
- Derrota: núcleo central (Bastion) destruído encerra a partida.
- Mapa centralizado na origem, com células negativas e positivas.
- O personagem luta e também constrói defesas.
- Ao morrer, renasce no Bastion com alguma penalidade (qual, ainda em aberto).
- Sem vitória final: a meta é construir, criar sua nação e durar o máximo possível.
- Ações do jogador no chão: cavar, plantar, colher e construir (além de bater em árvores e pedras).

**Why:** define a arquitetura e evita escopo de mundo infinito, simulação completa e construção por blocos.
**How to apply:** orientar sugestões por estas escolhas; questionar features que as contrariem. Ver [[user-experience]].
