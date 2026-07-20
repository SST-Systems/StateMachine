# Zenject for StateMachine

Интеграция с Zenject для пакета [StateMachine](../../README.ru.md) — `ZenjectStateFactory`, создающая состояния через DI-контейнер (чтобы состояния могли `[Inject]`-ить зависимости), плюс инсталлер и пример машины.

## Импорт

`Window → Package Manager` → выбери **StateMachine** → вкладка **Samples** → **Import** напротив *Zenject for StateMachine*.

## Что внутри

- **`ZenjectStateFactory`** — `IStateFactory` поверх `IInstantiator` из Zenject. Передай её машине — и её состояния создаёт контейнер.
- **`StateMachineInstaller`** — байндит `IStateFactory` → `ZenjectStateFactory` и пример `GameStateMachine`.
- **`GameStateMachine`** / **`ExampleState`** — машина, получающая фабрику через конструктор, и состояние, разрешаемое через DI.

## Использование

Подключи байндинги из инсталлера сцены или проекта:

```csharp
public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        StateMachineInstaller.Install(Container);
    }
}
```

Передай фабрику в свою машину и работай как обычно:

```csharp
public class GameStateMachine : StateMachine
{
    public GameStateMachine(IStateFactory stateFactory) : base(stateFactory)
    {
        RegisterState<MenuState>();
    }
}
```

Любое состояние, зарегистрированное в машине, теперь создаётся Zenject — и может `[Inject]`-ить свои зависимости.
