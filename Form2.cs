using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr_1
{
    public partial class Form2 : Form
    {
        List<Func<string>> _delegates;
        string _result = "Метод не выбран";
        public Form2()
        {
            InitializeComponent();
        }
        public Form2(List<Func<string>> l):this()
        {
            _delegates = l;
            foreach (var i in _delegates)
            {
                comboBox3.Items.Add(i.Method.Name);
            }
        }

        private void buttonOK3_Click(object sender, EventArgs e)
        {
            int index = comboBox3.SelectedIndex;
            if (index != -1)
            {
                _result = _delegates[index]();
            }
            Close();
        }
        internal string GetResult()
        {
            return _result;
        }
    }
}
