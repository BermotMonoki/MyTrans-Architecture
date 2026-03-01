namespace MyTrans.App.Controles
{
    partial class Vehicle
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Vehicle));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxListeVehicule = new System.Windows.Forms.GroupBox();
            this.metroGridListeVehicule = new MetroFramework.Controls.MetroGrid();
            this.bindingNavigatorVehicule = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnMessageInfo = new System.Windows.Forms.Button();
            this.btnMessageSucces = new System.Windows.Forms.Button();
            this.panelBoutons = new System.Windows.Forms.Panel();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.groupBoxDetailsVehicule = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtNombrePassagers = new System.Windows.Forms.NumericUpDown();
            this.txtPoids = new System.Windows.Forms.NumericUpDown();
            this.panelLigne = new System.Windows.Forms.Panel();
            this.panelAvion = new System.Windows.Forms.Panel();
            this.txtCapaciteReservoir = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.panelTrain = new System.Windows.Forms.Panel();
            this.txtNombreWagons = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.radioButtonAvion = new System.Windows.Forms.RadioButton();
            this.radioButtonTrain = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtIdVehicule = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonImageTrain = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxListeVehicule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListeVehicule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorVehicule)).BeginInit();
            this.bindingNavigatorVehicule.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelBoutons.SuspendLayout();
            this.groupBoxDetailsVehicule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNombrePassagers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPoids)).BeginInit();
            this.panelAvion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCapaciteReservoir)).BeginInit();
            this.panelTrain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNombreWagons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxListeVehicule);
            this.splitContainer1.Panel1.Controls.Add(this.bindingNavigatorVehicule);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Panel2.Controls.Add(this.panelBoutons);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxDetailsVehicule);
            this.splitContainer1.Panel2.Controls.Add(this.buttonImageTrain);
            this.splitContainer1.Panel2.Controls.Add(this.button1);
            this.splitContainer1.Panel2.Controls.Add(this.btnExit);
            this.splitContainer1.Size = new System.Drawing.Size(1093, 660);
            this.splitContainer1.SplitterDistance = 559;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBoxListeVehicule
            // 
            this.groupBoxListeVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxListeVehicule.Controls.Add(this.metroGridListeVehicule);
            this.groupBoxListeVehicule.Location = new System.Drawing.Point(0, 25);
            this.groupBoxListeVehicule.Name = "groupBoxListeVehicule";
            this.groupBoxListeVehicule.Size = new System.Drawing.Size(555, 633);
            this.groupBoxListeVehicule.TabIndex = 33;
            this.groupBoxListeVehicule.TabStop = false;
            this.groupBoxListeVehicule.Text = "Liste de véhicules";
            // 
            // metroGridListeVehicule
            // 
            this.metroGridListeVehicule.AllowUserToAddRows = false;
            this.metroGridListeVehicule.AllowUserToDeleteRows = false;
            this.metroGridListeVehicule.AllowUserToResizeRows = false;
            this.metroGridListeVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.metroGridListeVehicule.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListeVehicule.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.metroGridListeVehicule.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.metroGridListeVehicule.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListeVehicule.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.metroGridListeVehicule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.metroGridListeVehicule.DefaultCellStyle = dataGridViewCellStyle2;
            this.metroGridListeVehicule.EnableHeadersVisualStyles = false;
            this.metroGridListeVehicule.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.metroGridListeVehicule.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListeVehicule.Location = new System.Drawing.Point(3, 20);
            this.metroGridListeVehicule.Name = "metroGridListeVehicule";
            this.metroGridListeVehicule.ReadOnly = true;
            this.metroGridListeVehicule.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListeVehicule.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.metroGridListeVehicule.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.metroGridListeVehicule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.metroGridListeVehicule.Size = new System.Drawing.Size(549, 610);
            this.metroGridListeVehicule.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroGridListeVehicule.TabIndex = 2;
            this.metroGridListeVehicule.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.metroGridListeVehicule_CellClick);
            // 
            // bindingNavigatorVehicule
            // 
            this.bindingNavigatorVehicule.AddNewItem = null;
            this.bindingNavigatorVehicule.CountItem = this.bindingNavigatorCountItem;
            this.bindingNavigatorVehicule.DeleteItem = null;
            this.bindingNavigatorVehicule.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2});
            this.bindingNavigatorVehicule.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.bindingNavigatorVehicule.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigatorVehicule.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.bindingNavigatorVehicule.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.bindingNavigatorVehicule.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.bindingNavigatorVehicule.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.bindingNavigatorVehicule.Name = "bindingNavigatorVehicule";
            this.bindingNavigatorVehicule.PositionItem = this.bindingNavigatorPositionItem;
            this.bindingNavigatorVehicule.Size = new System.Drawing.Size(555, 25);
            this.bindingNavigatorVehicule.TabIndex = 0;
            this.bindingNavigatorVehicule.Text = "bindingNavigator1";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Nombre total d\'éléments";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Placer en premier";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Déplacer vers le haut";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Position actuelle";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Déplacer vers le bas";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Placer en dernier";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.Controls.Add(this.btnMessageInfo);
            this.panel1.Controls.Add(this.btnMessageSucces);
            this.panel1.Location = new System.Drawing.Point(15, 494);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(492, 67);
            this.panel1.TabIndex = 39;
            // 
            // btnMessageInfo
            // 
            this.btnMessageInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMessageInfo.Cursor = System.Windows.Forms.Cursors.Cross;
            this.btnMessageInfo.FlatAppearance.BorderSize = 0;
            this.btnMessageInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMessageInfo.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMessageInfo.ForeColor = System.Drawing.Color.Blue;
            this.btnMessageInfo.Image = global::MyTrans.App.Properties.Resources.Info_18px;
            this.btnMessageInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMessageInfo.Location = new System.Drawing.Point(110, 15);
            this.btnMessageInfo.Name = "btnMessageInfo";
            this.btnMessageInfo.Size = new System.Drawing.Size(256, 34);
            this.btnMessageInfo.TabIndex = 0;
            this.btnMessageInfo.Text = "Veuillez remplir les champs requis";
            this.btnMessageInfo.UseVisualStyleBackColor = true;
            this.btnMessageInfo.Visible = false;
            // 
            // btnMessageSucces
            // 
            this.btnMessageSucces.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMessageSucces.Cursor = System.Windows.Forms.Cursors.Cross;
            this.btnMessageSucces.FlatAppearance.BorderSize = 0;
            this.btnMessageSucces.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMessageSucces.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMessageSucces.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnMessageSucces.Image = global::MyTrans.App.Properties.Resources.Ok_18px;
            this.btnMessageSucces.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMessageSucces.Location = new System.Drawing.Point(110, 15);
            this.btnMessageSucces.Name = "btnMessageSucces";
            this.btnMessageSucces.Size = new System.Drawing.Size(256, 34);
            this.btnMessageSucces.TabIndex = 0;
            this.btnMessageSucces.Text = "Ajout effectué avec succes";
            this.btnMessageSucces.UseVisualStyleBackColor = true;
            this.btnMessageSucces.Visible = false;
            // 
            // panelBoutons
            // 
            this.panelBoutons.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBoutons.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panelBoutons.Controls.Add(this.btnSupprimer);
            this.panelBoutons.Controls.Add(this.btnNouveau);
            this.panelBoutons.Controls.Add(this.btnModifier);
            this.panelBoutons.Controls.Add(this.btnAjouter);
            this.panelBoutons.Location = new System.Drawing.Point(14, 571);
            this.panelBoutons.Name = "panelBoutons";
            this.panelBoutons.Size = new System.Drawing.Size(493, 74);
            this.panelBoutons.TabIndex = 7;
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSupprimer.FlatAppearance.BorderSize = 0;
            this.btnSupprimer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnSupprimer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimer.Image = global::MyTrans.App.Properties.Resources.Delete_File_24px;
            this.btnSupprimer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSupprimer.Location = new System.Drawing.Point(366, 14);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(105, 45);
            this.btnSupprimer.TabIndex = 41;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNouveau.FlatAppearance.BorderSize = 0;
            this.btnNouveau.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnNouveau.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNouveau.Image = global::MyTrans.App.Properties.Resources.Add_New_24px;
            this.btnNouveau.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNouveau.Location = new System.Drawing.Point(17, 14);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(84, 45);
            this.btnNouveau.TabIndex = 40;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnModifier.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.Image = global::MyTrans.App.Properties.Resources.Edit_File_24px;
            this.btnModifier.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnModifier.Location = new System.Drawing.Point(244, 14);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(87, 45);
            this.btnModifier.TabIndex = 42;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnAjouter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.Image = global::MyTrans.App.Properties.Resources.Add_File_24px;
            this.btnAjouter.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAjouter.Location = new System.Drawing.Point(129, 14);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(83, 45);
            this.btnAjouter.TabIndex = 43;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // groupBoxDetailsVehicule
            // 
            this.groupBoxDetailsVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDetailsVehicule.Controls.Add(this.btnRefresh);
            this.groupBoxDetailsVehicule.Controls.Add(this.txtNombrePassagers);
            this.groupBoxDetailsVehicule.Controls.Add(this.txtPoids);
            this.groupBoxDetailsVehicule.Controls.Add(this.panelLigne);
            this.groupBoxDetailsVehicule.Controls.Add(this.panelAvion);
            this.groupBoxDetailsVehicule.Controls.Add(this.panelTrain);
            this.groupBoxDetailsVehicule.Controls.Add(this.radioButtonAvion);
            this.groupBoxDetailsVehicule.Controls.Add(this.radioButtonTrain);
            this.groupBoxDetailsVehicule.Controls.Add(this.label4);
            this.groupBoxDetailsVehicule.Controls.Add(this.label3);
            this.groupBoxDetailsVehicule.Controls.Add(this.label2);
            this.groupBoxDetailsVehicule.Controls.Add(this.label5);
            this.groupBoxDetailsVehicule.Controls.Add(this.txtIdVehicule);
            this.groupBoxDetailsVehicule.Controls.Add(this.label1);
            this.groupBoxDetailsVehicule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxDetailsVehicule.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxDetailsVehicule.Location = new System.Drawing.Point(15, 118);
            this.groupBoxDetailsVehicule.Name = "groupBoxDetailsVehicule";
            this.groupBoxDetailsVehicule.Size = new System.Drawing.Size(495, 370);
            this.groupBoxDetailsVehicule.TabIndex = 36;
            this.groupBoxDetailsVehicule.TabStop = false;
            this.groupBoxDetailsVehicule.Text = "Détails du véhicule";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Image = global::MyTrans.App.Properties.Resources.Reset_18px;
            this.btnRefresh.Location = new System.Drawing.Point(474, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(16, 23);
            this.btnRefresh.TabIndex = 40;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtNombrePassagers
            // 
            this.txtNombrePassagers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombrePassagers.Location = new System.Drawing.Point(217, 123);
            this.txtNombrePassagers.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.txtNombrePassagers.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.txtNombrePassagers.Name = "txtNombrePassagers";
            this.txtNombrePassagers.Size = new System.Drawing.Size(199, 24);
            this.txtNombrePassagers.TabIndex = 10;
            this.txtNombrePassagers.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // txtPoids
            // 
            this.txtPoids.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPoids.Location = new System.Drawing.Point(217, 85);
            this.txtPoids.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.txtPoids.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.txtPoids.Name = "txtPoids";
            this.txtPoids.Size = new System.Drawing.Size(199, 24);
            this.txtPoids.TabIndex = 10;
            this.txtPoids.ThousandsSeparator = true;
            this.txtPoids.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.txtPoids.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPoids_KeyPress);
            // 
            // panelLigne
            // 
            this.panelLigne.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelLigne.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLigne.Location = new System.Drawing.Point(0, 197);
            this.panelLigne.Name = "panelLigne";
            this.panelLigne.Size = new System.Drawing.Size(492, 1);
            this.panelLigne.TabIndex = 9;
            this.panelLigne.Visible = false;
            // 
            // panelAvion
            // 
            this.panelAvion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelAvion.Controls.Add(this.txtCapaciteReservoir);
            this.panelAvion.Controls.Add(this.label7);
            this.panelAvion.Location = new System.Drawing.Point(258, 204);
            this.panelAvion.Name = "panelAvion";
            this.panelAvion.Size = new System.Drawing.Size(227, 160);
            this.panelAvion.TabIndex = 8;
            this.panelAvion.Visible = false;
            // 
            // txtCapaciteReservoir
            // 
            this.txtCapaciteReservoir.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCapaciteReservoir.Location = new System.Drawing.Point(17, 52);
            this.txtCapaciteReservoir.Maximum = new decimal(new int[] {
            800,
            0,
            0,
            0});
            this.txtCapaciteReservoir.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.txtCapaciteReservoir.Name = "txtCapaciteReservoir";
            this.txtCapaciteReservoir.Size = new System.Drawing.Size(178, 24);
            this.txtCapaciteReservoir.TabIndex = 10;
            this.txtCapaciteReservoir.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Location = new System.Drawing.Point(14, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 17);
            this.label7.TabIndex = 0;
            this.label7.Text = "Capacité du reservoir en litre";
            // 
            // panelTrain
            // 
            this.panelTrain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelTrain.Controls.Add(this.txtNombreWagons);
            this.panelTrain.Controls.Add(this.label6);
            this.panelTrain.Location = new System.Drawing.Point(8, 206);
            this.panelTrain.Name = "panelTrain";
            this.panelTrain.Size = new System.Drawing.Size(227, 158);
            this.panelTrain.TabIndex = 7;
            this.panelTrain.Visible = false;
            // 
            // txtNombreWagons
            // 
            this.txtNombreWagons.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreWagons.Location = new System.Drawing.Point(25, 50);
            this.txtNombreWagons.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.txtNombreWagons.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtNombreWagons.Name = "txtNombreWagons";
            this.txtNombreWagons.Size = new System.Drawing.Size(178, 24);
            this.txtNombreWagons.TabIndex = 10;
            this.txtNombreWagons.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Location = new System.Drawing.Point(25, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 17);
            this.label6.TabIndex = 2;
            this.label6.Text = "Nombre de wagons";
            // 
            // radioButtonAvion
            // 
            this.radioButtonAvion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radioButtonAvion.AutoSize = true;
            this.radioButtonAvion.FlatAppearance.BorderSize = 0;
            this.radioButtonAvion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButtonAvion.Location = new System.Drawing.Point(282, 165);
            this.radioButtonAvion.Name = "radioButtonAvion";
            this.radioButtonAvion.Size = new System.Drawing.Size(55, 21);
            this.radioButtonAvion.TabIndex = 6;
            this.radioButtonAvion.TabStop = true;
            this.radioButtonAvion.Text = "Avion";
            this.radioButtonAvion.UseVisualStyleBackColor = true;
            this.radioButtonAvion.CheckedChanged += new System.EventHandler(this.radioButtonAvion_CheckedChanged);
            // 
            // radioButtonTrain
            // 
            this.radioButtonTrain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radioButtonTrain.AutoSize = true;
            this.radioButtonTrain.FlatAppearance.BorderSize = 0;
            this.radioButtonTrain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButtonTrain.Location = new System.Drawing.Point(217, 164);
            this.radioButtonTrain.Name = "radioButtonTrain";
            this.radioButtonTrain.Size = new System.Drawing.Size(55, 21);
            this.radioButtonTrain.TabIndex = 6;
            this.radioButtonTrain.TabStop = true;
            this.radioButtonTrain.Text = "Train";
            this.radioButtonTrain.UseVisualStyleBackColor = true;
            this.radioButtonTrain.CheckedChanged += new System.EventHandler(this.radioButtonTrain_CheckedChanged);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Location = new System.Drawing.Point(98, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Type de véhicule";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Location = new System.Drawing.Point(72, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nombre de passagers";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Location = new System.Drawing.Point(128, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Poids en Kg";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Location = new System.Drawing.Point(122, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Id vhéhicule";
            // 
            // txtIdVehicule
            // 
            this.txtIdVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdVehicule.Location = new System.Drawing.Point(217, 41);
            this.txtIdVehicule.Name = "txtIdVehicule";
            this.txtIdVehicule.ReadOnly = true;
            this.txtIdVehicule.Size = new System.Drawing.Size(199, 24);
            this.txtIdVehicule.TabIndex = 1;
            this.txtIdVehicule.MouseEnter += new System.EventHandler(this.txtIdVehicule_MouseEnter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Location = new System.Drawing.Point(122, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id vhéhicule";
            // 
            // buttonImageTrain
            // 
            this.buttonImageTrain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageTrain.BackColor = System.Drawing.Color.White;
            this.buttonImageTrain.Enabled = false;
            this.buttonImageTrain.FlatAppearance.BorderSize = 0;
            this.buttonImageTrain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonImageTrain.Image = global::MyTrans.App.Properties.Resources.Railcar_96px;
            this.buttonImageTrain.Location = new System.Drawing.Point(90, 29);
            this.buttonImageTrain.Name = "buttonImageTrain";
            this.buttonImageTrain.Size = new System.Drawing.Size(141, 84);
            this.buttonImageTrain.TabIndex = 34;
            this.buttonImageTrain.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Enabled = false;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::MyTrans.App.Properties.Resources.Airplane_Take_Off_96px;
            this.button1.Location = new System.Drawing.Point(290, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 84);
            this.button1.TabIndex = 35;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(504, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(17, 23);
            this.btnExit.TabIndex = 38;
            this.btnExit.Text = "x";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Vehicle
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Vehicle";
            this.Size = new System.Drawing.Size(1093, 660);
            this.Load += new System.EventHandler(this.Vehicle_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxListeVehicule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListeVehicule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorVehicule)).EndInit();
            this.bindingNavigatorVehicule.ResumeLayout(false);
            this.bindingNavigatorVehicule.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panelBoutons.ResumeLayout(false);
            this.groupBoxDetailsVehicule.ResumeLayout(false);
            this.groupBoxDetailsVehicule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNombrePassagers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPoids)).EndInit();
            this.panelAvion.ResumeLayout(false);
            this.panelAvion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCapaciteReservoir)).EndInit();
            this.panelTrain.ResumeLayout(false);
            this.panelTrain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtNombreWagons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.BindingNavigator bindingNavigatorVehicule;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.GroupBox groupBoxListeVehicule;
        private System.Windows.Forms.GroupBox groupBoxDetailsVehicule;
        private System.Windows.Forms.Panel panelBoutons;
        private System.Windows.Forms.RadioButton radioButtonAvion;
        private System.Windows.Forms.RadioButton radioButtonTrain;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIdVehicule;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonImageTrain;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Panel panelTrain;
        private System.Windows.Forms.Panel panelAvion;
        private System.Windows.Forms.Panel panelLigne;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.NumericUpDown txtNombrePassagers;
        private System.Windows.Forms.NumericUpDown txtPoids;
        private System.Windows.Forms.NumericUpDown txtNombreWagons;
        private System.Windows.Forms.NumericUpDown txtCapaciteReservoir;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnMessageSucces;
        private System.Windows.Forms.Button btnMessageInfo;
        private System.Windows.Forms.Button btnRefresh;
        private MetroFramework.Controls.MetroGrid metroGridListeVehicule;


    }
}
