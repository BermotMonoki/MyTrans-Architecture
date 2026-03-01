namespace MyTrans.App.Controles
{
    partial class Voyage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Voyage));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxListePilote = new System.Windows.Forms.GroupBox();
            this.checkedListBoxListePilote = new System.Windows.Forms.CheckedListBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBoxListePassager = new System.Windows.Forms.GroupBox();
            this.checkedListBoxListePassager = new System.Windows.Forms.CheckedListBox();
            this.panelBoutons = new System.Windows.Forms.Panel();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnMessageSucces = new System.Windows.Forms.Button();
            this.btnMessageInfo = new System.Windows.Forms.Button();
            this.groupBoxDetailsVoyage = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.maskedTextBoxHeureDepart = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownDuree = new System.Windows.Forms.NumericUpDown();
            this.cbxDestinationArrivee = new System.Windows.Forms.ComboBox();
            this.cbxDestinationDepart = new System.Windows.Forms.ComboBox();
            this.cbxVehicule = new System.Windows.Forms.ComboBox();
            this.txtIdVoyage = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxListeVoyage = new System.Windows.Forms.GroupBox();
            this.metroGridListeVoyage = new MetroFramework.Controls.MetroGrid();
            this.bindingNavigatorVoyage = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxListePilote.SuspendLayout();
            this.groupBoxListePassager.SuspendLayout();
            this.panelBoutons.SuspendLayout();
            this.groupBoxDetailsVoyage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuree)).BeginInit();
            this.groupBoxListeVoyage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListeVoyage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorVoyage)).BeginInit();
            this.bindingNavigatorVoyage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxListePilote);
            this.splitContainer1.Panel1.Controls.Add(this.btnExit);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxListePassager);
            this.splitContainer1.Panel1.Controls.Add(this.panelBoutons);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageSucces);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageInfo);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxDetailsVoyage);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxListeVoyage);
            this.splitContainer1.Size = new System.Drawing.Size(1090, 660);
            this.splitContainer1.SplitterDistance = 363;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBoxListePilote
            // 
            this.groupBoxListePilote.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxListePilote.Controls.Add(this.checkedListBoxListePilote);
            this.groupBoxListePilote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxListePilote.Location = new System.Drawing.Point(799, 25);
            this.groupBoxListePilote.Name = "groupBoxListePilote";
            this.groupBoxListePilote.Size = new System.Drawing.Size(274, 248);
            this.groupBoxListePilote.TabIndex = 52;
            this.groupBoxListePilote.TabStop = false;
            this.groupBoxListePilote.Text = "Liste des pilotes";
            // 
            // checkedListBoxListePilote
            // 
            this.checkedListBoxListePilote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxListePilote.CheckOnClick = true;
            this.checkedListBoxListePilote.Dock = System.Windows.Forms.DockStyle.Left;
            this.checkedListBoxListePilote.FormattingEnabled = true;
            this.checkedListBoxListePilote.Location = new System.Drawing.Point(3, 20);
            this.checkedListBoxListePilote.Name = "checkedListBoxListePilote";
            this.checkedListBoxListePilote.Size = new System.Drawing.Size(199, 225);
            this.checkedListBoxListePilote.TabIndex = 0;
            this.checkedListBoxListePilote.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBoxListePilote_ItemCheck);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1065, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(17, 23);
            this.btnExit.TabIndex = 51;
            this.btnExit.Text = "x";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click_1);
            // 
            // groupBoxListePassager
            // 
            this.groupBoxListePassager.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxListePassager.Controls.Add(this.checkedListBoxListePassager);
            this.groupBoxListePassager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBoxListePassager.Location = new System.Drawing.Point(503, 25);
            this.groupBoxListePassager.Name = "groupBoxListePassager";
            this.groupBoxListePassager.Size = new System.Drawing.Size(290, 248);
            this.groupBoxListePassager.TabIndex = 50;
            this.groupBoxListePassager.TabStop = false;
            this.groupBoxListePassager.Text = "Liste des passagers";
            // 
            // checkedListBoxListePassager
            // 
            this.checkedListBoxListePassager.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxListePassager.CheckOnClick = true;
            this.checkedListBoxListePassager.Dock = System.Windows.Forms.DockStyle.Left;
            this.checkedListBoxListePassager.FormattingEnabled = true;
            this.checkedListBoxListePassager.Location = new System.Drawing.Point(3, 20);
            this.checkedListBoxListePassager.Name = "checkedListBoxListePassager";
            this.checkedListBoxListePassager.Size = new System.Drawing.Size(207, 225);
            this.checkedListBoxListePassager.TabIndex = 0;
            this.checkedListBoxListePassager.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBoxListePassager_ItemCheck);
            // 
            // panelBoutons
            // 
            this.panelBoutons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelBoutons.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panelBoutons.Controls.Add(this.btnNouveau);
            this.panelBoutons.Controls.Add(this.btnSupprimer);
            this.panelBoutons.Controls.Add(this.btnAjouter);
            this.panelBoutons.Controls.Add(this.btnModifier);
            this.panelBoutons.Location = new System.Drawing.Point(22, 281);
            this.panelBoutons.Name = "panelBoutons";
            this.panelBoutons.Size = new System.Drawing.Size(493, 74);
            this.panelBoutons.TabIndex = 49;
            // 
            // btnNouveau
            // 
            this.btnNouveau.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnNouveau.FlatAppearance.BorderSize = 0;
            this.btnNouveau.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnNouveau.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNouveau.Image = global::MyTrans.App.Properties.Resources.Add_New_24px;
            this.btnNouveau.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNouveau.Location = new System.Drawing.Point(17, 15);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(84, 45);
            this.btnNouveau.TabIndex = 40;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnNouveau.UseVisualStyleBackColor = true;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnSupprimer.FlatAppearance.BorderSize = 0;
            this.btnSupprimer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnSupprimer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimer.Image = global::MyTrans.App.Properties.Resources.Delete_File_24px;
            this.btnSupprimer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSupprimer.Location = new System.Drawing.Point(367, 15);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(105, 45);
            this.btnSupprimer.TabIndex = 41;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnAjouter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.Image = global::MyTrans.App.Properties.Resources.Add_File_24px;
            this.btnAjouter.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAjouter.Location = new System.Drawing.Point(132, 15);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(83, 45);
            this.btnAjouter.TabIndex = 43;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnModifier.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.Image = global::MyTrans.App.Properties.Resources.Edit_File_24px;
            this.btnModifier.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnModifier.Location = new System.Drawing.Point(247, 15);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(87, 45);
            this.btnModifier.TabIndex = 42;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnMessageSucces
            // 
            this.btnMessageSucces.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMessageSucces.Cursor = System.Windows.Forms.Cursors.Cross;
            this.btnMessageSucces.FlatAppearance.BorderSize = 0;
            this.btnMessageSucces.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMessageSucces.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMessageSucces.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnMessageSucces.Image = global::MyTrans.App.Properties.Resources.Ok_18px;
            this.btnMessageSucces.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMessageSucces.Location = new System.Drawing.Point(521, 301);
            this.btnMessageSucces.Name = "btnMessageSucces";
            this.btnMessageSucces.Size = new System.Drawing.Size(250, 34);
            this.btnMessageSucces.TabIndex = 3;
            this.btnMessageSucces.Text = "Ajout effectué avec succes";
            this.btnMessageSucces.UseVisualStyleBackColor = true;
            this.btnMessageSucces.Visible = false;
            // 
            // btnMessageInfo
            // 
            this.btnMessageInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMessageInfo.Cursor = System.Windows.Forms.Cursors.Cross;
            this.btnMessageInfo.FlatAppearance.BorderSize = 0;
            this.btnMessageInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMessageInfo.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMessageInfo.ForeColor = System.Drawing.Color.Blue;
            this.btnMessageInfo.Image = global::MyTrans.App.Properties.Resources.Info_18px;
            this.btnMessageInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMessageInfo.Location = new System.Drawing.Point(521, 299);
            this.btnMessageInfo.Name = "btnMessageInfo";
            this.btnMessageInfo.Size = new System.Drawing.Size(250, 34);
            this.btnMessageInfo.TabIndex = 2;
            this.btnMessageInfo.Text = "Veuillez remplir les champs requis";
            this.btnMessageInfo.UseVisualStyleBackColor = true;
            this.btnMessageInfo.Visible = false;
            // 
            // groupBoxDetailsVoyage
            // 
            this.groupBoxDetailsVoyage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxDetailsVoyage.Controls.Add(this.btnRefresh);
            this.groupBoxDetailsVoyage.Controls.Add(this.maskedTextBoxHeureDepart);
            this.groupBoxDetailsVoyage.Controls.Add(this.label7);
            this.groupBoxDetailsVoyage.Controls.Add(this.numericUpDownDuree);
            this.groupBoxDetailsVoyage.Controls.Add(this.cbxDestinationArrivee);
            this.groupBoxDetailsVoyage.Controls.Add(this.cbxDestinationDepart);
            this.groupBoxDetailsVoyage.Controls.Add(this.cbxVehicule);
            this.groupBoxDetailsVoyage.Controls.Add(this.txtIdVoyage);
            this.groupBoxDetailsVoyage.Controls.Add(this.label6);
            this.groupBoxDetailsVoyage.Controls.Add(this.label5);
            this.groupBoxDetailsVoyage.Controls.Add(this.label4);
            this.groupBoxDetailsVoyage.Controls.Add(this.label3);
            this.groupBoxDetailsVoyage.Controls.Add(this.label2);
            this.groupBoxDetailsVoyage.Controls.Add(this.label1);
            this.groupBoxDetailsVoyage.Location = new System.Drawing.Point(22, 25);
            this.groupBoxDetailsVoyage.Name = "groupBoxDetailsVoyage";
            this.groupBoxDetailsVoyage.Size = new System.Drawing.Size(472, 248);
            this.groupBoxDetailsVoyage.TabIndex = 1;
            this.groupBoxDetailsVoyage.TabStop = false;
            this.groupBoxDetailsVoyage.Text = "Détails du voyage";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Image = global::MyTrans.App.Properties.Resources.Reset_18px;
            this.btnRefresh.Location = new System.Drawing.Point(450, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(16, 23);
            this.btnRefresh.TabIndex = 50;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // maskedTextBoxHeureDepart
            // 
            this.maskedTextBoxHeureDepart.Location = new System.Drawing.Point(194, 176);
            this.maskedTextBoxHeureDepart.Mask = "00:00";
            this.maskedTextBoxHeureDepart.Name = "maskedTextBoxHeureDepart";
            this.maskedTextBoxHeureDepart.Size = new System.Drawing.Size(93, 24);
            this.maskedTextBoxHeureDepart.TabIndex = 7;
            this.maskedTextBoxHeureDepart.ValidatingType = typeof(System.DateTime);
            this.maskedTextBoxHeureDepart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.maskedTextBoxHeureDepart_KeyPress);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(297, 208);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "heure(s)";
            // 
            // numericUpDownDuree
            // 
            this.numericUpDownDuree.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownDuree.Location = new System.Drawing.Point(194, 206);
            this.numericUpDownDuree.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numericUpDownDuree.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownDuree.Name = "numericUpDownDuree";
            this.numericUpDownDuree.Size = new System.Drawing.Size(81, 24);
            this.numericUpDownDuree.TabIndex = 5;
            this.numericUpDownDuree.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownDuree.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cbxDestinationArrivee
            // 
            this.cbxDestinationArrivee.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxDestinationArrivee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbxDestinationArrivee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbxDestinationArrivee.FormattingEnabled = true;
            this.cbxDestinationArrivee.Location = new System.Drawing.Point(195, 140);
            this.cbxDestinationArrivee.Name = "cbxDestinationArrivee";
            this.cbxDestinationArrivee.Size = new System.Drawing.Size(204, 25);
            this.cbxDestinationArrivee.TabIndex = 3;
            this.cbxDestinationArrivee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBoxDestinationArrivee_KeyPress);
            // 
            // cbxDestinationDepart
            // 
            this.cbxDestinationDepart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxDestinationDepart.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbxDestinationDepart.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbxDestinationDepart.FormattingEnabled = true;
            this.cbxDestinationDepart.Location = new System.Drawing.Point(195, 106);
            this.cbxDestinationDepart.Name = "cbxDestinationDepart";
            this.cbxDestinationDepart.Size = new System.Drawing.Size(204, 25);
            this.cbxDestinationDepart.TabIndex = 3;
            this.cbxDestinationDepart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBoxDestinationDepart_KeyPress);
            // 
            // cbxVehicule
            // 
            this.cbxVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbxVehicule.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbxVehicule.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbxVehicule.FormattingEnabled = true;
            this.cbxVehicule.Location = new System.Drawing.Point(195, 73);
            this.cbxVehicule.Name = "cbxVehicule";
            this.cbxVehicule.Size = new System.Drawing.Size(204, 25);
            this.cbxVehicule.TabIndex = 3;
            this.cbxVehicule.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBoxVehicule_KeyPress);
            // 
            // txtIdVoyage
            // 
            this.txtIdVoyage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdVoyage.Location = new System.Drawing.Point(195, 39);
            this.txtIdVoyage.Name = "txtIdVoyage";
            this.txtIdVoyage.ReadOnly = true;
            this.txtIdVoyage.Size = new System.Drawing.Size(204, 24);
            this.txtIdVoyage.TabIndex = 2;
            this.txtIdVoyage.MouseEnter += new System.EventHandler(this.txtIdVoyage_MouseEnter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(121, 208);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "Durée";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Heure de  départ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "Destination d\'arrivée";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Destination de départ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(108, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "Véhicule";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(102, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id voyage";
            // 
            // groupBoxListeVoyage
            // 
            this.groupBoxListeVoyage.Controls.Add(this.metroGridListeVoyage);
            this.groupBoxListeVoyage.Controls.Add(this.bindingNavigatorVoyage);
            this.groupBoxListeVoyage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxListeVoyage.Location = new System.Drawing.Point(0, 0);
            this.groupBoxListeVoyage.Name = "groupBoxListeVoyage";
            this.groupBoxListeVoyage.Size = new System.Drawing.Size(1088, 291);
            this.groupBoxListeVoyage.TabIndex = 2;
            this.groupBoxListeVoyage.TabStop = false;
            this.groupBoxListeVoyage.Text = "Liste des voyages";
            // 
            // metroGridListeVoyage
            // 
            this.metroGridListeVoyage.AllowUserToAddRows = false;
            this.metroGridListeVoyage.AllowUserToDeleteRows = false;
            this.metroGridListeVoyage.AllowUserToOrderColumns = true;
            this.metroGridListeVoyage.AllowUserToResizeRows = false;
            this.metroGridListeVoyage.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListeVoyage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.metroGridListeVoyage.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.metroGridListeVoyage.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListeVoyage.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.metroGridListeVoyage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.metroGridListeVoyage.DefaultCellStyle = dataGridViewCellStyle5;
            this.metroGridListeVoyage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroGridListeVoyage.EnableHeadersVisualStyles = false;
            this.metroGridListeVoyage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.metroGridListeVoyage.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListeVoyage.Location = new System.Drawing.Point(3, 45);
            this.metroGridListeVoyage.Name = "metroGridListeVoyage";
            this.metroGridListeVoyage.ReadOnly = true;
            this.metroGridListeVoyage.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListeVoyage.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.metroGridListeVoyage.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.metroGridListeVoyage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.metroGridListeVoyage.Size = new System.Drawing.Size(1082, 243);
            this.metroGridListeVoyage.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroGridListeVoyage.TabIndex = 1;
            this.metroGridListeVoyage.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.metroGridListeVoyage_CellClick);
            // 
            // bindingNavigatorVoyage
            // 
            this.bindingNavigatorVoyage.AddNewItem = this.bindingNavigatorAddNewItem;
            this.bindingNavigatorVoyage.CountItem = this.bindingNavigatorCountItem;
            this.bindingNavigatorVoyage.DeleteItem = this.bindingNavigatorDeleteItem;
            this.bindingNavigatorVoyage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem});
            this.bindingNavigatorVoyage.Location = new System.Drawing.Point(3, 20);
            this.bindingNavigatorVoyage.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.bindingNavigatorVoyage.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.bindingNavigatorVoyage.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.bindingNavigatorVoyage.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.bindingNavigatorVoyage.Name = "bindingNavigatorVoyage";
            this.bindingNavigatorVoyage.PositionItem = this.bindingNavigatorPositionItem;
            this.bindingNavigatorVoyage.Size = new System.Drawing.Size(1082, 25);
            this.bindingNavigatorVoyage.TabIndex = 0;
            this.bindingNavigatorVoyage.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Ajouter nouveau";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 22);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Nombre total d\'éléments";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Supprimer";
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Voyage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Voyage";
            this.Size = new System.Drawing.Size(1090, 660);
            this.Load += new System.EventHandler(this.Voyage_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxListePilote.ResumeLayout(false);
            this.groupBoxListePassager.ResumeLayout(false);
            this.panelBoutons.ResumeLayout(false);
            this.groupBoxDetailsVoyage.ResumeLayout(false);
            this.groupBoxDetailsVoyage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuree)).EndInit();
            this.groupBoxListeVoyage.ResumeLayout(false);
            this.groupBoxListeVoyage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListeVoyage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorVoyage)).EndInit();
            this.bindingNavigatorVoyage.ResumeLayout(false);
            this.bindingNavigatorVoyage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxListeVoyage;
        private System.Windows.Forms.GroupBox groupBoxDetailsVoyage;
        private System.Windows.Forms.Button btnMessageInfo;
        private System.Windows.Forms.Button btnMessageSucces;
        private System.Windows.Forms.Panel panelBoutons;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.GroupBox groupBoxListePassager;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtIdVoyage;
        private System.Windows.Forms.ComboBox cbxVehicule;
        private System.Windows.Forms.ComboBox cbxDestinationDepart;
        private System.Windows.Forms.ComboBox cbxDestinationArrivee;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownDuree;
        private System.Windows.Forms.CheckedListBox checkedListBoxListePassager;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxHeureDepart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.GroupBox groupBoxListePilote;
        private System.Windows.Forms.CheckedListBox checkedListBoxListePilote;
        private System.Windows.Forms.BindingNavigator bindingNavigatorVoyage;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private MetroFramework.Controls.MetroGrid metroGridListeVoyage;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnRefresh;
    }
}
