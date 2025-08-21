using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Reflection;

namespace ABT
{
    public static class clsExctensions
    {
        public static void DoubleBuffered(this Control n_control, bool n_bEnabled)
        {
            var prop = n_control.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

            prop.SetValue(n_control, n_bEnabled, null);
        }
    }
}
