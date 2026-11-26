using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace esercizio_array1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] nomi =
            {
                "Rossi Mario",
                "Bianchi Luigi",
                "Belli Giulia",
                "Dotti Fabio",
                "Merli Gianna",
                "Zeri Giulio",
                "Botti Maria"
            };
        }
    }
}
