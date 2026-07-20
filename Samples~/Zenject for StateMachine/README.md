# Zenject for StateMachine

Zenject integration for the [StateMachine](../../README.md) package — a `ZenjectStateFactory` that creates states through the DI container (so states can `[Inject]` their dependencies), plus an installer and a sample machine.

## Import

`Window → Package Manager` → select **StateMachine** → **Samples** tab → **Import** next to *Zenject for StateMachine*.

## What's inside

- **`ZenjectStateFactory`** — an `IStateFactory` backed by Zenject's `IInstantiator`. Hand it to a machine and its states are built by the container.
- **`StateMachineInstaller`** — binds `IStateFactory` → `ZenjectStateFactory` and the sample `GameStateMachine`.
- **`GameStateMachine`** / **`ExampleState`** — a machine that receives the factory through its constructor and a state resolved through DI.

## Usage

Install the bindings from your scene or project installer:

```csharp
public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        StateMachineInstaller.Install(Container);
    }
}
```

Pass the factory to your own machine and drive it as usual:

```csharp
public class GameStateMachine : StateMachine
{
    public GameStateMachine(IStateFactory stateFactory) : base(stateFactory)
    {
        RegisterState<MenuState>();
    }
}
```

Every state registered on the machine is now created by Zenject, so it can `[Inject]` its dependencies.
