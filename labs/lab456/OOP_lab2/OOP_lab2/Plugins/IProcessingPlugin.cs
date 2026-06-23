namespace OOP_lab2.Plugins
{

    public interface IProcessingPlugin
    {
        string Name { get; }
        
        string ProcessBeforeSave(string filePath);
        
        string ProcessAfterLoad(string filePath);
    }
}