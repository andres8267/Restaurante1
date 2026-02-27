using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Restaurante1 
{
    public partial class Form1 : Form
    {
        private List<Producto> menu;
        private CalculadoraVenta calculadora;
        private MenuService menuService;

        public Form1()
        {
            InitializeComponent();
            calculadora = CalculadoraVenta.Instancia;
            menuService = MenuService.Instancia;

            calculadora.TotalesActualizados += MostrarTotales;
        }

        private void CargarMenuEnGrid()
        {
            foreach (var producto in menu)
            {
                dgvMenu.Rows.Add(producto.Nombre, producto.Precio);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (menu == null || menu.Count < 8)
            {
                MessageBox.Show("El menú no está cargado correctamente.");
                return;
            }

            int h = int.TryParse(txtHamburguesa.Text, out int valH) ? valH : 0;
            int c = int.TryParse(txtCerveza.Text, out int valC) ? valC : 0;
            int g = int.TryParse(txtGaseosa.Text, out int valG) ? valG : 0;
            int e1 = int.TryParse(txtEnsalada.Text, out int valE) ? valE : 0;
            int s = int.TryParse(txtSalchichas.Text, out int valS) ? valS : 0;
            int r = int.TryParse(txtRefresco.Text, out int valR) ? valR : 0;
            int so = int.TryParse(txtSopa.Text, out int valSo) ? valSo : 0;
            int p = int.TryParse(txtPostre.Text, out int valP) ? valP : 0;

            var productosSeleccionados = new Dictionary<Producto, int>
            {
                { menu[0], h },
                { menu[1], c },
                { menu[2], g },
                { menu[3], e1 },
                { menu[4], s },
                { menu[5], r },
                { menu[6], so },
                { menu[7], p }
             };

            calculadora.ProcesarVenta(productosSeleccionados);

        }

        private void MostrarTotales(decimal subtotal, decimal impuesto, decimal total)
        {
            txtSubtotal.Text = subtotal.ToString("F2");
            txtImpuesto.Text = impuesto.ToString("F2");
            txtTotal.Text = total.ToString("F2");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            menu = menuService.ObtenerMenu();
            CargarMenuEnGrid();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dgvMenu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtHamburguesa_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSubtotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCerveza_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGaseosa_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEnsalada_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSalchichas_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRefresco_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSopa_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPostre_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar cantidades
            txtHamburguesa.Clear();
            txtCerveza.Clear();
            txtGaseosa.Clear();
            txtEnsalada.Clear();
            txtSalchichas.Clear();
            txtRefresco.Clear();
            txtSopa.Clear();
            txtPostre.Clear();

            // Limpiar resultados
            txtSubtotal.Clear();
            txtImpuesto.Clear();
            txtTotal.Clear();

        }



        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void txtImpuesto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvMenu_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
