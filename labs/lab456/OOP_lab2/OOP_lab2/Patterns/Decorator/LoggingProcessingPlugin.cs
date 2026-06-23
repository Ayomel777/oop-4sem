using System;
using System.Collections.Generic;
using OOP_lab2.Plugins;

namespace OOP_lab2.Patterns.Decorator
{
    public class LoggingProcessingPlugin : IProcessingPlugin
    {
        private readonly IProcessingPlugin _inner;
        
        private readonly List<string> _log;

        public LoggingProcessingPlugin(
            IProcessingPlugin inner,
            List<string> log)
        {
            _inner = inner;
            _log   = log;
        }
        
        public string Name => _inner.Name;
        
        public string ProcessBeforeSave(string filePath)
        {
            _log.Add($"[LOG] {Name}: ProcessBeforeSave({filePath})");
            
            string result = _inner.ProcessBeforeSave(filePath);
            
            _log.Add($"[LOG] {Name}: result = {result}");

            return result;
        }
        
        public string ProcessAfterLoad(string filePath)
        {
            _log.Add($"[LOG] {Name}: ProcessAfterLoad({filePath})");
            
            string result = _inner.ProcessAfterLoad(filePath);
            
            _log.Add($"[LOG] {Name}: result = {result}");

            return result;
        }
    }
}