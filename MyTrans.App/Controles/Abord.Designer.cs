namespace MyTrans.App.Controles
{
    partial class Abord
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBoxListePersonneAbord = new System.Windows.Forms.GroupBox();
            this.metroGridListePersonneAbord = new MetroFramework.Controls.MetroGrid();
            this.btnMessageSucces = new System.Windows.Forms.Button();
            this.btnMessageInfo = new System.Windows.Forms.Button();
            this.groupBoxCheckIn = new System.Windows.Forms.GroupBox();
            this.comboBoxVehicule = new System.Windows.Forms.ComboBox();
            this.txtIdVoyage = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxListePersonnesAbord = new System.Windows.Forms.GroupBox();
            this.checkedListBoxListePassagers = new System.Windows.Forms.CheckedListBox();
            this.panelBoutons = new System.Windows.Forms.Panel();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.groupBoxListePersonneAbord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListePersonneAbord)).BeginInit();
            this.groupBoxCheckIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxListePersonnesAbord.SuspendLayout();
            this.panelBoutons.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1065, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(17, 23);
            this.btnExit.TabIndex = 51;
            this.btnExit.Text = "x";
            this.btnExit.UseVisualStyleBackColor = false;
            // 
            // groupBoxListePersonneAbord
            // 
            this.groupBoxListePersonneAbord.Controls.Add(this.metroGridListePersonneAbord);
            this.groupBoxListePersonneAbord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxListePersonneAbord.Location = new System.Drawing.Point(0, 0);
            this.groupBoxListePersonneAbord.Name = "groupBoxListePersonneAbord";
            this.groupBoxListePersonneAbord.Size = new System.Drawing.Size(1088, 291);
            this.groupBoxListePersonneAbord.TabIndex = 2;
            this.groupBoxListePersonneAbord.TabStop = false;
            this.groupBoxListePersonneAbord.Text = "Liste des personnes à bord";
            // 
            // metroGridListePersonneAbord
            // 
            this.metroGridListePersonneAbord.AllowUserToAddRows = false;
            this.metroGridListePersonneAbord.AllowUserToDeleteRows = false;
            this.metroGridListePersonneAbord.AllowUserToOrderColumns = true;
            this.metroGridListePersonneAbord.AllowUserToResizeRows = false;
            this.metroGridListePersonneAbord.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListePersonneAbord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.metroGridListePersonneAbord.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.metroGridListePersonneAbord.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListePersonneAbord.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.metroGridListePersonneAbord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.metroGridListePersonneAbord.DefaultCellStyle = dataGridViewCellStyle5;
            this.metroGridListePersonneAbord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroGridListePersonneAbord.EnableHeadersVisualStyles = false;
            this.metroGridListePersonneAbord.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.metroGridListePersonneAbord.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.metroGridListePersonneAbord.Location = new System.Drawing.Point(3, 20);
            this.metroGridListePersonneAbord.Name = "metroGridListePersonneAbord";
            this.metroGridListePersonneAbord.ReadOnly = true;
            this.metroGridListePersonneAbord.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.metroGridListePersonneAbord.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.metroGridListePersonneAbord.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.metroGridListePersonneAbord.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.metroGridListePersonneAbord.Size = new System.Drawing.Size(1082, 268);
            this.metroGridListePersonneAbord.TabIndex = 0;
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
            this.btnMessageSucces.Location = new System.Drawing.Point(521, 299);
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
            this.btnMessageInfo.Location = new System.Drawing.Point(521, 294);
            this.btnMessageInfo.Name = "btnMessageInfo";
            this.btnMessageInfo.Size = new System.Drawing.Size(250, 34);
            this.btnMessageInfo.TabIndex = 2;
            this.btnMessageInfo.Text = "Veuillez remplir les champs requis";
            this.btnMessageInfo.UseVisualStyleBackColor = true;
            this.btnMessageInfo.Visible = false;
            // 
            // groupBoxCheckIn
            // 
            this.groupBoxCheckIn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCheckIn.Controls.Add(this.comboBoxVehicule);
            this.groupBoxCheckIn.Controls.Add(this.txtIdVoyage);
            this.groupBoxCheckIn.Controls.Add(this.label2);
            this.groupBoxCheckIn.Controls.Add(this.label1);
            this.groupBoxCheckIn.Location = new System.Drawing.Point(22, 21);
            this.groupBoxCheckIn.Name = "groupBoxCheckIn";
            this.groupBoxCheckIn.Size = new System.Drawing.Size(493, 248);
            this.groupBoxCheckIn.TabIndex = 1;
            this.groupBoxCheckIn.TabStop = false;
            this.groupBoxCheckIn.Text = "Check-In";
            // 
            // comboBoxVehicule
            // 
            this.comboBoxVehicule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxVehicule.FormattingEnabled = true;
            this.comboBoxVehicule.Location = new System.Drawing.Point(195, 103);
            this.comboBoxVehicule.Name = "comboBoxVehicule";
            this.comboBoxVehicule.Size = new System.Drawing.Size(199, 25);
            this.comboBoxVehicule.TabIndex = 3;
            // 
            // txtIdVoyage
            // 
            this.txtIdVoyage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIdVoyage.Location = new System.Drawing.Point(195, 48);
            this.txtIdVoyage.Name = "txtIdVoyage";
            this.txtIdVoyage.ReadOnly = true;
            this.txtIdVoyage.Size = new System.Drawing.Size(199, 24);
            this.txtIdVoyage.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(109, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "Voyage";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id personne à bord";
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
            this.splitContainer1.Panel1.Controls.Add(this.btnExit);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxListePersonnesAbord);
            this.splitContainer1.Panel1.Controls.Add(this.panelBoutons);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageSucces);
            this.splitContainer1.Panel1.Controls.Add(this.btnMessageInfo);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxCheckIn);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxListePersonneAbord);
            this.splitContainer1.Size = new System.Drawing.Size(1090, 660);
            this.splitContainer1.SplitterDistance = 363;
            this.splitContainer1.TabIndex = 1;
            // 
            // groupBoxListePersonnesAbord
            // 
            this.groupBoxListePersonnesAbord.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxListePersonnesAbord.Controls.Add(this.checkedListBoxListePassagers);
            this.groupBoxListePersonnesAbord.Location = new System.Drawing.Point(537, 21);
            this.groupBoxListePersonnesAbord.Name = "groupBoxListePersonnesAbord";
            this.groupBoxListePersonnesAbord.Size = new System.Drawing.Size(512, 248);
            this.groupBoxListePersonnesAbord.TabIndex = 50;
            this.groupBoxListePersonnesAbord.TabStop = false;
            this.groupBoxListePersonnesAbord.Text = "Liste des passagers";
            // 
            // checkedListBoxListePassagers
            // 
            this.checkedListBoxListePassagers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBoxListePassagers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkedListBoxListePassagers.FormattingEnabled = true;
            this.checkedListBoxListePassagers.Location = new System.Drawing.Point(3, 20);
            this.checkedListBoxListePassagers.Name = "checkedListBoxListePassagers";
            this.checkedListBoxListePassagers.Size = new System.Drawing.Size(506, 225);
            this.checkedListBoxListePassagers.TabIndex = 0;
            // 
            // panelBoutons
            // 
            this.panelBoutons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelBoutons.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panelBoutons.Controls.Add(this.btnNouveau);
            this.panelBoutons.Controls.Add(this.btnSupprimer);
            this.panelBoutons.Controls.Add(this.btnAjouter);
            this.panelBoutons.Controls.Add(this.btnModifier);
            this.panelBoutons.Location = new System.Drawing.Point(22, 279);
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
            // 
            // Abord
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Abord";
            this.Size = new System.Drawing.Size(1090, 660);
            this.Load += new System.EventHandler(this.Abord_Load);
            this.groupBoxListePersonneAbord.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroGridListePersonneAbord)).EndInit();
            this.groupBoxCheckIn.ResumeLayout(false);
            this.groupBoxCheckIn.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxListePersonnesAbord.ResumeLayout(false);
            this.panelBoutons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.GroupBox groupBoxListePersonneAbord;
        private MetroFramework.Controls.MetroGrid metroGridListePersonneAbord;
        private System.Windows.Forms.Button btnMessageSucces;
        private System.Windows.Forms.Button btnMessageInfo;
        private System.Windows.Forms.GroupBox groupBoxCheckIn;
        private System.Windows.Forms.ComboBox comboBoxVehicule;
        private System.Windows.Forms.TextBox txtIdVoyage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxListePersonnesAbord;
        private System.Windows.Forms.CheckedListBox checkedListBoxListePassagers;
        private System.Windows.Forms.Panel panelBoutons;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
    }
}
