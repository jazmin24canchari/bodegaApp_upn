using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace bodegaApp
{
    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
    }

    public partial class Form1 : Form
    {
        private List<Producto> listaProductos = new List<Producto>();
        private string archivoProductos = "productos.txt";

        public Form1()
        {
            InitializeComponent();
            CargarProductosDesdeArchivo();
            ActualizarTabla();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if (BuscarProductoPorCodigo(txtCodigo.Text) != null)
            {
                MessageBox.Show("Ya existe un producto con ese código.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto nuevo = new Producto
            {
                Codigo = txtCodigo.Text.Trim().ToUpper(),
                Nombre = txtNombre.Text.Trim(),
                Precio = double.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text),
                Categoria = cmbCategoria.Text
            };

            listaProductos.Add(nuevo);
            GuardarProductosEnArchivo();
            ActualizarTabla();
            LimpiarCampos();
            MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Producto BuscarProductoPorCodigo(string codigo)
        {
            foreach (Producto p in listaProductos)
            {
                if (p.Codigo.Equals(codigo.Trim().ToUpper()))
                    return p;
            }
            return null;
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos()) return;

            string codigoSeleccionado = dgvProductos.SelectedRows[0].Cells["colCodigo"].Value.ToString();
            Producto producto = BuscarProductoPorCodigo(codigoSeleccionado);

            if (producto != null)
            {
                producto.Nombre = txtNombre.Text.Trim();
                producto.Precio = double.Parse(txtPrecio.Text);
                producto.Stock = int.Parse(txtStock.Text);
                producto.Categoria = cmbCategoria.Text;

                GuardarProductosEnArchivo();
                ActualizarTabla();
                LimpiarCampos();
                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro de que desea eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                string codigoSeleccionado = dgvProductos.SelectedRows[0].Cells["colCodigo"].Value.ToString();
                Producto producto = BuscarProductoPorCodigo(codigoSeleccionado);

                if (producto != null)
                {
                    listaProductos.Remove(producto);
                    GuardarProductosEnArchivo();
                    ActualizarTabla();
                    LimpiarCampos();
                    MessageBox.Show("Producto eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string textoBusqueda = txtBuscar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                ActualizarTabla();
                return;
            }

            dgvProductos.Rows.Clear();

            foreach (Producto p in listaProductos)
            {
                if (p.Nombre.ToLower().Contains(textoBusqueda) ||
                    p.Codigo.ToLower().Contains(textoBusqueda) ||
                    p.Categoria.ToLower().Contains(textoBusqueda))
                {
                    dgvProductos.Rows.Add(p.Codigo, p.Nombre, p.Precio.ToString("F2"), p.Stock, p.Categoria);
                }
            }

            if (dgvProductos.Rows.Count == 0)
                MessageBox.Show("No se encontraron productos con ese criterio.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GuardarProductosEnArchivo()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(archivoProductos, false))
                {
                    foreach (Producto p in listaProductos)
                    {
                        sw.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio}|{p.Stock}|{p.Categoria}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductosDesdeArchivo()
        {
            if (!File.Exists(archivoProductos)) return;

            try
            {
                string[] lineas = File.ReadAllLines(archivoProductos);

                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split('|');
                    if (partes.Length == 5)
                    {
                        Producto p = new Producto
                        {
                            Codigo = partes[0],
                            Nombre = partes[1],
                            Precio = double.Parse(partes[2]),
                            Stock = int.Parse(partes[3]),
                            Categoria = partes[4]
                        };
                        listaProductos.Add(p);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarTabla()
        {
            dgvProductos.Rows.Clear();
            foreach (Producto p in listaProductos)
            {
                dgvProductos.Rows.Add(p.Codigo, p.Nombre, p.Precio.ToString("F2"), p.Stock, p.Categoria);
            }
            lblTotal.Text = $"Total de productos: {listaProductos.Count}";
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(txtPrecio.Text, out _))
            {
                MessageBox.Show("El precio debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStock.Text, out _))
            {
                MessageBox.Show("El stock debe ser un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";
            cmbCategoria.SelectedIndex = -1;
            txtBuscar.Text = "";
        }

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
                txtCodigo.Text = fila.Cells["colCodigo"].Value.ToString();
                txtNombre.Text = fila.Cells["colNombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["colPrecio"].Value.ToString();
                txtStock.Text = fila.Cells["colStock"].Value.ToString();
                cmbCategoria.Text = fila.Cells["colCategoria"].Value.ToString();
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ActualizarTabla();
        }
    }
}