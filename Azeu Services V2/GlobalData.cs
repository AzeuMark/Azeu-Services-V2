using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azeu_Services_V2
{
    public static class GlobalData
    {
        // This acts as your global variable [VARIABLES - FIELDS]
        public static bool IsDeployed = false;
        public static string DefaultPassword = "admin";



        // FUNCTIONS - METHODS
        public static void checkDeployment(Form form)
        {
            if (IsDeployed)
            {
                form.Hide();
            }
            else
            {
                Application.Exit();
            }
        }


    }
}
