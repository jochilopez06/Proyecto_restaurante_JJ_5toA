using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Proyecto_restaurante_JJ_5toA
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese cantidad"));
            dataGridView1.Rows.Add(cantidad, "Papas fritas", 15, cantidad * 15);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese cantidad"));
            dataGridView1.Rows.Add(cantidad, "Hamburgesa", 15, cantidad * 15);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese cantidad"));
            dataGridView1.Rows.Add(cantidad, "Tacos", 15, cantidad * 15);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese cantidad"));
            dataGridView1.Rows.Add(cantidad, "Gaseosa", 15, cantidad * 15);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int cantidad = Convert.ToInt16(Interaction.InputBox("Ingrese cantidad"));
            dataGridView1.Rows.Add(cantidad, "Nachos", 15, cantidad * 15);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int suma = 0;
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                suma += (int)fila.Cells[3].Value;
            }
            txtTotal.text = suma.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnNuevaOrden_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }
    }
}
