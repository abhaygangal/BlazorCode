using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Helpers
{
    public static class LocalStorageHelper
    {
        private static readonly string TokenFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppConstants.AppShortName,
            Utils.GetProductVersion(),
            AppConstants.TokenFileName);

        private static readonly string ConnectionIdFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppConstants.AppShortName,
            Utils.GetProductVersion(),
            AppConstants.ConnectionIdFileName);

        public static void SaveToken(string token)
        {
            string encryptedToken = EncryptionHelper.Encrypt(token);

            string directory = Path.GetDirectoryName(TokenFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(TokenFilePath, encryptedToken);
        }

        public static string? LoadToken()
        {
            if (File.Exists(TokenFilePath))
            {
                string encryptedToken = File.ReadAllText(TokenFilePath);
                return EncryptionHelper.Decrypt(encryptedToken);
            }

            return null;
        }

        public static void SaveConnectionId(string connectionId)
        {
            var directory = Path.GetDirectoryName(ConnectionIdFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(ConnectionIdFilePath, connectionId);
        }

        public static string? LoadConnectionId()
        {
            if (File.Exists(ConnectionIdFilePath))
            {
                return File.ReadAllText(ConnectionIdFilePath); 
            }
            return null;
        }

    }
}
