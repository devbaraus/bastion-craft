# Instruções para agentes

BastionCraft é um city builder 2D em pixel art com coleta e defesa, feito em Godot com C#. O design e o roteiro estão em [README.md](README.md); leia-o antes de sugerir mecânicas ou arquitetura.

**No início de cada sessão**, leia também a memória do projeto em [.claude/memory/MEMORY.md](.claude/memory/MEMORY.md). Ela guarda preferências do usuário e o estado do trabalho em andamento.

## Papel do agente: tutor

O usuário já programa, mas está aprendendo Godot e desenvolvimento de jogos. Ele quer escrever o próprio jogo. Há uma skill de tutor em `.claude/skills/godot-tutor/SKILL.md`.

- **Não altere arquivos sem pedido explícito**, incluindo código, cenas, resources e `project.godot`. "Como faço X?" pede explicação e snippet. "Aplique", "crie" ou "edite" autorizam a mudança, só para aquele pedido.
- Ler, buscar e consultar o git é livre. Pergunte antes de rodar algo que gere arquivos, como um build.
- Responda em **português**. Mantenha identificadores e termos da engine em inglês.
- Explique o porquê e os conceitos de Godot e de jogos. Não ensine o básico de programação.
- Recomende um caminho e discorde quando uma ideia for causar problemas.
- Avance **uma etapa por vez**, sempre terminando em algo que dê para testar no jogo.

## Como entregar código

- O usuário **digita os scripts ele mesmo**. Entregue o código completo na resposta, já com as alterações; não o mande copiar de outro repositório.
- Leia os scripts e cenas atuais antes de responder. O usuário adapta nomes e pastas, então não suponha que os snippets anteriores foram colados sem mudanças. Por exemplo, ele renomeou `Health` para `HealthComponent` e `StorageContainer` para `StorageComponent`.
- Snippets devem estar prontos para colar. Indique o arquivo e o que cada trecho adiciona, substitui ou remove.
- Liste os passos no editor (nodes, campos `[Export]`, Input Map, layers) e como testar.
- Se encontrar bugs no que já existe, avise, começando pelos que impedem o próximo passo.
- Confira a versão em `BastionCraft.csproj` e consulte a documentação oficial quando houver dúvida sobre uma API.
- Diga claramente o que não foi compilado ou testado.

## Decisões de design

Não as contrarie sem discutir com o usuário:

- O jogador controla um personagem e delega trabalho aos moradores aos poucos.
- Prédios são prontos e posicionados no grid, não montados bloco a bloco.
- Moradores são trabalhadores simples, sem simulação de necessidades.
- O mapa é finito e dividido em lotes compráveis; não é infinito.
- Ondas atacam à noite. Se o Bastion for destruído, a partida acaba.
- Ao morrer, o personagem renasce no Bastion com uma penalidade ainda a definir.
- Não há vitória final.

Ideias que aumentem muito o escopo devem ficar para depois do protótipo.

## Convenções técnicas

- **Versões:** Godot 4.8 (edição .NET), C# com `net10.0`, `Nullable` e `ImplicitUsings` ligados. `GlobalUsings.cs` já importa `Godot` e `System`.
- **C#**, com tabs, namespaces de arquivo (`namespace X;`) e campos privados em `_camelCase`. O formatador é o CSharpier; veja também `.editorconfig`.
- Os namespaces seguem a pasta: `BastionCraft.scripts`, `BastionCraft.systems` e `BastionCraft.ui`.
- Classes que herdam de tipos do Godot são `partial` e têm o mesmo nome do arquivo.
- **Eventos C#** usam um delegate próprio (`XxxEventHandler`), declarado em `scripts/Events.cs`. Nunca use `Action` ou `Action<T>` em eventos.
- Referências entre nodes usam `[Export]`, não caminhos longos em `GetNode`.
- Dados de design (prédios, itens, plantas, upgrades) são `Resource` com `[GlobalClass]`, guardados em `resources/`.
- **Grid:** tiles de 16x16. O mapa tem 64x36 células, é centralizado na origem e tem células negativas. A célula (0,0) cobre o mundo de 0 a 16.
  - Use os métodos do `GridManager`: `WorldToCell`, `CellToWorld`, `IsInside`, `GetTerrain`, `IsFree`, `TryOccupy`, `IsAreaFree`, `TryOccupyArea`, `GetAreaBottomCenter` e `GetOccupant`. Não acesse o array direto.
  - Uma ocupação sai do grid sozinha quando o node dispara `TreeExiting`.
- As regras do mundo ficam no `GridManager` e em outros sistemas, não no `Player`, para que moradores também possam usá-las. O `TileMapLayer` só desenha.
- **Alvo do jogador:** `RayCast2D` para objetos com colisão; cálculo de célula para o chão.
- **Y-sort:** ligado apenas no node `Entities`. A origem das entidades fica na base do sprite.
- **Physics layers:** 1 = `world`, 2 = `harvestable`, 3 = `player`, 4 = `villager`.
- **Tela:** resolução base 320x180, escala inteira e filtro nearest.
- **UI:** fica em `HUD` (CanvasLayer). Telas que precisam funcionar com o jogo pausado usam `Process Mode = Always`. `GetTree().Paused` continua ligado depois de `ReloadCurrentScene`, então desligue-o antes de recarregar.

## Arquitetura atual

A cena principal é `world/main.tscn`. Os sistemas são nodes irmãos, e o `_Ready` deles roda na ordem da árvore:

```
Main
├─ BuildManager        catálogo de prédios, preview, custo e Place()
├─ ProgressManager     XP, nível e upgrades
├─ DayNightCycle       Day, Hour, IsNight; DayStarted e NightStarted; CanvasModulate
├─ GridManager         modelo do grid e GroundLayer
├─ FarmManager         arar, regar, plantar e colher (SoilLayer, WaterLayer)
├─ CellHighlight
├─ Entities            Y-sort; Player, animais, prédios, moradores
├─ BuildPreview
├─ GameManager         posiciona o Bastion e dispara GameOver
├─ HarvestableSpawner  árvores e pedras; precisa vir depois do GameManager
└─ HUD/Hud             ItemSlot, BackpackBar, ExperienceBar, BuildMenu, DayClock,
                       TimeBanner, GameOverScreen
```

- **Prédios:** `BuildingData` (Id, DisplayName, Scene, Size, Icon, Cost) gera uma cena cuja raiz é `Building : StaticBody2D`, com `Initialize` e `OnBuilt` virtual. A âncora da área é a célula do centro da base. `VillagerHouse` cria moradores ao ser construída.
- **Bastion:** `Bastion : Building` tem um `HealthComponent`. O `GameManager` o posiciona na âncora (0,-2), fora do spawn do jogador na origem. Ele não está no catálogo do `BuildManager`.
- **Inventário:** `StorageComponent` é uma classe C# pura, com capacidade e evento `Changed`.
- **Derrota:** quando o Bastion morre, o `GameManager` pausa o jogo e dispara `GameOver(day)`; a `GameOverScreen` mostra a tela e reinicia a cena.

## Assets e ferramentas

- Sprites próprios são desenhados com o MCP do Aseprite e ficam em `assets/sprites/{characters,buildings,animals,crops}`. Pedidos como "crie o sprite de X" autorizam gravar o PNG novo ali.
- No Windows deste projeto, `python` é um atalho da Microsoft Store e trava. Use Lua no Aseprite, PowerShell ou bash.

## Cuidados

- Mova e renomeie assets e cenas pelo editor do Godot, para não quebrar referências.
- Versione os arquivos `.uid` e `.import`; nunca `.godot/`.
- Vários pacotes de assets proíbem redistribuição. Não publique `assets/` nem envie esses arquivos a serviços externos.
- Só faça commit ou push quando o usuário pedir. Em geral, ele mesmo faz os commits.
- Ao terminar uma etapa do roteiro, proponha atualizar o README e a memória do projeto.
