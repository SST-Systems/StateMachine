<img src="Documentation~/banner.png" width="900" alt="StateMachine">

[![release](https://img.shields.io/github/v/release/SST-Systems/StateMachine)](../../releases)
[![release date](https://img.shields.io/github/release-date/SST-Systems/StateMachine)](../../releases)
[![last commit](https://img.shields.io/github/last-commit/SST-Systems/StateMachine)](../../commits)
[![license](https://img.shields.io/github/license/SST-Systems/StateMachine)](LICENSE.md)

**English** | [Русский](README.ru.md)

---

Async states with awaited transitions.

A lightweight async state machine for Unity. States are plain classes instantiated through Zenject — so they can `[Inject]` their own dependencies. Entering a state awaits the previous state's `OnExit`, then the next state's `OnEnter`. Parameterless and payload-carrying states are both supported, and a transition requested mid-transition is queued safely.

## Table Of Contents

<details>
<summary>Details</summary>

- [Installation](#installation)
- [Interfaces](#interfaces)
- [StateMachine](#statemachine)
- [Usage](#usage)
- [Notes](#notes)

</details>

---

## Installation

1. **.unitypackage** — [Releases](../../releases)
2. **UPM** — `Window → Package Manager` → `+` → `Add package from git URL`:
   `https://github.com/SST-Systems/StateMachine.git`
   Append `#tag` to pin a version.
3. **Manual** — clone or download, copy to `Assets/`.

Unity 2021.3+

> **Requires** [Zenject / Extenject](https://github.com/Mathijs-Bakker/Extenject) already in the project — UPM does not install it automatically.

---

## Interfaces

**`IState`** — base state. `Task OnExit()` (default no-op).

**`IDefaultState : IState`** — a parameterless state. `Task OnEnter()`.

**`IPayloadState<TPayload> : IState`** — a state that receives a payload on entry. `Task OnEnter(TPayload payload)`.

All methods have default (no-op) implementations — implement only the ones you need.

---

## StateMachine

Abstract base you derive your machine from.

| Member | Purpose |
|---|---|
| `RegisterState<T>()` | Pre-instantiate and cache a state (via Zenject). Optional. |
| `Enter<TState>()` | Transition to a parameterless `IDefaultState`. |
| `Enter<TState, TPayload>(payload)` | Transition to an `IPayloadState<TPayload>`. |
| `Enter(Type)` / `Enter<TPayload>(Type, payload)` | Same transitions, addressed by `Type`. |
| `CurrentState` | The currently active state. |
| `StateChanged` | Raised after each successful transition. |

---

## Usage

```csharp
// 1. Define states — created by Zenject, so they can inject dependencies
public class MenuState : IDefaultState
{
    [Inject] private readonly IUiService _ui;

    public async Task OnEnter() => await _ui.ShowMenu();
    public Task OnExit() => _ui.HideMenu();
}

public class LevelState : IPayloadState<int>
{
    public async Task OnEnter(int levelId) => await LevelLoader.Load(levelId);
}

// 2. Derive a machine and register the states
public class GameStateMachine : StateMachine
{
    public void Setup()
    {
        RegisterState<MenuState>();
        RegisterState<LevelState>();
    }
}

// 3. The machine injects IInstantiator, so resolve it through Zenject.
//    Transitions are awaited:
await _gameStateMachine.Enter<MenuState>();
await _gameStateMachine.Enter<LevelState, int>(3);
```

---

## Notes

- The machine injects `IInstantiator` — create it through your Zenject container (bind it, or `Instantiate` it). States are instantiated the same way, so their `[Inject]` fields are filled.
- `RegisterState<T>()` is optional pre-registration; an unregistered state is instantiated lazily on its first `Enter`.
- Re-entering the current state is a no-op. Calling `Enter` during an in-progress transition queues the target and runs it once the current transition completes (only the most recent request is kept).

---

## License

Distributed under the [MIT License](LICENSE.md). Free for personal and commercial use.

Author — **Egor Shesterikov**.
