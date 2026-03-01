namespace MyTrans.App.Controles
{
    partial class Personne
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Personne));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelBoutons = new System.Windows.Forms.Panel();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.pbxRerchercher = new System.Windows.Forms.PictureBox();
            this.textBoxRercherche = new System.Windows.Forms.TextBox();
            this.btnMessageInfo = new System.Windows.Forms.Button();
            this.btnMessageSucces = new System.Windows.Forms.Button();
            this.groupBoxInfosPilote = new System.Windows.Forms.GroupBox();
            this.checkedListBoxPermisAvion = new System.Windows.Forms.CheckedListBox();
            this.checkedListBoxPermisTrain = new System.Windows.Forms.CheckedListBox();
            this.btnImporter = new System.Windows.Forms.Button();
            this.pbxPhotoPilote = new System.Windows.Forms.PictureBox();
            this.dtpDateEmbauche = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBoxDetailsPersonne = new System.Windows.Forms.GroupBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.radioButtonPilote = new System.Windows.Forms.RadioButton();
            this.radioButtonPassager = new System.Windows.Forms.RadioButton();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtIdPersonne = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBoxListePersonne = new System.Windows.Forms.GroupBox();
            this.metroGridListePersonne = new MetroFramework.Controls.MetroGrid();
            this.bindingNavigatorPersonne = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.timerPourInformationSurPilote = new System.Windows.Forms.Timer(this.components);
            this.timerPourInfosPilote2 = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelBoutons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRerchercher)).BeginInit();
            this.groupBoxInfosPilote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxPhotoPilote)).BeginInit();
            this.groupBoxDetailsPersonne.SuspendLayout();
            this.groupBoxListePersonne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListePersonne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorPersonne)).BeginInit();
            this.bindingNavigatorPersonne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.Panel1.Controls.Add(this.panelBoutons);
            this.splitContainer1.Panel1.Controls.Add(this.pbxRerchercher);
            this.splitContainer1.Panel1.Controls.Add(this.textBoxRercherche);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageInfo);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageSucces);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxInfosPilote);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxDetailsPersonne);
            this.splitContainer1.Panel1.Controls.Add(this.btnExit);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxListePersonne);
            this.splitContainer1.Panel2.Controls.Add(this.bindingNavigatorPersonne);
            this.splitContainer1.Size = new System.Drawing.Size(1090, 660);
            this.splitContainer1.SplitterDistance = 494;
            this.splitContainer1.TabIndex = 0;
            // 
            // panelBoutons
            // 
            this.panelBoutons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelBoutons.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panelBoutons.Controls.Add(this.btnNouveau);
            this.panelBoutons.Controls.Add(this.btnSupprimer);
            this.panelBoutons.Controls.Add(this.btnAjouter);
            this.panelBoutons.Controls.Add(this.btnModifier);
            this.panelBoutons.Location = new System.Drawing.Point(26, 409);
            this.panelBoutons.Name = "panelBoutons";
            this.panelBoutons.Size = new System.Drawing.Size(493, 74);
            this.panelBoutons.TabIndex = 48;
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
            // pbxRerchercher
            // 
            this.pbxRerchercher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pbxRerchercher.Image = global::MyTrans.App.Properties.Resources.View_24px;
            this.pbxRerchercher.Location = new System.Drawing.Point(915, 435);
            this.pbxRerchercher.Name = "pbxRerchercher";
            this.pbxRerchercher.Size = new System.Drawing.Size(30, 24);
            this.pbxRerchercher.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxRerchercher.TabIndex = 47;
            this.pbxRerchercher.TabStop = false;
            // 
            // textBoxRercherche
            // 
            this.textBoxRercherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBoxRercherche.Location = new System.Drawing.Point(540, 435);
            this.textBoxRercherche.Name = "textBoxRercherche";
            this.textBoxRercherche.Size = new System.Drawing.Size(369, 24);
            this.textBoxRercherche.TabIndex = 46;
            this.textBoxRercherche.TextChanged += new System.EventHandler(this.textBoxRercherche_TextChanged);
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
            this.btnMessageInfo.Location = new System.Drawing.Point(144, 369);
            this.btnMessageInfo.Name = "btnMessageInfo";
            this.btnMessageInfo.Size = new System.Drawing.Size(250, 34);
            this.btnMessageInfo.TabIndex = 0;
            this.btnMessageInfo.Text = "Veuillez remplir les champs requis";
            this.btnMessageInfo.UseVisualStyleBackColor = true;
            this.btnMessageInfo.Visible = false;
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
            this.btnMessageSucces.Location = new System.Drawing.Point(110, 362);
            this.btnMessageSucces.Name = "btnMessageSucces";
            this.btnMessageSucces.Size = new System.Drawing.Size(250, 34);
            this.btnMessageSucces.TabIndex = 0;
            this.btnMessageSucces.Text = "Ajout effectué avec succes    ";
            this.btnMessageSucces.UseVisualStyleBackColor = true;
            this.btnMessageSucces.Visible = false;
            // 
            // groupBoxInfosPilote
            // 
            this.groupBoxInfosPilote.Controls.Add(this.checkedListBoxPermisAvion);
            this.groupBoxInfosPilote.Controls.Add(this.checkedListBoxPermisTrain);
            this.groupBoxInfosPilote.Controls.Add(this.btnImporter);
            this.groupBoxInfosPilote.Controls.Add(this.pbxPhotoPilote);
            this.groupBoxInfosPilote.Controls.Add(this.dtpDateEmbauche);
            this.groupBoxInfosPilote.Controls.Add(this.label4);
            this.groupBoxInfosPilote.Controls.Add(this.label7);
            this.groupBoxInfosPilote.Controls.Add(this.label6);
            this.groupBoxInfosPilote.Location = new System.Drawing.Point(451, 5);
            this.groupBoxInfosPilote.MaximumSize = new System.Drawing.Size(520, 219);
            this.groupBoxInfosPilote.MinimumSize = new System.Drawing.Size(0, 219);
            this.groupBoxInfosPilote.Name = "groupBoxInfosPilote";
            this.groupBoxInfosPilote.Size = new System.Drawing.Size(0, 219);
            this.groupBoxInfosPilote.TabIndex = 43;
            this.groupBoxInfosPilote.TabStop = false;
            this.groupBoxInfosPilote.Text = "Informations sur le pilote ";
            // 
            // checkedListBoxPermisAvion
            // 
            this.checkedListBoxPermisAvion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxPermisAvion.CheckOnClick = true;
            this.checkedListBoxPermisAvion.FormattingEnabled = true;
            this.checkedListBoxPermisAvion.Items.AddRange(new object[] {
            "Oui",
            "Non"});
            this.checkedListBoxPermisAvion.Location = new System.Drawing.Point(121, 97);
            this.checkedListBoxPermisAvion.Name = "checkedListBoxPermisAvion";
            this.checkedListBoxPermisAvion.Size = new System.Drawing.Size(75, 38);
            this.checkedListBoxPermisAvion.TabIndex = 51;
            this.checkedListBoxPermisAvion.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBoxPermisAvion_ItemCheck);
            // 
            // checkedListBoxPermisTrain
            // 
            this.checkedListBoxPermisTrain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxPermisTrain.CheckOnClick = true;
            this.checkedListBoxPermisTrain.FormattingEnabled = true;
            this.checkedListBoxPermisTrain.Items.AddRange(new object[] {
            "Oui",
            "Non"});
            this.checkedListBoxPermisTrain.Location = new System.Drawing.Point(121, 38);
            this.checkedListBoxPermisTrain.Name = "checkedListBoxPermisTrain";
            this.checkedListBoxPermisTrain.Size = new System.Drawing.Size(75, 38);
            this.checkedListBoxPermisTrain.TabIndex = 50;
            this.checkedListBoxPermisTrain.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListBoxPermisTrain_ItemCheck);
            // 
            // btnImporter
            // 
            this.btnImporter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImporter.Location = new System.Drawing.Point(443, 148);
            this.btnImporter.Name = "btnImporter";
            this.btnImporter.Size = new System.Drawing.Size(63, 25);
            this.btnImporter.TabIndex = 48;
            this.btnImporter.Text = "Impoter";
            this.btnImporter.UseVisualStyleBackColor = true;
            this.btnImporter.Click += new System.EventHandler(this.btnImporter_Click);
            // 
            // pbxPhotoPilote
            // 
            this.pbxPhotoPilote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxPhotoPilote.Image = global::MyTrans.App.Properties.Resources.User_96px;
            this.pbxPhotoPilote.Location = new System.Drawing.Point(334, 16);
            this.pbxPhotoPilote.Name = "pbxPhotoPilote";
            this.pbxPhotoPilote.Size = new System.Drawing.Size(172, 121);
            this.pbxPhotoPilote.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxPhotoPilote.TabIndex = 47;
            this.pbxPhotoPilote.TabStop = false;
            // 
            // dtpDateEmbauche
            // 
            this.dtpDateEmbauche.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpDateEmbauche.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtpDateEmbauche.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateEmbauche.Location = new System.Drawing.Point(135, 149);
            this.dtpDateEmbauche.Name = "dtpDateEmbauche";
            this.dtpDateEmbauche.Size = new System.Drawing.Size(166, 24);
            this.dtpDateEmbauche.TabIndex = 46;
            this.dtpDateEmbauche.Value = new System.DateTime(2020, 10, 7, 22, 48, 0, 0);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Location = new System.Drawing.Point(15, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 17);
            this.label4.TabIndex = 40;
            this.label4.Text = "Date d\'embauche";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Location = new System.Drawing.Point(39, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 17);
            this.label7.TabIndex = 40;
            this.label7.Text = "Permis avion";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Location = new System.Drawing.Point(39, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 17);
            this.label6.TabIndex = 40;
            this.label6.Text = "Permis train";
            // 
            // groupBoxDetailsPersonne
            // 
            this.groupBoxDetailsPersonne.Controls.Add(this.btnRefresh);
            this.groupBoxDetailsPersonne.Controls.Add(this.radioButtonPilote);
            this.groupBoxDetailsPersonne.Controls.Add(this.radioButtonPassager);
            this.groupBoxDetailsPersonne.Controls.Add(this.txtPrenom);
            this.groupBoxDetailsPersonne.Controls.Add(this.txtNom);
            this.groupBoxDetailsPersonne.Controls.Add(this.label3);
            this.groupBoxDetailsPersonne.Controls.Add(this.label2);
            this.groupBoxDetailsPersonne.Controls.Add(this.label1);
            this.groupBoxDetailsPersonne.Controls.Add(this.label5);
            this.groupBoxDetailsPersonne.Controls.Add(this.txtIdPersonne);
            this.groupBoxDetailsPersonne.Location = new System.Drawing.Point(41, 5);
            this.groupBoxDetailsPersonne.Name = "groupBoxDetailsPersonne";
            this.groupBoxDetailsPersonne.Size = new System.Drawing.Size(404, 219);
            this.groupBoxDetailsPersonne.TabIndex = 42;
            this.groupBoxDetailsPersonne.TabStop = false;
            this.groupBoxDetailsPersonne.Text = "Details de la personne";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Image = global::MyTrans.App.Properties.Resources.Reset_18px;
            this.btnRefresh.Location = new System.Drawing.Point(382, 16);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(16, 23);
            this.btnRefresh.TabIndex = 49;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // radioButtonPilote
            // 
            this.radioButtonPilote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.radioButtonPilote.AutoSize = true;
            this.radioButtonPilote.FlatAppearance.BorderSize = 0;
            this.radioButtonPilote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButtonPilote.Location = new System.Drawing.Point(219, 180);
            this.radioButtonPilote.Name = "radioButtonPilote";
            this.radioButtonPilote.Size = new System.Drawing.Size(57, 21);
            this.radioButtonPilote.TabIndex = 43;
            this.radioButtonPilote.TabStop = true;
            this.radioButtonPilote.Text = "Pilote";
            this.radioButtonPilote.UseVisualStyleBackColor = true;
            this.radioButtonPilote.CheckedChanged += new System.EventHandler(this.radioButtonPilote_CheckedChanged);
            // 
            // radioButtonPassager
            // 
            this.radioButtonPassager.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.radioButtonPassager.AutoSize = true;
            this.radioButtonPassager.FlatAppearance.BorderSize = 0;
            this.radioButtonPassager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButtonPassager.Location = new System.Drawing.Point(140, 180);
            this.radioButtonPassager.Name = "radioButtonPassager";
            this.radioButtonPassager.Size = new System.Drawing.Size(73, 21);
            this.radioButtonPassager.TabIndex = 44;
            this.radioButtonPassager.TabStop = true;
            this.radioButtonPassager.Text = "Passager";
            this.radioButtonPassager.UseVisualStyleBackColor = true;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPrenom.Location = new System.Drawing.Point(140, 133);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(164, 24);
            this.txtPrenom.TabIndex = 42;
            // 
            // txtNom
            // 
            this.txtNom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNom.Location = new System.Drawing.Point(140, 82);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(164, 24);
            this.txtNom.TabIndex = 42;
            this.txtNom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNom_KeyPress);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Location = new System.Drawing.Point(48, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 17);
            this.label3.TabIndex = 40;
            this.label3.Text = "Catégorie";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Location = new System.Drawing.Point(63, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 17);
            this.label2.TabIndex = 40;
            this.label2.Text = "Prénom";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Location = new System.Drawing.Point(77, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 17);
            this.label1.TabIndex = 40;
            this.label1.Text = "Nom";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Location = new System.Drawing.Point(36, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 17);
            this.label5.TabIndex = 40;
            this.label5.Text = "Id personne";
            // 
            // txtIdPersonne
            // 
            this.txtIdPersonne.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdPersonne.Location = new System.Drawing.Point(140, 35);
            this.txtIdPersonne.Name = "txtIdPersonne";
            this.txtIdPersonne.ReadOnly = true;
            this.txtIdPersonne.Size = new System.Drawing.Size(164, 24);
            this.txtIdPersonne.TabIndex = 41;
            this.txtIdPersonne.MouseEnter += new System.EventHandler(this.txtIdPersonne_MouseEnter);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1061, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(17, 23);
            this.btnExit.TabIndex = 39;
            this.btnExit.Text = "x";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // groupBoxListePersonne
            // 
            this.groupBoxListePersonne.Controls.Add(this.metroGridListePersonne);
            this.groupBoxListePersonne.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxListePersonne.Location = new System.Drawing.Point(0, 25);
            this.groupBoxListePersonne.Name = "groupBoxListePersonne";
            this.groupBoxListePersonne.Size = new System.Drawing.Size(1086, 133);
            this.groupBoxListePersonne.TabIndex = 1;
            this.groupBoxListePersonne.TabStop = false;
            this.groupBoxListePersonne.Text = "Liste des personnes";
            // 
            // metroGridListePersonne
            // 
            this.metroGridListePersonne.AllowUserToAddRows = false;
            this.metroGridListePersonne.AllowUserToDeleteRows = false;
            this.metroGridListePersonne.AllowUserToResizeRows = false;
            this.metroGridListePersonne.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListePersonne.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.metroGridListePersonne.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.metroGridListePersonne.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListePersonne.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.metroGridListePersonne.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.metroGridListePersonne.DefaultCellStyle = dataGridViewCellStyle2;
            this.metroGridListePersonne.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroGridListePersonne.EnableHeadersVisualStyles = false;
            this.metroGridListePersonne.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.metroGridListePersonne.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListePersonne.Location = new System.Drawing.Point(3, 20);
            this.metroGridListePersonne.Name = "metroGridListePersonne";
            this.metroGridListePersonne.ReadOnly = true;
            this.metroGridListePersonne.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(173)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(206)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListePersonne.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.metroGridListePersonne.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.metroGridListePersonne.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.metroGridListePersonne.Size = new System.Drawing.Size(1080, 110);
            this.metroGridListePersonne.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroGridListePersonne.TabIndex = 0;
            this.metroGridListePersonne.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.metroGridListePersonne_CellClick);
            // 
            // bindingNavigatorPersonne
            // 
            this.bindingNavigatorPersonne.AddNewItem = null;
            this.bindingNavigatorPersonne.CountItem = this.bindingNavigatorCountItem;
            this.bindingNavigatorPersonne.DeleteItem = null;
            this.bindingNavigatorPersonne.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2});
            this.bindingNavigatorPersonne.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigatorPersonne.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.bindingNavigatorPersonne.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.bindingNavigatorPersonne.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.bindingNavigatorPersonne.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.bindingNavigatorPersonne.Name = "bindingNavigatorPersonne";
            this.bindingNavigatorPersonne.PositionItem = this.bindingNavigatorPositionItem;
            this.bindingNavigatorPersonne.Size = new System.Drawing.Size(1086, 25);
            this.bindingNavigatorPersonne.TabIndex = 0;
            this.bindingNavigatorPersonne.Text = "bindingNavigator1";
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
            // timerPourInformationSurPilote
            // 
            this.timerPourInformationSurPilote.Interval = 15;
            this.timerPourInformationSurPilote.Tick += new System.EventHandler(this.timerPourInformationSurPilote_Tick);
            // 
            // timerPourInfosPilote2
            // 
            this.timerPourInfosPilote2.Interval = 15;
            this.timerPourInfosPilote2.Tick += new System.EventHandler(this.timerPourInfosPilote2_Tick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Personne
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Personne";
            this.Size = new System.Drawing.Size(1090, 660);
            this.Load += new System.EventHandler(this.Personne_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelBoutons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbxRerchercher)).EndInit();
            this.groupBoxInfosPilote.ResumeLayout(false);
            this.groupBoxInfosPilote.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxPhotoPilote)).EndInit();
            this.groupBoxDetailsPersonne.ResumeLayout(false);
            this.groupBoxDetailsPersonne.PerformLayout();
            this.groupBoxListePersonne.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListePersonne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigatorPersonne)).EndInit();
            this.bindingNavigatorPersonne.ResumeLayout(false);
            this.bindingNavigatorPersonne.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtIdPersonne;
        private System.Windows.Forms.GroupBox groupBoxDetailsPersonne;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton radioButtonPilote;
        private System.Windows.Forms.RadioButton radioButtonPassager;
        private System.Windows.Forms.GroupBox groupBoxInfosPilote;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnImporter;
        private System.Windows.Forms.PictureBox pbxPhotoPilote;
        private System.Windows.Forms.DateTimePicker dtpDateEmbauche;
        private System.Windows.Forms.Button btnMessageInfo;
        private System.Windows.Forms.Button btnMessageSucces;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.PictureBox pbxRerchercher;
        private System.Windows.Forms.TextBox textBoxRercherche;
        private System.Windows.Forms.Panel panelBoutons;
        private System.Windows.Forms.Timer timerPourInformationSurPilote;
        private System.Windows.Forms.Timer timerPourInfosPilote2;
        private System.Windows.Forms.GroupBox groupBoxListePersonne;
        private System.Windows.Forms.BindingNavigator bindingNavigatorPersonne;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private MetroFramework.Controls.MetroGrid metroGridListePersonne;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.CheckedListBox checkedListBoxPermisAvion;
        private System.Windows.Forms.CheckedListBox checkedListBoxPermisTrain;
    }
}
