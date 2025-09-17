using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeBookkeeping
{
    public partial class NewCountForm : Form
    {
        public NewCountForm()
        {
            InitializeComponent();
        }

        public string NewTextCount()
        {
            return textBox1.Text;
        }

        public string MoneyCount()
        {
            return textBox2.Text;
        }
    }
}
