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
    public partial class Add_Category_Form : Form
    {
        public Add_Category_Form()
        {
            InitializeComponent();
            comboBox1.Items.Add("Расход");
            comboBox1.Items.Add("Доход");
        }

        public int linenamberrasdoh()
        {
            return comboBox1.SelectedIndex;
        }

        public string linecategoria()
        {
            return textBox1.Text;
        }
    }
}
