---
name: csharp-event-delegates
description: "Em C#, eventos usam um delegate próprio declarado (XxxEventHandler), nunca Action/Action<T>"
metadata:
  type: feedback
---

Em snippets C# para o BastionCraft, declare um delegate próprio para cada evento em `scripts/Events.cs` (`public delegate void ToolChangedEventHandler(Tool tool);`) e use `event ToolChangedEventHandler ToolChanged;`. Não use `Action` nem `Action<T>` em eventos.

**Why:** o usuário pediu explicitamente ("Não use Action, prefiro criar uma classe delegated para eventos"), em 2026-12-21.

**How to apply:** vale para eventos C# puros (como `StorageComponent.Changed`) e para eventos em nodes. Sinais do Godot (`[Signal]`) já seguem esse formato. Veja [[user-experience]].
