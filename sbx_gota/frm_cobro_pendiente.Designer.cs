namespace sbx_gota
{
    partial class frm_cobro_pendiente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_cobro_pendiente));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_acciones = new System.Windows.Forms.Panel();
            this.btn_exportar_excel = new System.Windows.Forms.Button();
            this.cbx_estado = new System.Windows.Forms.ComboBox();
            this.cbx_con_mora = new System.Windows.Forms.ComboBox();
            this.cbx_tipo_filtro = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Ffin = new System.Windows.Forms.Label();
            this.dtp_fecha_fin = new System.Windows.Forms.DateTimePicker();
            this.dtp_fecha_ini = new System.Windows.Forms.DateTimePicker();
            this.cbx_dia_semana = new System.Windows.Forms.ComboBox();
            this.btn_buscar = new System.Windows.Forms.Button();
            this.txt_buscar = new System.Windows.Forms.TextBox();
            this.dtg_cobro_pendiente = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.pnl_acciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_cobro_pendiente)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1435, 32);
            this.panel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label1.Location = new System.Drawing.Point(11, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pagos pendientes";
            // 
            // pnl_acciones
            // 
            this.pnl_acciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_acciones.Controls.Add(this.btn_exportar_excel);
            this.pnl_acciones.Controls.Add(this.cbx_estado);
            this.pnl_acciones.Controls.Add(this.cbx_con_mora);
            this.pnl_acciones.Controls.Add(this.cbx_tipo_filtro);
            this.pnl_acciones.Controls.Add(this.label2);
            this.pnl_acciones.Controls.Add(this.Ffin);
            this.pnl_acciones.Controls.Add(this.dtp_fecha_fin);
            this.pnl_acciones.Controls.Add(this.dtp_fecha_ini);
            this.pnl_acciones.Controls.Add(this.cbx_dia_semana);
            this.pnl_acciones.Controls.Add(this.btn_buscar);
            this.pnl_acciones.Controls.Add(this.txt_buscar);
            this.pnl_acciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_acciones.Location = new System.Drawing.Point(0, 32);
            this.pnl_acciones.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_acciones.Name = "pnl_acciones";
            this.pnl_acciones.Size = new System.Drawing.Size(1435, 50);
            this.pnl_acciones.TabIndex = 11;
            // 
            // btn_exportar_excel
            // 
            this.btn_exportar_excel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_exportar_excel.BackColor = System.Drawing.SystemColors.Menu;
            this.btn_exportar_excel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_exportar_excel.FlatAppearance.BorderSize = 0;
            this.btn_exportar_excel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btn_exportar_excel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exportar_excel.Image = ((System.Drawing.Image)(resources.GetObject("btn_exportar_excel.Image")));
            this.btn_exportar_excel.Location = new System.Drawing.Point(87, 11);
            this.btn_exportar_excel.Margin = new System.Windows.Forms.Padding(4);
            this.btn_exportar_excel.Name = "btn_exportar_excel";
            this.btn_exportar_excel.Size = new System.Drawing.Size(27, 25);
            this.btn_exportar_excel.TabIndex = 17;
            this.btn_exportar_excel.UseVisualStyleBackColor = false;
            this.btn_exportar_excel.Click += new System.EventHandler(this.btn_exportar_excel_Click);
            // 
            // cbx_estado
            // 
            this.cbx_estado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbx_estado.AutoCompleteCustomSource.AddRange(new string[] {
            "Cedula",
            "Cedula Extranjera",
            "Tarjeta de identidad"});
            this.cbx_estado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_estado.FormattingEnabled = true;
            this.cbx_estado.Items.AddRange(new object[] {
            "Pendiente",
            "Pago parcial",
            "Pago superior",
            "Pago",
            "Todos"});
            this.cbx_estado.Location = new System.Drawing.Point(122, 11);
            this.cbx_estado.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_estado.Name = "cbx_estado";
            this.cbx_estado.Size = new System.Drawing.Size(143, 24);
            this.cbx_estado.TabIndex = 16;
            // 
            // cbx_con_mora
            // 
            this.cbx_con_mora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbx_con_mora.AutoCompleteCustomSource.AddRange(new string[] {
            "Cedula",
            "Cedula Extranjera",
            "Tarjeta de identidad"});
            this.cbx_con_mora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_con_mora.FormattingEnabled = true;
            this.cbx_con_mora.Items.AddRange(new object[] {
            "Todos",
            "En mora",
            "campo mora > 0",
            "En mora & campo mora > 0",
            "Sin mora",
            "Sin mora & campo mora > 0"});
            this.cbx_con_mora.Location = new System.Drawing.Point(274, 11);
            this.cbx_con_mora.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_con_mora.Name = "cbx_con_mora";
            this.cbx_con_mora.Size = new System.Drawing.Size(181, 24);
            this.cbx_con_mora.TabIndex = 15;
            this.cbx_con_mora.SelectedIndexChanged += new System.EventHandler(this.cbx_con_mora_SelectedIndexChanged);
            // 
            // cbx_tipo_filtro
            // 
            this.cbx_tipo_filtro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbx_tipo_filtro.AutoCompleteCustomSource.AddRange(new string[] {
            "Cedula",
            "Cedula Extranjera",
            "Tarjeta de identidad"});
            this.cbx_tipo_filtro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_tipo_filtro.FormattingEnabled = true;
            this.cbx_tipo_filtro.Items.AddRange(new object[] {
            "Por fecha",
            "Todos"});
            this.cbx_tipo_filtro.Location = new System.Drawing.Point(463, 10);
            this.cbx_tipo_filtro.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_tipo_filtro.Name = "cbx_tipo_filtro";
            this.cbx_tipo_filtro.Size = new System.Drawing.Size(143, 24);
            this.cbx_tipo_filtro.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(618, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "F.Ini";
            // 
            // Ffin
            // 
            this.Ffin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Ffin.AutoSize = true;
            this.Ffin.Location = new System.Drawing.Point(873, 15);
            this.Ffin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Ffin.Name = "Ffin";
            this.Ffin.Size = new System.Drawing.Size(36, 16);
            this.Ffin.TabIndex = 12;
            this.Ffin.Text = "F.Fin";
            // 
            // dtp_fecha_fin
            // 
            this.dtp_fecha_fin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp_fecha_fin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_fecha_fin.Location = new System.Drawing.Point(918, 11);
            this.dtp_fecha_fin.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_fecha_fin.Name = "dtp_fecha_fin";
            this.dtp_fecha_fin.Size = new System.Drawing.Size(171, 22);
            this.dtp_fecha_fin.TabIndex = 11;
            // 
            // dtp_fecha_ini
            // 
            this.dtp_fecha_ini.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp_fecha_ini.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_fecha_ini.Location = new System.Drawing.Point(662, 11);
            this.dtp_fecha_ini.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_fecha_ini.Name = "dtp_fecha_ini";
            this.dtp_fecha_ini.Size = new System.Drawing.Size(201, 22);
            this.dtp_fecha_ini.TabIndex = 10;
            // 
            // cbx_dia_semana
            // 
            this.cbx_dia_semana.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbx_dia_semana.AutoCompleteCustomSource.AddRange(new string[] {
            "Cedula",
            "Cedula Extranjera",
            "Tarjeta de identidad"});
            this.cbx_dia_semana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_dia_semana.FormattingEnabled = true;
            this.cbx_dia_semana.Items.AddRange(new object[] {
            "Todos",
            "Lunes",
            "Martes",
            "Miercoles",
            "Jueves",
            "Viernes",
            "Sabado",
            "Domingo"});
            this.cbx_dia_semana.Location = new System.Drawing.Point(0, 39);
            this.cbx_dia_semana.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_dia_semana.Name = "cbx_dia_semana";
            this.cbx_dia_semana.Size = new System.Drawing.Size(33, 24);
            this.cbx_dia_semana.TabIndex = 9;
            this.cbx_dia_semana.Visible = false;
            // 
            // btn_buscar
            // 
            this.btn_buscar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_buscar.BackColor = System.Drawing.SystemColors.Control;
            this.btn_buscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_buscar.FlatAppearance.BorderSize = 0;
            this.btn_buscar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btn_buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_buscar.Image = ((System.Drawing.Image)(resources.GetObject("btn_buscar.Image")));
            this.btn_buscar.Location = new System.Drawing.Point(1369, 7);
            this.btn_buscar.Margin = new System.Windows.Forms.Padding(4);
            this.btn_buscar.Name = "btn_buscar";
            this.btn_buscar.Size = new System.Drawing.Size(29, 27);
            this.btn_buscar.TabIndex = 8;
            this.btn_buscar.UseVisualStyleBackColor = false;
            this.btn_buscar.Click += new System.EventHandler(this.btn_buscar_Click);
            // 
            // txt_buscar
            // 
            this.txt_buscar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_buscar.ForeColor = System.Drawing.Color.Gray;
            this.txt_buscar.Location = new System.Drawing.Point(1098, 10);
            this.txt_buscar.Margin = new System.Windows.Forms.Padding(4);
            this.txt_buscar.Name = "txt_buscar";
            this.txt_buscar.Size = new System.Drawing.Size(261, 22);
            this.txt_buscar.TabIndex = 7;
            this.txt_buscar.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_buscar_KeyUp);
            // 
            // dtg_cobro_pendiente
            // 
            this.dtg_cobro_pendiente.AllowUserToAddRows = false;
            this.dtg_cobro_pendiente.AllowUserToDeleteRows = false;
            this.dtg_cobro_pendiente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkSeaGreen;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg_cobro_pendiente.DefaultCellStyle = dataGridViewCellStyle1;
            this.dtg_cobro_pendiente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtg_cobro_pendiente.Location = new System.Drawing.Point(0, 82);
            this.dtg_cobro_pendiente.Margin = new System.Windows.Forms.Padding(4);
            this.dtg_cobro_pendiente.Name = "dtg_cobro_pendiente";
            this.dtg_cobro_pendiente.ReadOnly = true;
            this.dtg_cobro_pendiente.RowHeadersWidth = 51;
            this.dtg_cobro_pendiente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtg_cobro_pendiente.Size = new System.Drawing.Size(1435, 472);
            this.dtg_cobro_pendiente.TabIndex = 12;
            this.dtg_cobro_pendiente.DoubleClick += new System.EventHandler(this.dtg_cobro_pendiente_DoubleClick);
            // 
            // frm_cobro_pendiente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1435, 554);
            this.Controls.Add(this.dtg_cobro_pendiente);
            this.Controls.Add(this.pnl_acciones);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1450, 591);
            this.Name = "frm_cobro_pendiente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_cobro_pendiente";
            this.Load += new System.EventHandler(this.frm_cobro_pendiente_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnl_acciones.ResumeLayout(false);
            this.pnl_acciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_cobro_pendiente)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnl_acciones;
        private System.Windows.Forms.Button btn_buscar;
        private System.Windows.Forms.TextBox txt_buscar;
        private System.Windows.Forms.DataGridView dtg_cobro_pendiente;
        private System.Windows.Forms.ComboBox cbx_dia_semana;
        private System.Windows.Forms.DateTimePicker dtp_fecha_fin;
        private System.Windows.Forms.Label Ffin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtp_fecha_ini;
        private System.Windows.Forms.ComboBox cbx_tipo_filtro;
        private System.Windows.Forms.ComboBox cbx_con_mora;
        private System.Windows.Forms.ComboBox cbx_estado;
        private System.Windows.Forms.Button btn_exportar_excel;
    }
}