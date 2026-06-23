namespace OOP_lab2.Patterns.Observer
{

    public interface IPluginObserver
    {
        void OnPluginLoaded(string pluginName);
        
        void OnPluginSelected(string pluginName);
        
        void OnProcessingStarted(string operation, string path);
        
        void OnProcessingFinished(string operation, string result);
    }
}