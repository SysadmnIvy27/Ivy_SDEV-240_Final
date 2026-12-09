using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using page_classes;
using System.Reflection;
using System.Diagnostics;
using Ivy_C__SDEV_Final.Forms;
using Ivy_C__SDEV_Final.Classes;

namespace Ivy_C__SDEV_Final
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static string username = "Default";
        public static int chips = 0;
        public static int milestone_num = 0;
        public static int milestone_value = 0;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
 
            var DBA = new DatabaseActions();
            if (DBA.Get_User_Data("Augustus") == "OK")
            {
                username = Convert.ToString(DBA.data["user"]);
                chips = Convert.ToInt32(DBA.data["chips"]);
                milestone_num = Convert.ToInt32(DBA.data["m_num"]);
                milestone_value = Convert.ToInt32(DBA.data["m_val"]);
            }
            Debug.WriteLine(milestone_num);
            Debug.WriteLine(milestone_value);

            Application.Run(new frmMainMenu());
        }
    }
}
