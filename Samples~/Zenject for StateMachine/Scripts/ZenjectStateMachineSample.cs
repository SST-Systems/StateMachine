using System;
using System.Threading.Tasks;
using Zenject;
using StateMachineBase = SST.StateMachine.StateMachine;

namespace SST.StateMachine.Samples.ZenjectForStateMachine
{
    /// <summary>
    /// <see cref="IStateFactory"/> backed by Zenject's <see cref="IInstantiator"/>, so states built by the machine
    /// can receive injected dependencies.
    /// </summary>
    public class ZenjectStateFactory : IStateFactory
    {
        private readonly IInstantiator _instantiator;

        /// <summary>Creates the factory with the container's instantiator.</summary>
        /// <param name="instantiator">Zenject instantiator used to build states.</param>
        public ZenjectStateFactory(IInstantiator instantiator)
        {
            _instantiator = instantiator;
        }

        /// <inheritdoc/>
        public IState Create(Type type)
        {
            return (IState)_instantiator.Instantiate(type);
        }
    }

    /// <summary>
    /// Sample Zenject installer that binds the Zenject-backed <see cref="IStateFactory"/> and a machine that uses it.
    /// </summary>
    public class StateMachineInstaller : Installer<StateMachineInstaller>
    {
        /// <inheritdoc/>
        public override void InstallBindings()
        {
            Container.Bind<IStateFactory>().To<ZenjectStateFactory>().AsSingle();
            Container.Bind<GameStateMachine>().AsSingle();
        }
    }

    /// <summary>
    /// Sample machine whose states are created through Zenject and can inject their own dependencies.
    /// </summary>
    public class GameStateMachine : StateMachineBase
    {
        /// <summary>Creates the machine with a DI-backed state factory and registers its states.</summary>
        /// <param name="stateFactory">Factory used to instantiate states (Zenject-backed here).</param>
        public GameStateMachine(IStateFactory stateFactory) : base(stateFactory)
        {
            RegisterState<ExampleState>();
        }
    }

    /// <summary>
    /// Sample state resolved through DI. Add <c>[Inject]</c> fields to receive dependencies.
    /// </summary>
    public class ExampleState : IDefaultState
    {
        /// <inheritdoc/>
        public Task OnEnter()
        {
            return Task.CompletedTask;
        }
    }
}