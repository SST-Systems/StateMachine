<img src="Documentation~/banner.png" width="900" alt="StateMachine">

[![release](https://img.shields.io/github/v/release/SST-Systems/StateMachine)](../../releases)
[![release date](https://img.shields.io/github/release-date/SST-Systems/StateMachine)](../../releases)
[![last commit](https://img.shields.io/github/last-commit/SST-Systems/StateMachine)](../../commits)
[![license](https://img.shields.io/github/license/SST-Systems/StateMachine)](LICENSE.md)

[English](README.md) | **Русский**

---

Асинхронные состояния с ожидаемыми переходами.

Лёгкая асинхронная машина состояний для Unity. Состояния — обычные классы, создаваемые через Zenject, поэтому могут `[Inject]`-ить свои зависимости. Вход в состояние ждёт `OnExit` предыдущего, затем `OnEnter` следующего. Поддерживаются состояния без параметра и с полезной нагрузкой; переход, запрошенный во время другого перехода, безопасно ставится в очередь.

## Содержание

<details>
<summary>Развернуть</summary>

- [Установка](#установка)
- [Интерфейсы](#интерфейсы)
- [StateMachine](#statemachine)
- [Использование](#использование)
- [Примечания](#примечания)

</details>

---

## Установка

1. **.unitypackage** — [Releases](../../releases)
2. **UPM** — `Window → Package Manager` → `+` → `Add package from git URL`:
   `https://github.com/SST-Systems/StateMachine.git`
   Добавь `#тег` в конец URL для фиксации версии.
3. **Вручную** — склонируй или скачай, скопируй в `Assets/`.

Unity 2021.3+

> **Требует** [Zenject / Extenject](https://github.com/Mathijs-Bakker/Extenject) в проекте — UPM не устанавливает его автоматически.

---

## Интерфейсы

**`IState`** — базовое состояние. `Task OnExit()` (по умолчанию — пустая реализация).

**`IDefaultState : IState`** — состояние без параметра. `Task OnEnter()`.

**`IPayloadState<TPayload> : IState`** — состояние, получающее нагрузку при входе. `Task OnEnter(TPayload payload)`.

У всех методов есть реализация по умолчанию (пустая) — реализуй только то, что нужно.

---

## StateMachine

Абстрактная база, от которой ты наследуешь свою машину.

| Член | Назначение |
|---|---|
| `RegisterState<T>()` | Заранее создать и закешировать состояние (через Zenject). Необязательно. |
| `Enter<TState>()` | Переход в состояние без параметра `IDefaultState`. |
| `Enter<TState, TPayload>(payload)` | Переход в `IPayloadState<TPayload>`. |
| `Enter(Type)` / `Enter<TPayload>(Type, payload)` | Те же переходы, но по `Type`. |
| `CurrentState` | Текущее активное состояние. |
| `StateChanged` | Вызывается после каждого успешного перехода. |

---

## Использование

```csharp
// 1. Опиши состояния — создаются Zenject, поэтому могут инжектить зависимости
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

// 2. Унаследуй машину и зарегистрируй состояния
public class GameStateMachine : StateMachine
{
    public void Setup()
    {
        RegisterState<MenuState>();
        RegisterState<LevelState>();
    }
}

// 3. Машина инжектит IInstantiator, поэтому создавай её через Zenject.
//    Переходы ожидаются через await:
await _gameStateMachine.Enter<MenuState>();
await _gameStateMachine.Enter<LevelState, int>(3);
```

---

## Примечания

- Машина инжектит `IInstantiator` — создавай её через контейнер Zenject (забайндь или `Instantiate`). Состояния создаются так же, поэтому их поля `[Inject]` заполняются.
- `RegisterState<T>()` — необязательная предрегистрация; незарегистрированное состояние создаётся лениво при первом `Enter`.
- Повторный вход в текущее состояние ничего не делает. Вызов `Enter` во время идущего перехода ставит цель в очередь и выполняет её после завершения текущего перехода (хранится только последний запрос).

---

## Лицензия

Распространяется под [MIT License](LICENSE.md). Свободно для использования в личных и коммерческих проектах.

Автор — **Egor Shesterikov**.
