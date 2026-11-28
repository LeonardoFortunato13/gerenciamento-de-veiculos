using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GerenciamentoDeVeiculos
{
    public partial class formsinicio : Form
    {
        public formsinicio()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string alunos = "MEMBROS:\n\n" +
                    "Matheus Oliveira dos Santos\n" +
                    "Leonardo da Silva Fortunato\n" +
                    "Pedro Henrique da Silva Sisconni\n" +
                    "Felipe Rodrigues Ferreira Roza";

            MessageBox.Show(alunos, "Integrantes do Grupo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 telaPrincipal = new Form1();
            telaPrincipal.Show();

            this.Hide();
        }
    }
}
