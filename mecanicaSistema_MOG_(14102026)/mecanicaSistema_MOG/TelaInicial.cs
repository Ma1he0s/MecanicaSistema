using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mecanicaSistema_MOG
{
    public partial class TelaInicial : Form
    {
        public TelaInicial()
        {
            InitializeComponent();
        }

        private void TelaInicial_Load(object sender, EventArgs e)
        {

        }

        private void ferramentasTécnicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            telaSobre sobre = new telaSobre();
            sobre.ShowDialog();
        }
    }
}
