<img src="Documentation~/banner.png" width="900" alt="StateMachine">

[![release](https://img.shields.io/github/v/release/SST-Systems/StateMachine)](../../releases)
[![release date](https://img.shields.io/github/release-date/SST-Systems/StateMachine)](../../releases)
[![last commit](https://img.shields.io/github/last-commit/SST-Systems/StateMachine)](../../commits)
[![license](https://img.shields.io/github/license/SST-Systems/StateMachine)](LICENSE.md)

[English](README.md) | **Русский**

---

Асинхронные состояния с ожидаемыми переходами.

Лёгкая асинхронная машина состояний для Unity и чистого C#. Состояния — обычные классы, по умолчанию создаются через конструктор без параметров. Вход в состояние ждёт `OnExit` текущего, затем `OnEnter` следующего. Поддерживаются состояния без параметра и с полезной нагрузкой; переход, запрошенный во время другого перехода, ставится в очередь. Нужны зависимости внутри состояний? Подключи `IStateFactory` поверх своего DI-контейнера — интеграция с Zenject поставляется как сэмпл.

## Содержание

<details>
<summary>Развернуть</summary>

- [Установка](#установка)
- [Интерфейсы](#интерфейсы)
- [StateMachine](#statemachine)
- [Создание состояний](#создание-состояний)
- [Использование](#использование)
- [Сэмплы](#сэмплы)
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

Ядро без зависимостей — DI-фреймворк не требуется.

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
| `RegisterState<T>()` | Заранее создать и закешировать состояние (через фабрику состояний). Необязательно. |
| `Enter<TState>()` | Переход в состояние без параметра `IDefaultState`. |
| `Enter<TState, TPayload>(payload)` | Переход в `IPayloadState<TPayload>`. |
| `Enter(Type)` / `Enter<TPayload>(Type, payload)` | Те же переходы, но по `Type`. |
| `CurrentState` | Текущее активное состояние. |
| `StateChanged` | Вызывается после каждого успешного перехода. |

---

## Создание состояний

Состояния создаёт `IStateFactory`:

- **`ActivatorStateFactory`** (по умолчанию) — создаёт состояния через `Activator.CreateInstance`, поэтому каждому нужен конструктор без параметров. Используется, когда машина создаётся как `new GameStateMachine()`.
- **Своя фабрика** — реализуй `IStateFactory`, чтобы создавать состояния через свой DI-контейнер (тогда они получают зависимости через инъекцию), и передай её в конструктор базы: `public GameStateMachine(IStateFactory factory) : base(factory) { }`. Готовая фабрика для Zenject есть в [сэмпле](#сэмплы).

---

## Использование

```csharp
// 1. Опиши состояния — обычные классы с конструктором без параметров
public class MenuState : IDefaultState
{
    public Task OnEnter() => ShowMenu();
    public Task OnExit()  => HideMenu();
}

public class LevelState : IPayloadState<int>
{
    public Task OnEnter(int levelId) => LevelLoader.Load(levelId);
}

// 2. Унаследуй машину и зарегистрируй состояния
public class GameStateMachine : StateMachine
{
    public GameStateMachine()            // использует дефолтную Activator-фабрику
    {
        RegisterState<MenuState>();
        RegisterState<LevelState>();
    }
}

// 3. Создай и запускай — переходы ожидаются через await
var machine = new GameStateMachine();
await machine.Enter<MenuState>();
await machine.Enter<LevelState, int>(3);
```

Нужны зависимости через инъекцию в состояниях? Передай `IStateFactory` в конструктор базы — смотри сэмпл [Zenject for StateMachine](Samples~/Zenject%20for%20StateMachine/README.ru.md).

---

## Сэмплы

**[Zenject for StateMachine](Samples~/Zenject%20for%20StateMachine/README.ru.md)** — `ZenjectStateFactory` (поверх `IInstantiator`, чтобы состояния могли `[Inject]`-ить зависимости), инсталлер и пример машины. Импортируй через `Window → Package Manager` → выбери **StateMachine** → вкладка **Samples**.

---

## Примечания

- По умолчанию состояния создаются `ActivatorStateFactory`, поэтому им нужен конструктор без параметров; для инъекции зависимостей передай свою `IStateFactory`.
- `RegisterState<T>()` — необязательная предрегистрация; незарегистрированное состояние создаётся лениво при первом `Enter`.
- Повторный вход в текущее состояние ничего не делает. Вызов `Enter` во время идущего перехода ставит цель в очередь и выполняет её после завершения текущего перехода (хранится только последний запрос).

---

## Лицензия

Распространяется под [MIT License](LICENSE.md). Свободно для использования в личных и коммерческих проектах.

Автор — **Egor Shesterikov**.
