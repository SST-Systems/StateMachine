using System;

namespace SST.StateMachine
{
    /// <summary>
    /// Default <see cref="IStateFactory"/>. Creates states with <see cref="Activator.CreateInstance(Type)"/>,
    /// so every state type must have a parameterless constructor. For states with dependencies, supply a
    /// DI-backed factory instead.
    /// </summary>
    public class ActivatorStateFactory : IStateFactory
    {
        /// <inheritdoc/>
        public IState Create(Type type)
        {
            return (IState)Activator.CreateInstance(type);
        }
    }
}