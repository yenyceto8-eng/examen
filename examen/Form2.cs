using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nt1 = byte.Parse(Textnt1.Text);
            byte nt2 = byte.Parse(Textnt2.Text); 
            byte nt3 = byte.Parse(Textnt3.Text); 
            byte nt4 = byte.Parse(Textnt4.Text);
            float promedio = ((nt1 + nt2 + nt3+nt4) / 4);
            MessageBox.Show("EL resultado es " + promedio);

        }
    }
}
