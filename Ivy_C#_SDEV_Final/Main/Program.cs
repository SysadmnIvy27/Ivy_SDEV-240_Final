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
        public static int milestone = 0;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (DatabaseActions.Get_User_Data("Augustus") == "OK")
            {
                username = DatabaseActions.data["user"] as string;
                chips = Convert.ToInt32(DatabaseActions.data["chips"]);
            }
            Application.Run(new frmMainMenu());
        }
    }
}
