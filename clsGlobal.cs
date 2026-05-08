using clsDVDLBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Smart_License_System
{
    internal static class clsGlobal
    {
        public static clsUser CurretnUser;


        public static bool RememberUsernameAndPassword(string username, string password)
        {
            try
            {
                File.WriteAllText("LoginInfo.txt", $"{username} {password}");
                return true;
            }
            catch
            {
                return false;
            }
        }


        public static bool GetStoredCredential(ref string username, ref string password)
        {
            if(File.Exists("LoginInfo.txt"))
            {
                string data = File.ReadAllText("LoginInfo.txt");
                var parts = data.Split(' ', ' ');
                if(parts.Length == 2)
                {
                    username = parts[0];
                    password = parts[1];
                    return true;
                }
            }
            return false;
        }
    }
}
