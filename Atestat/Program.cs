using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atestat
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Db.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The database could not be prepared. Make sure SQL Server LocalDB is installed.\n\n" + ex.Message,
                                "Wheel Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Opening());
        }
    }
}
