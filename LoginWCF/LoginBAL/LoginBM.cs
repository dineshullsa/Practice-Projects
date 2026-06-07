using LoginDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginBAL
{
    public class LoginBM
    {
        public bool GetLoginDetails(string userName, string password)
        {
            LoginDM objDM = new LoginDM();

            return objDM.GetLoginDetails(userName, password);
        }
    }
}
