using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DLVDProject
{
    internal class clsGlobalClass
    {
        public static clsUsers users = new clsUsers(); 
        public static bool SetUserInfo(int userid)
        {
            if((users = clsUsers.Find(userid)) != null)
            {
                return true;
            }
            return false;
        }
    }
}
