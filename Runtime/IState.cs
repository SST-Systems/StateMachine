using System.Threading.Tasks;

namespace SST.StateMachine
{
    /// <summary>
    /// Base state contract. A state may run asynchronous work as it is left, via <see cref="OnExit"/>.
    /// </summary>
    public interface IState
    {
        /// <summary>
        /// Called when the machine leaves this state, before the next state is entered.
        /// </summary>
        /// <returns>A task awaited before the transition continues. Defaults to a completed task.</returns>
        public Task OnExit() => Task.CompletedTask;
    }

    /// <summary>
    /// A state entered without a parameter.
    /// </summary>
    public interface IDefaultState : IState
    {
        /// <summary>
        /// Called when the machine enters this state.
        /// </summary>
        /// <returns>A task awaited before the transition completes. Defaults to a completed task.</returns>
        public Task OnEnter() => Task.CompletedTask;
    }

    /// <summary>
    /// A state entered with a payload of type <typeparamref name="TPayload"/>.
    /// </summary>
    /// <typeparam name="TPayload">Type of the data passed on entry.</typeparam>
    public interface IPayloadState<in TPayload> : IState
    {
        /// <summary>
        /// Called when the machine enters this state, receiving the transition payload.
        /// </summary>
        /// <param name="payload">Data passed to the state on entry.</param>
        /// <returns>A task awaited before the transition completes. Defaults to a completed task.</returns>
        public Task OnEnter(TPayload payload) => Task.CompletedTask;
    }
}