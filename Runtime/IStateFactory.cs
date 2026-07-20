using System;

namespace SST.StateMachine
{
    /// <summary>
    /// Creates state instances for a <see cref="StateMachine"/>. Implement it to route state creation through a DI
    /// container so states can receive injected dependencies; the default is <see cref="ActivatorStateFactory"/>.
    /// </summary>
    public interface IStateFactory
    {
        /// <summary>Creates a state instance of the given type.</summary>
        /// <param name="type">State type to instantiate; implements <see cref="IState"/>.</param>
        /// <returns>The created state.</returns>
        IState Create(Type type);
    }
}