using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABT
{
    public partial class frmSplash : Form
    {
        int lifetm = 0;

        // ------------------------------------------------------
        // Connect Event
        // ------------------------------------------------------
        //public delegate void RaiseStartEventHandler();
        //public RaiseStartEventHandler OnSplashEnd = null;

        public frmSplash()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lifetm++;

            //if (lifetm == 3)
            //{
            //    OnSplashEnd?.Invoke();
            //}

            if (lifetm > 2)
            {
                //OnSplashEnd?.Invoke();

                timer1.Enabled = false;
                this.Close();
            }
        }

    }
}
