using System;
using System.IO;
using FriendEncryptionPlugin;
using OOP_lab2.Plugins;

namespace OOP_lab2.Patterns.Adapter
{

    public class EncryptionPluginAdapter : IProcessingPlugin
    {
        private readonly IFriendEncryptionPlugin _friendPlugin;
        
        private readonly string _key;
        
        public EncryptionPluginAdapter(
            IFriendEncryptionPlugin friendPlugin,
            string key = "DefaultKey123")
        {
            _friendPlugin = friendPlugin;
            _key          = key;
        }
        
        public string Name =>
            $"[Adapted] {_friendPlugin.PluginName} " +
            $"({_friendPlugin.Algorithm})";
        
        public string ProcessBeforeSave(string filePath)
        {
            byte[] originalBytes = File.ReadAllBytes(filePath);
            
            byte[] encryptedBytes =
                _friendPlugin.Encrypt(originalBytes, _key);
            string encPath = filePath + ".enc";
            File.WriteAllBytes(encPath, encryptedBytes);

            return encPath;
        }
        
        public string ProcessAfterLoad(string filePath)
        {
            byte[] encryptedBytes = File.ReadAllBytes(filePath);
            
            byte[] decryptedBytes =
                _friendPlugin.Decrypt(encryptedBytes, _key);
            string xmlPath = Path.ChangeExtension(
                filePath.Replace(".enc", ""), ".xml");
            File.WriteAllBytes(xmlPath, decryptedBytes);
            return xmlPath;
        }
    }
}