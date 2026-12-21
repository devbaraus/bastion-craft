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
- [ ] Seleção de alvo e golpes em árvores e pedras (em andamento)
- [ ] Ferramentas: cavar, plantar e colher
- [ ] Itens e inventário
- [ ] Construção no grid, com custo
- [ ] Defesa: Bastion, ciclo dia/noite, um inimigo e uma torre
- [ ] Moradores: um trabalhador, uma serraria e um depósito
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
| Usar | `E` | Botão inferior (A / ✕) |

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `assets/` | Sprites, áudio e fontes |
| `entities/` | Cenas do personagem, árvores e outros objetos |
| `scripts/` | Scripts das entidades |
| `systems/` | Grid, geração do mapa e outros sistemas |
| `world/` | Cena principal |
| `ui/`, `data/`, `resources/`, `autoload/`, `addons/` | Reservadas, ainda vazias |

## Créditos e licenças dos assets

- **SnowHex (Jose Javier):** Pixel Plains, Dungeon Gathering e Harvest Summer. [snowhex.itch.io](https://snowhex.itch.io)
- **Kenney:** Cursor Pack, CC0. [kenney.nl](https://www.kenney.nl)
- **CraftPix:** arbustos e árvores top-down, conforme a [licença da CraftPix](https://craftpix.net/file-licenses/)
- **A confirmar:** origem e licença de `tiny-rpg-characters` e `top-down-crystals`

As licenças dos pacotes da SnowHex proíbem redistribuir os assets, mesmo modificados. **Não publique este repositório com a pasta `assets/` incluída** sem antes verificar a licença de cada pacote.
