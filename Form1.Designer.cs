namespace bodegaApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            this.Text = "Sistema de Bodega - Tienda de Abarrotes";
            this.Size = new System.Drawing.Size(900, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 620);

            this.lblTitulo.Text = "Sistema de Gestion de Bodega";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 80, 150);
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.Size = new System.Drawing.Size(500, 30);

            this.lblCodigo.Text = "Codigo:";
            this.lblCodigo.Location = new System.Drawing.Point(20, 60);
            this.lblCodigo.Size = new System.Drawing.Size(100, 23);
            this.lblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtCodigo.Location = new System.Drawing.Point(130, 58);
            this.txtCodigo.Size = new System.Drawing.Size(150, 23);
            this.txtCodigo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;

            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Location = new System.Drawing.Point(20, 102);
            this.lblNombre.Size = new System.Drawing.Size(100, 23);
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtNombre.Location = new System.Drawing.Point(130, 100);
            this.txtNombre.Size = new System.Drawing.Size(220, 23);

            this.lblPrecio.Text = "Precio (S/.):";
            this.lblPrecio.Location = new System.Drawing.Point(20, 144);
            this.lblPrecio.Size = new System.Drawing.Size(100, 23);
            this.lblPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtPrecio.Location = new System.Drawing.Point(130, 142);
            this.txtPrecio.Size = new System.Drawing.Size(100, 23);

            this.lblStock.Text = "Stock:";
            this.lblStock.Location = new System.Drawing.Point(20, 186);
            this.lblStock.Size = new System.Drawing.Size(100, 23);
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtStock.Location = new System.Drawing.Point(130, 184);
            this.txtStock.Size = new System.Drawing.Size(100, 23);

            this.lblCategoria.Text = "Categoria:";
            this.lblCategoria.Location = new System.Drawing.Point(20, 228);
            this.lblCategoria.Size = new System.Drawing.Size(100, 23);
            this.lblCategoria.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cmbCategoria.Location = new System.Drawing.Point(130, 226);
            this.cmbCategoria.Size = new System.Drawing.Size(160, 23);
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Items.AddRange(new object[] {
                "Granos y Cereales", "Lacteos", "Bebidas", "Limpieza",
                "Conservas", "Snacks", "Frutas y Verduras", "Otros"
            });

            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Location = new System.Drawing.Point(20, 280);
            this.btnAgregar.Size = new System.Drawing.Size(120, 34);
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(46, 117, 182);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);

            this.btnModificar.Text = "Modificar";
            this.btnModificar.Location = new System.Drawing.Point(148, 280);
            this.btnModificar.Size = new System.Drawing.Size(120, 34);
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(68, 150, 70);
            this.btnModificar.ForeColor = System.Drawing.Color.White;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnModificar.Click += new System.EventHandler(this.BtnModificar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(276, 280);
            this.btnEliminar.Size = new System.Drawing.Size(120, 34);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);

            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(404, 280);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 34);
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);

            this.lblBuscar.Text = "Buscar:";
            this.lblBuscar.Location = new System.Drawing.Point(20, 334);
            this.lblBuscar.Size = new System.Drawing.Size(70, 23);

            this.txtBuscar.Location = new System.Drawing.Point(95, 330);
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);

            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Location = new System.Drawing.Point(300, 330);
            this.btnBuscar.Size = new System.Drawing.Size(80, 26);
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(46, 117, 182);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);

            this.dgvProductos.Location = new System.Drawing.Point(20, 368);
            this.dgvProductos.Size = new System.Drawing.Size(840, 180);
            this.dgvProductos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvProductos_CellClick);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 80, 150);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvProductos.EnableHeadersVisualStyles = false;
            this.dgvProductos.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 252);

            this.colCodigo.HeaderText = "Codigo";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.FillWeight = 80;

            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.FillWeight = 200;

            this.colPrecio.HeaderText = "Precio (S/.)";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.FillWeight = 90;
            this.colPrecio.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;

            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colStock.FillWeight = 70;
            this.colStock.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.colCategoria.HeaderText = "Categoria";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.FillWeight = 130;

            this.dgvProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colCodigo, this.colNombre, this.colPrecio, this.colStock, this.colCategoria
            });

            this.lblTotal.Text = "Total de productos: 0";
            this.lblTotal.Location = new System.Drawing.Point(20, 555);
            this.lblTotal.Size = new System.Drawing.Size(300, 22);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo,
                this.lblCodigo, this.txtCodigo,
                this.lblNombre, this.txtNombre,
                this.lblPrecio, this.txtPrecio,
                this.lblStock, this.txtStock,
                this.lblCategoria, this.cmbCategoria,
                this.btnAgregar, this.btnModificar, this.btnEliminar, this.btnLimpiar,
                this.lblBuscar, this.txtBuscar, this.btnBuscar,
                this.dgvProductos,
                this.lblTotal
            });

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
    }
}