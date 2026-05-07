using System;
using System.Collections.Generic;

namespace Core
{
    public class EventCenter
    {
        private EventCenter() { }
        public static EventCenter Instance { get; private set; } = new EventCenter();

        private readonly Dictionary<string, Delegate> _events = new Dictionary<string, Delegate>();

        public void Subscribe<T>(Action<T> callback)
        {
            var key = typeof(T).Name;
            _events[key] = _events.ContainsKey(key) ? Delegate.Combine(_events[key], callback) : callback;
        }

        public void Unsubscribe<T>(Action<T> callback)
        {
            var key = typeof(T).Name;
            _events[key] = Delegate.Remove(_events[key],callback);
            if (_events[key] == null) _events.Remove(key);
        }

        public void Fire<T>(T eventData)
        {
            var key = typeof(T).Name;
            if(_events.TryGetValue(key, out Delegate del))
            {
                (del as Action<T>)?.Invoke(eventData);
            }
        }
    }
}