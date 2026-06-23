using System.Collections.Generic;

namespace OOP_lab2.Patterns.Observer
{
    public class PluginEventManager
    {
        private static PluginEventManager? _instance;
        
        private readonly List<IPluginObserver> _observers = new();
        
        private PluginEventManager() { }
        
        public static PluginEventManager Instance =>
            _instance ??= new PluginEventManager();
        
        public void Subscribe(IPluginObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }
        
        public void Unsubscribe(IPluginObserver observer)
        {
            _observers.Remove(observer);
        }
        
        public void NotifyPluginLoaded(string name)
        {
            foreach (var obs in _observers)
                obs.OnPluginLoaded(name);
        }
        
        public void NotifyPluginSelected(string name)
        {
            foreach (var obs in _observers)
                obs.OnPluginSelected(name);
        }
        
        public void NotifyProcessingStarted(
            string operation, string path)
        {
            foreach (var obs in _observers)
                obs.OnProcessingStarted(operation, path);
        }

        public void NotifyProcessingFinished(
            string operation, string result)
        {
            foreach (var obs in _observers)
                obs.OnProcessingFinished(operation, result);
        }
    }
}