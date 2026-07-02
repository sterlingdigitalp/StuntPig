using System;
using System.Collections.Generic;

namespace StuntPig.Core.Events
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new();

        public void Publish<T>(T eventData) where T : struct, IGameEvent
        {
            if (!_subscribers.TryGetValue(typeof(T), out List<Delegate> handlers))
            {
                return;
            }

            for (int i = handlers.Count - 1; i >= 0; i--)
            {
                if (handlers[i] is Action<T> handler)
                {
                    handler.Invoke(eventData);
                }
            }
        }

        public void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            Type eventType = typeof(T);
            if (!_subscribers.TryGetValue(eventType, out List<Delegate> handlers))
            {
                handlers = new List<Delegate>();
                _subscribers[eventType] = handlers;
            }

            handlers.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            if (_subscribers.TryGetValue(typeof(T), out List<Delegate> handlers))
            {
                handlers.Remove(handler);
            }
        }

        public void Clear()
        {
            _subscribers.Clear();
        }
    }
}