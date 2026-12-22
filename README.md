# BastionCraft

City builder 2D em pixel art com exploração, coleta e defesa, feito em Godot com C#. O projeto está no início e ainda não é um jogo completo.

> De dia, explore, colete e construa. À noite, defenda o Bastion. Se ele cair, a partida acaba.

## O jogo

Você controla um personagem em um mundo visto de cima. Começa fazendo tudo à mão e, aos poucos, delega o trabalho aos moradores da sua nação. Não há vitória final: a meta é construir, crescer e durar o maior tempo possível.

**Ciclo principal:** coletar → construir → delegar → defender → comprar terra → coletar mais.

### Inspirações

| Jogo | O que inspira |
|---|---|
| Forager | Personagem, coleta, prédios no grid e compra de lotes |
| Foundation | Moradores que trabalham e transportam recursos |
| Minecraft | Terreno gerado, ferramentas e perigo à noite |

### Mecânicas planejadas

- **Personagem:** coleta, cava, planta, colhe, constrói e luta. Ao morrer, renasce no Bastion com uma penalidade ainda a definir.
- **Construção:** prédios prontos, posicionados no grid.
- **Moradores:** trabalhadores simples, que coletam, transportam e produzem. Não têm necessidades nem felicidade.
- **Dia e noite:** o dia serve para se preparar; à noite, ondas de inimigos atacam.
- **Exploração:** também há perigos espalhados pelo mapa.
- **Mundo:** mapa finito, gerado com noise e dividido em lotes que o jogador compra.
- **Derrota:** o Bastion, núcleo da cidade, é destruído.

## Roteiro

- [x] Mapa gerado com noise e grid
- [x] Personagem com movimento, animação e câmera
- [x] Seleção de alvo e golpes em árvores e pedras
- [x] Ferramentas: cavar, plantar e colher
- [x] Itens, mochila, XP e upgrades
- [x] Construção no grid, com custo e menu de prédios
- [x] Casa de moradores, que cria um morador ao ser construída
- [ ] Defesa (em andamento)
  - [x] Ciclo dia/noite, com relógio no HUD
  - [x] Bastion com vida, barra de vida e tela de fim de jogo
  - [ ] Um inimigo que ataca o Bastion à noite
  - [ ] Uma torre
- [ ] Moradores: profissões (fazendeiro, lenhador, mineiro), uma serraria e um depósito
- [ ] Compra de lotes e perigos no mapa
- [ ] Save, menus, balanceamento e mais conteúdo

O protótipo vai até a etapa de defesa. O objetivo dele é responder se um dia e uma noite são divertidos, antes de criar mais conteúdo.

## Como rodar

Você precisa do Godot **na edição .NET** e do SDK do .NET. As versões estão em `BastionCraft.csproj` (hoje, Godot 4.8 e .NET 10).

1. Importe `project.godot` no Godot.
2. Compile o projeto (**Build**).
3. Rode o projeto (`F5`).

### Controles

| Ação | Teclado | Controle |
|---|---|---|
| Andar | `WASD` ou setas | Analógico esquerdo ou direcional |
| Usar | `E` ou clique esquerdo | Botão inferior (A / ✕) |
| Menu de prédios | `B` | Botão superior (Y / △) |
| Cancelar | `Esc` | Botão direito (B / ○) |
| Dano no Bastion (só em debug) | `K` | — |

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `assets/` | Sprites, áudio e fontes |
| `entities/` | Cenas de personagem, morador, animais, árvores, pedras, plantas e prédios |
| `scripts/` | Scripts das entidades, componentes (`HealthComponent`, `StorageComponent`), resources de dados e `Events.cs`, com os delegates de eventos |
| `systems/` | Grid, geração do mapa, construção, fazenda, progresso, ciclo dia/noite e `GameManager` |
| `resources/` | Dados de prédios, itens, plantas, tilesets e o tema da UI |
| `ui/` | HUD, menu de prédios, relógio, barra de vida e tela de fim de jogo |
| `world/` | Cena principal (`main.tscn`) |
| `.claude/` | Skill de tutor e memória do projeto para agentes |
| `data/`, `autoload/`, `addons/` | Reservadas, ainda vazias |

A arquitetura e as convenções de código estão em [AGENTS.md](AGENTS.md).

## Créditos e licenças dos assets

- **SnowHex (Jose Javier):** Pixel Plains, Dungeon Gathering e Harvest Summer. [snowhex.itch.io](https://snowhex.itch.io)
- **Kenney:** Cursor Pack, CC0. [kenney.nl](https://www.kenney.nl)
- **CraftPix:** arbustos e árvores top-down, conforme a [licença da CraftPix](https://craftpix.net/file-licenses/)
- **Próprios do projeto:** os sprites em `assets/sprites/characters`, `buildings`, `animals` e `crops`, desenhados para o BastionCraft
- **A confirmar:** origem e licença de `tiny-rpg-characters` e `top-down-crystals`

As licenças dos pacotes da SnowHex proíbem redistribuir os assets, mesmo modificados. **Não publique este repositório com a pasta `assets/` incluída** sem antes verificar a licença de cada pacote.
