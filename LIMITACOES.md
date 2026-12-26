# Limitações conhecidas

Problemas e simplificações do protótipo que devem ser corrigidos. Atualizado em 2026-12-23. Ao corrigir um item, remova-o daqui; ao aceitar uma nova simplificação, anote-a.

Prioridade: **alta** atrapalha o teste do protótipo (um dia e uma noite); **média** deve entrar antes de criar mais conteúdo; **baixa** pode esperar.

## Defesa e combate

| Prioridade | Limitação | Onde | Caminho para corrigir |
|---|---|---|---|
| Alta | Inimigos andam em linha reta e ficam presos em árvores, pedras e prédios. | `Enemy._PhysicsProcess` | Pathfinding no grid (A* com `AStarGrid2D`, usando o `GridManager`) ou `NavigationAgent2D`. |
| Alta | O jogador não ataca inimigos e não tem vida; não há morte nem renascimento no Bastion. | `Player` | Hitbox no golpe do jogador, `HealthComponent` e `HurtboxComponent` no `Player`; renascer no Bastion com penalidade (a definir). |
| Média | Inimigos não colidem entre si nem com o jogador e se sobrepõem. | `enemy.tscn` (mask) | Incluir a layer 5 na mask do inimigo e decidir a interação com o jogador (layer 3). |
| Média | Torres e outros prédios não têm vida; os inimigos só atacam o Bastion. | `Tower`, `Building`, `Enemy` | `HealthComponent` nos prédios e escolha de alvo no inimigo (o prédio que bloqueia ou o mais próximo). |
| Média | Sem feedback de dano no inimigo (nem piscar, nem barra de vida). | `Enemy` | Reaproveitar o tween do `Bastion` e o `HealthBar`. |
| Média | Inimigos mortos não dão recompensa (XP ou itens). | `Enemy`, `ProgressManager` | No `Died`, chamar `AddExperience` e/ou soltar `ItemDrop`. |
| Média | Ao amanhecer, os inimigos somem instantaneamente. | `EnemySpawner.OnDayStarted` | Fazê-los fugir ou morrer com efeito. |
| Média | Um só tipo de inimigo e ondas lineares (`base + 2 por noite`). | `EnemySpawner` | `EnemyData`/`WaveData` como Resources, com a cena dentro, como em `BuildingData`. |
| Baixa | Se não achar célula livre na borda em 10 tentativas, o inimigo é perdido sem aviso e a onda fica menor. | `EnemySpawner.TryGetSpawnCell` | Recolocar na fila (`_pending++`) ou registrar `GD.PushWarning`. |
| Baixa | O inimigo só causa dano enquanto empurra o Bastion (detecção por slide collision). | `Enemy` | Aceitável por ora; com pathfinding, trocar por uma `Area2D` de ataque. |
| Baixa | A flecha é teleguiada e sempre acerta; pode acertar duas hurtboxes no mesmo frame; Z Index fixo em 1. | `Projectile` | Flag `_hit`; separar layers de hurtbox por time (inimigos e aliados) antes de existirem hurtboxes aliadas. |
| Baixa | A torre mira o inimigo mais perto dela, não o mais perigoso (o mais perto do Bastion). | `Tower.FindClosestEnemy` | Ordenar pela distância ao Bastion. |
| Baixa | O Bastion não se regenera nem pode ser reparado. | `HealthComponent`, `Bastion` | Método `Heal` e reparo com recursos, de dia. |

## Construção

| Prioridade | Limitação | Onde | Caminho para corrigir |
|---|---|---|---|
| Alta | A área da torre (`Size = 3x3`, 48 px) é mais estreita que o sprite (62 px); a torre invade células vizinhas. | `resources/buildings/tower.tres` | `Size = (4, 3)` ou recorte mais justo do atlas. |
| Média | Dá para construir em cima de animais, moradores e inimigos, que ficam presos dentro da colisão. Só a célula do jogador é bloqueada. | `BuildManager.CanPlace` | Consultar a física (`PhysicsDirectSpaceState2D.IntersectShape`) na área antes de construir. |
| Média | Dá para construir sobre solo arado, porque células aradas não ocupam o grid (só plantas ocupam). Provável origem dos quadrados laranja sob a torre. | `FarmManager`, `BuildManager.CanPlace` | Tratar solo arado como bloqueio na construção ou limpar o `SoilLayer` da área ao construir. |
| Média | Não há como demolir ou mover prédios, nem reembolso. | `BuildManager` | Ação de demolir que chama `QueueFree` (o grid já se limpa em `TreeExiting`) e devolve parte do custo. |
| Baixa | O `HarvestableSpawner` depende de rodar depois do `GameManager` (ordem dos nodes na `main.tscn`) para não colocar árvores sobre o Bastion. | `world/main.tscn` | Mover a criação do Bastion para antes, de forma explícita, ou o spawner consultar uma área reservada. |

## Moradores

| Prioridade | Limitação | Onde | Caminho para corrigir |
|---|---|---|---|
| Média | Moradores nascem da casa e ficam parados em `idle`; não trabalham. | `Villager` | Etapa "moradores com profissões" do roteiro. |

## Mundo e progresso

| Prioridade | Limitação | Onde | Caminho para corrigir |
|---|---|---|---|
| Média | Árvores e pedras não renascem; os recursos do mapa acabam. | `HarvestableSpawner` | Renascer no início do dia, longe do jogador e dos prédios. |
| Baixa | Sem lotes compráveis, perigos no mapa, save ou menu principal. | — | Etapas seguintes do roteiro. |
| Baixa | A tela de fim de jogo só reinicia a cena ou fecha o jogo. | `GameOverScreen` | Menu principal e estatísticas da partida. |

## Projeto e configuração

| Prioridade | Limitação | Onde | Caminho para corrigir |
|---|---|---|---|
| Média | Licenças a confirmar: `tiny-rpg-characters`, `top-down-crystals` e o novo `free-archer-towers-pixel-art-for-tower-defense`, que ainda não está nos créditos. | `README.md`, `assets/` | Conferir a licença de cada pacote e atualizar os créditos. |
| Baixa | `_cycleLength` está em 120 s na `main.tscn` (o padrão do script é 240 s). Confirmar se é o valor desejado ou um ajuste de teste. | `world/main.tscn` | Definir o valor final no balanceamento. |
| Baixa | `.idea/` não está no `.gitignore` (aparece como não rastreado); `.build/` só é ignorado pelo `.git/info/exclude` local. | `.gitignore` | Adicionar `.idea/` e `.build/`. |
| Baixa | `BastionCraft.csproj` referencia a pasta `scenes\`, que não existe; `BastionCraft.csproj.old` está solto na raiz. | Raiz | Remover a referência e o arquivo antigo. |
