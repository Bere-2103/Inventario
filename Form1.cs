using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventario
{
    public partial class Form1 : Form
    {
        Dictionary<string, Producto> inventario = new Dictionary<string, Producto>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;
            string nombre = txtNombre.Text;
            int cantidad;

            if (nombre == "")
            {
                MessageBox.Show("Ingrese el nombre del producto");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            if (inventario.ContainsKey(codigo))
            {
                MessageBox.Show("El código ya existe");
                return;
            }

            inventario.Add(codigo, new Producto(nombre, cantidad));
            MessageBox.Show("Producto agregado correctamente");
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;

            if (inventario.ContainsKey(codigo))
            {
                Producto p = inventario[codigo];
                MessageBox.Show($"Nombre: {p.Nombre}\nCantidad: {p.Cantidad}");
            }
            else
            {
                MessageBox.Show("El producto no existe");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;
            int cantidad;

            if (!inventario.ContainsKey(codigo))
            {
                MessageBox.Show("El producto no existe");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            inventario[codigo].Cantidad = cantidad;
            MessageBox.Show("Stock actualizado");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;

            if (!inventario.ContainsKey(codigo))
            {
                MessageBox.Show("El producto no existe");
                return;
            }

            if (inventario[codigo].Cantidad == 0)
            {
                inventario.Remove(codigo);
                MessageBox.Show("Producto eliminado");
            }
            else
            {
                MessageBox.Show("El producto aún tiene stock");
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lstInventario.Items.Clear();

            foreach (var item in inventario)
            {
                lstInventario.Items.Add(
                    $"{item.Key} | {item.Value.Nombre} | {item.Value.Cantidad} unidades"
                );
            }
        }

       
    }
}
