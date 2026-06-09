using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class lblmodelo : Form
    {
        public lblmodelo()
        {
            InitializeComponent();
        }
        impuesto miimpuesto = new impuesto();

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlaca_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtavalúo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void cmbperiodopagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtpfechapago.Value = dtpfecha.Value.AddMonths(int.Parse(cmbperiodopagar.Text));
        }

        private void btnguardarcalcular_Click(object sender, EventArgs e)
        {
            miimpuesto.Placa = txtplaca.Text;
            miimpuesto.Tipo = cmbtipo.ToString();
            miimpuesto.Modelo = txtmodelo.Text;
            miimpuesto.Marca = cmbmarca.ToString();
            miimpuesto.Avaluocomercial =decimal.Parse (txtavalúo.Text);
            miimpuesto.Fecha = dtpfecha.ToString();
            miimpuesto.Fechapago = dtpfechapago.ToString();
            miimpuesto.Nombre = txtnombre.Text;
            miimpuesto.Identificacion =int.Parse (txtcedula.Text);
           

            lblplaca.Text = miimpuesto.Placa;
            lbltipode.Text = miimpuesto.Tipo;
            lblmode.Text = miimpuesto.Modelo;
            lblmarca.Text = miimpuesto.Marca;
            lblvaluo.Text = miimpuesto.Avaluocomercial.ToString();
            lblfecha.Text = miimpuesto.Fecha;
            lblseño.Text = miimpuesto.Nombre;
            lblcedu.Text = miimpuesto.Identificacion.ToString();
            
                 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label13_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_3(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
