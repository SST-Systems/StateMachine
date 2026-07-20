using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SST.StateMachine
{
    /// <summary>
    /// Base class for an asynchronous state machine. States are created through an <see cref="IStateFactory"/>
    /// (by default <see cref="ActivatorStateFactory"/>, which needs a parameterless constructor); supply your own
    /// factory to build states through a DI container. Entering a state awaits the current state's
    /// <see cref="IState.OnExit"/> and then the next state's entry method. A transition requested while another is in
    /// progress is queued and applied afterwards. Derive your machine from this and register states with
    /// <see cref="RegisterState{T}"/>.
    /// </summary>
    public abstract class StateMachine
    {
        /// <summary>Raised after each successful transition.</summary>
        public Action StateChanged { get; } = delegate { };

        /// <summary>The state the machine is currently in, or <c>null</c> before the first transition.</summary>
        public IState CurrentState { get; private set; }

        private readonly IStateFactory _stateFactory;

        private readonly Dictionary<Type, IState> _states = new();

        private bool _isTransitioning;
        private Type _cachedNextState;

        /// <summary>
        /// Creates a machine that instantiates states with a parameterless constructor (<see cref="ActivatorStateFactory"/>).
        /// </summary>
        protected StateMachine() : this(new ActivatorStateFactory()) { }

        /// <summary>
        /// Creates a machine that instantiates states through the given factory.
        /// </summary>
        /// <param name="stateFactory">Factory used to create state instances. Falls back to <see cref="ActivatorStateFactory"/> when null.</param>
        protected StateMachine(IStateFactory stateFactory)
        {
            _stateFactory = stateFactory ?? new ActivatorStateFactory();
        }

        /// <summary>
        /// Pre-instantiates a state and caches it. Optional — unregistered states are created lazily on first entry.
        /// </summary>
        /// <typeparam name="T">State type to create and cache.</typeparam>
        protected void RegisterState<T>() where T : IState
        {
            _states.Add(typeof(T), _stateFactory.Create(typeof(T)));
        }

        /// <summary>
        /// Transitions to the parameterless state <typeparamref name="TState"/>.
        /// </summary>
        /// <typeparam name="TState">Target state type.</typeparam>
        /// <returns>A task that completes when the transition finishes.</returns>
        public Task Enter<TState>() where TState : IDefaultState
        {
            return Enter(typeof(TState));
        }

        /// <summary>
        /// Transitions to the parameterless state identified by <paramref name="type"/>.
        /// Entering the current state again is a no-op; calling this mid-transition queues the request.
        /// </summary>
        /// <param name="type">Target state type; must implement <see cref="IDefaultState"/>.</param>
        /// <returns>A task that completes when the transition finishes.</returns>
        public async Task Enter(Type type)
        {
            _cachedNextState = null;

            var nextState = GetOrCreateState(type);

            if(CurrentState == nextState)
                return;

            if (_isTransitioning)
            {
                _cachedNextState = type;
                return;
            }

            _isTransitioning = true;

            IState lastState = CurrentState;

            if(lastState != null)
                await lastState.OnExit();

            CurrentState = nextState;

            await ((IDefaultState)nextState).OnEnter();

            StateChanged.Invoke();

            _isTransitioning = false;

            if (_cachedNextState != null)
            {
                _ = Enter(_cachedNextState);
            }
        }

        /// <summary>
        /// Transitions to the payload state <typeparamref name="TState"/>, passing <paramref name="payload"/> to it.
        /// </summary>
        /// <typeparam name="TState">Target state type.</typeparam>
        /// <typeparam name="TPayload">Payload type the state accepts.</typeparam>
        /// <param name="payload">Data passed to the state on entry.</param>
        /// <returns>A task that completes when the transition finishes.</returns>
        public Task Enter<TState, TPayload>(TPayload payload) where TState : IPayloadState<TPayload>
        {
            return Enter(typeof(TState), payload);
        }

        /// <summary>
        /// Transitions to the payload state identified by <paramref name="type"/>, passing <paramref name="payload"/> to it.
        /// Entering the current state again is a no-op; calling this mid-transition queues the request.
        /// </summary>
        /// <typeparam name="TPayload">Payload type the state accepts.</typeparam>
        /// <param name="type">Target state type; must implement <see cref="IPayloadState{TPayload}"/>.</param>
        /// <param name="payload">Data passed to the state on entry.</param>
        /// <returns>A task that completes when the transition finishes.</returns>
        public async Task Enter<TPayload>(Type type, TPayload payload)
        {
            _cachedNextState = null;

            var nextState = GetOrCreateState(type);

            if(CurrentState == nextState)
                return;

            if (_isTransitioning)
            {
                _cachedNextState = type;
                return;
            }

            _isTransitioning = true;

            IState lastState = CurrentState;

            if(lastState != null)
                await lastState.OnExit();

            CurrentState = nextState;

            await ((IPayloadState<TPayload>)nextState).OnEnter(payload);

            StateChanged.Invoke();

            _isTransitioning = false;

            if (_cachedNextState != null)
            {
                _ = Enter(_cachedNextState);
            }
        }

        private IState GetOrCreateState(Type type)
        {
            if (!_states.TryGetValue(type, out IState state))
            {
                state = _stateFactory.Create(type);
                _states.Add(type, state);
            }

            return state;
        }
    }
}