namespace MyTrans.App.Fomulaires
{
    partial class FormulaireDeBase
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormulaireDeBase));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelContenuMenu = new System.Windows.Forms.Panel();
            this.panelReporting = new System.Windows.Forms.Panel();
            this.btnListeDeVoyage = new System.Windows.Forms.Button();
            this.btnListePassager = new System.Windows.Forms.Button();
            this.btnListeDestination = new System.Windows.Forms.Button();
            this.btnListeDeVehicule = new System.Windows.Forms.Button();
            this.btnReporting = new System.Windows.Forms.Button();
            this.panelCheckIn = new System.Windows.Forms.Panel();
            this.btnPersonneABord = new System.Windows.Forms.Button();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.panelProgrammation = new System.Windows.Forms.Panel();
            this.btnTarification = new System.Windows.Forms.Button();
            this.btnVoyage = new System.Windows.Forms.Button();
            this.btnProgrammation = new System.Windows.Forms.Button();
            this.panelFichierDeBase = new System.Windows.Forms.Panel();
            this.btnDestination = new System.Windows.Forms.Button();
            this.btnPersonne = new System.Windows.Forms.Button();
            this.btnVehicule = new System.Windows.Forms.Button();
            this.btnFichier = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.metroPanelOption = new MetroFramework.Controls.MetroPanel();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBoxApparence = new System.Windows.Forms.GroupBox();
            this.comboBoxTheme = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.pageDacceuilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.timerPourFichier = new System.Windows.Forms.Timer(this.components);
            this.timerPourProgrammer = new System.Windows.Forms.Timer(this.components);
            this.timerPourCheckIn = new System.Windows.Forms.Timer(this.components);
            this.timerPourSplitContainer = new System.Windows.Forms.Timer(this.components);
            this.timerPourReporting = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelContenuMenu.SuspendLayout();
            this.panelReporting.SuspendLayout();
            this.panelCheckIn.SuspendLayout();
            this.panelProgrammation.SuspendLayout();
            this.panelFichierDeBase.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.metroPanelOption.SuspendLayout();
            this.groupBoxApparence.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Panel1.Controls.Add(this.panelContenuMenu);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
            this.splitContainer1.Panel2.Controls.Add(this.metroPanelOption);
            // 
            // panelContenuMenu
            // 
            this.panelContenuMenu.BackColor = System.Drawing.Color.DarkGray;
            this.panelContenuMenu.Controls.Add(this.panelReporting);
            this.panelContenuMenu.Controls.Add(this.panelCheckIn);
            this.panelContenuMenu.Controls.Add(this.panelProgrammation);
            this.panelContenuMenu.Controls.Add(this.panelFichierDeBase);
            this.panelContenuMenu.Controls.Add(this.button3);
            this.panelContenuMenu.Controls.Add(this.panelMenu);
            resources.ApplyResources(this.panelContenuMenu, "panelContenuMenu");
            this.panelContenuMenu.Name = "panelContenuMenu";
            // 
            // panelReporting
            // 
            this.panelReporting.Controls.Add(this.btnListeDeVoyage);
            this.panelReporting.Controls.Add(this.btnListePassager);
            this.panelReporting.Controls.Add(this.btnListeDestination);
            this.panelReporting.Controls.Add(this.btnListeDeVehicule);
            this.panelReporting.Controls.Add(this.btnReporting);
            resources.ApplyResources(this.panelReporting, "panelReporting");
            this.panelReporting.Name = "panelReporting";
            // 
            // btnListeDeVoyage
            // 
            this.btnListeDeVoyage.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnListeDeVoyage, "btnListeDeVoyage");
            this.btnListeDeVoyage.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnListeDeVoyage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnListeDeVoyage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnListeDeVoyage.ForeColor = System.Drawing.Color.White;
            this.btnListeDeVoyage.Name = "btnListeDeVoyage";
            this.btnListeDeVoyage.UseVisualStyleBackColor = false;
            // 
            // btnListePassager
            // 
            this.btnListePassager.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnListePassager, "btnListePassager");
            this.btnListePassager.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnListePassager.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnListePassager.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnListePassager.ForeColor = System.Drawing.Color.White;
            this.btnListePassager.Name = "btnListePassager";
            this.btnListePassager.UseVisualStyleBackColor = false;
            // 
            // btnListeDestination
            // 
            this.btnListeDestination.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnListeDestination, "btnListeDestination");
            this.btnListeDestination.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnListeDestination.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnListeDestination.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnListeDestination.ForeColor = System.Drawing.Color.White;
            this.btnListeDestination.Name = "btnListeDestination";
            this.btnListeDestination.UseVisualStyleBackColor = false;
            // 
            // btnListeDeVehicule
            // 
            this.btnListeDeVehicule.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnListeDeVehicule, "btnListeDeVehicule");
            this.btnListeDeVehicule.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnListeDeVehicule.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnListeDeVehicule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnListeDeVehicule.ForeColor = System.Drawing.Color.White;
            this.btnListeDeVehicule.Name = "btnListeDeVehicule";
            this.btnListeDeVehicule.UseVisualStyleBackColor = false;
            this.btnListeDeVehicule.Click += new System.EventHandler(this.btnListeDeVehicule_Click);
            // 
            // btnReporting
            // 
            this.btnReporting.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnReporting, "btnReporting");
            this.btnReporting.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnReporting.FlatAppearance.BorderSize = 2;
            this.btnReporting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnReporting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnReporting.ForeColor = System.Drawing.Color.Black;
            this.btnReporting.Image = global::MyTrans.App.Properties.Resources.system_information_32px;
            this.btnReporting.Name = "btnReporting";
            this.btnReporting.UseVisualStyleBackColor = false;
            this.btnReporting.Click += new System.EventHandler(this.btnReporting_Click);
            // 
            // panelCheckIn
            // 
            this.panelCheckIn.Controls.Add(this.btnPersonneABord);
            this.panelCheckIn.Controls.Add(this.btnCheckIn);
            resources.ApplyResources(this.panelCheckIn, "panelCheckIn");
            this.panelCheckIn.Name = "panelCheckIn";
            // 
            // btnPersonneABord
            // 
            this.btnPersonneABord.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnPersonneABord, "btnPersonneABord");
            this.btnPersonneABord.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPersonneABord.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnPersonneABord.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnPersonneABord.ForeColor = System.Drawing.Color.White;
            this.btnPersonneABord.Name = "btnPersonneABord";
            this.btnPersonneABord.UseVisualStyleBackColor = false;
            this.btnPersonneABord.Click += new System.EventHandler(this.btnPersonneABord_Click);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnCheckIn, "btnCheckIn");
            this.btnCheckIn.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnCheckIn.FlatAppearance.BorderSize = 2;
            this.btnCheckIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnCheckIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnCheckIn.ForeColor = System.Drawing.Color.Black;
            this.btnCheckIn.Image = global::MyTrans.App.Properties.Resources.Checklist_32px;
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click_1);
            // 
            // panelProgrammation
            // 
            this.panelProgrammation.Controls.Add(this.btnTarification);
            this.panelProgrammation.Controls.Add(this.btnVoyage);
            this.panelProgrammation.Controls.Add(this.btnProgrammation);
            resources.ApplyResources(this.panelProgrammation, "panelProgrammation");
            this.panelProgrammation.Name = "panelProgrammation";
            // 
            // btnTarification
            // 
            this.btnTarification.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnTarification, "btnTarification");
            this.btnTarification.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnTarification.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnTarification.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnTarification.ForeColor = System.Drawing.Color.White;
            this.btnTarification.Name = "btnTarification";
            this.btnTarification.UseVisualStyleBackColor = false;
            this.btnTarification.Click += new System.EventHandler(this.btnTarification_Click);
            // 
            // btnVoyage
            // 
            this.btnVoyage.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnVoyage, "btnVoyage");
            this.btnVoyage.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnVoyage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnVoyage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnVoyage.ForeColor = System.Drawing.Color.White;
            this.btnVoyage.Name = "btnVoyage";
            this.btnVoyage.UseVisualStyleBackColor = false;
            this.btnVoyage.Click += new System.EventHandler(this.btnVoyage_Click);
            // 
            // btnProgrammation
            // 
            this.btnProgrammation.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnProgrammation, "btnProgrammation");
            this.btnProgrammation.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnProgrammation.FlatAppearance.BorderSize = 2;
            this.btnProgrammation.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnProgrammation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnProgrammation.ForeColor = System.Drawing.Color.Black;
            this.btnProgrammation.Image = global::MyTrans.App.Properties.Resources.Schedule_32px;
            this.btnProgrammation.Name = "btnProgrammation";
            this.btnProgrammation.UseVisualStyleBackColor = false;
            this.btnProgrammation.Click += new System.EventHandler(this.btnProgrammation_Click_1);
            // 
            // panelFichierDeBase
            // 
            this.panelFichierDeBase.Controls.Add(this.btnDestination);
            this.panelFichierDeBase.Controls.Add(this.btnPersonne);
            this.panelFichierDeBase.Controls.Add(this.btnVehicule);
            this.panelFichierDeBase.Controls.Add(this.btnFichier);
            resources.ApplyResources(this.panelFichierDeBase, "panelFichierDeBase");
            this.panelFichierDeBase.Name = "panelFichierDeBase";
            // 
            // btnDestination
            // 
            this.btnDestination.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnDestination, "btnDestination");
            this.btnDestination.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDestination.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnDestination.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnDestination.ForeColor = System.Drawing.Color.White;
            this.btnDestination.Name = "btnDestination";
            this.btnDestination.UseVisualStyleBackColor = false;
            this.btnDestination.Click += new System.EventHandler(this.btnDestination_Click);
            // 
            // btnPersonne
            // 
            this.btnPersonne.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnPersonne, "btnPersonne");
            this.btnPersonne.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPersonne.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnPersonne.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnPersonne.ForeColor = System.Drawing.Color.White;
            this.btnPersonne.Name = "btnPersonne";
            this.btnPersonne.UseVisualStyleBackColor = false;
            this.btnPersonne.Click += new System.EventHandler(this.btnPersonne_Click);
            // 
            // btnVehicule
            // 
            this.btnVehicule.BackColor = System.Drawing.Color.DarkGray;
            resources.ApplyResources(this.btnVehicule, "btnVehicule");
            this.btnVehicule.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnVehicule.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnVehicule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnVehicule.ForeColor = System.Drawing.Color.White;
            this.btnVehicule.Name = "btnVehicule";
            this.btnVehicule.UseVisualStyleBackColor = false;
            this.btnVehicule.Click += new System.EventHandler(this.btnVehicule_Click_1);
            // 
            // btnFichier
            // 
            this.btnFichier.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.btnFichier, "btnFichier");
            this.btnFichier.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnFichier.FlatAppearance.BorderSize = 2;
            this.btnFichier.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnFichier.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnFichier.ForeColor = System.Drawing.Color.Black;
            this.btnFichier.Image = global::MyTrans.App.Properties.Resources.Add_List_32px;
            this.btnFichier.Name = "btnFichier";
            this.btnFichier.UseVisualStyleBackColor = false;
            this.btnFichier.Click += new System.EventHandler(this.btnFichier_Click_1);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.button3, "button3");
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.DimGray;
            this.panelMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMenu.Controls.Add(this.btnMenu);
            this.panelMenu.Controls.Add(this.panel1);
            resources.ApplyResources(this.panelMenu, "panelMenu");
            this.panelMenu.Name = "panelMenu";
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.White;
            this.btnMenu.BackgroundImage = global::MyTrans.App.Properties.Resources.Top_Menu_48px;
            resources.ApplyResources(this.btnMenu, "btnMenu");
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Khaki;
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click_1);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // metroPanelOption
            // 
            this.metroPanelOption.Controls.Add(this.btnExit);
            this.metroPanelOption.Controls.Add(this.groupBoxApparence);
            resources.ApplyResources(this.metroPanelOption, "metroPanelOption");
            this.metroPanelOption.HorizontalScrollbarBarColor = true;
            this.metroPanelOption.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanelOption.HorizontalScrollbarSize = 10;
            this.metroPanelOption.Name = "metroPanelOption";
            this.metroPanelOption.VerticalScrollbarBarColor = true;
            this.metroPanelOption.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanelOption.VerticalScrollbarSize = 10;
            this.metroPanelOption.Paint += new System.Windows.Forms.PaintEventHandler(this.metroPanelOption_Paint);
            // 
            // btnExit
            // 
            resources.ApplyResources(this.btnExit, "btnExit");
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Name = "btnExit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click_1);
            // 
            // groupBoxApparence
            // 
            this.groupBoxApparence.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxApparence.Controls.Add(this.comboBoxTheme);
            this.groupBoxApparence.Controls.Add(this.label1);
            this.groupBoxApparence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.groupBoxApparence, "groupBoxApparence");
            this.groupBoxApparence.Name = "groupBoxApparence";
            this.groupBoxApparence.TabStop = false;
            // 
            // comboBoxTheme
            // 
            this.comboBoxTheme.BackColor = System.Drawing.SystemColors.ButtonFace;
            resources.ApplyResources(this.comboBoxTheme, "comboBoxTheme");
            this.comboBoxTheme.FormattingEnabled = true;
            this.comboBoxTheme.Items.AddRange(new object[] {
            resources.GetString("comboBoxTheme.Items"),
            resources.GetString("comboBoxTheme.Items1")});
            this.comboBoxTheme.Name = "comboBoxTheme";
            this.comboBoxTheme.SelectedIndexChanged += new System.EventHandler(this.comboBoxTheme_SelectedIndexChanged_1);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.SystemColors.MenuBar;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu,
            this.viewMenu,
            this.toolsMenu,
            this.helpMenu});
            resources.ApplyResources(this.menuStrip, "menuStrip");
            this.menuStrip.Name = "menuStrip";
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            resources.ApplyResources(this.fileMenu, "fileMenu");
            this.fileMenu.Image = global::MyTrans.App.Properties.Resources.File_32px;
            this.fileMenu.Name = "fileMenu";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Image = global::MyTrans.App.Properties.Resources.Close_Window_2_32px;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            resources.ApplyResources(this.exitToolStripMenuItem, "exitToolStripMenuItem");
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolsStripMenuItem_Click);
            // 
            // viewMenu
            // 
            this.viewMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pageDacceuilToolStripMenuItem,
            this.statusBarToolStripMenuItem});
            resources.ApplyResources(this.viewMenu, "viewMenu");
            this.viewMenu.Image = global::MyTrans.App.Properties.Resources.View_32px;
            this.viewMenu.Name = "viewMenu";
            // 
            // pageDacceuilToolStripMenuItem
            // 
            this.pageDacceuilToolStripMenuItem.Name = "pageDacceuilToolStripMenuItem";
            resources.ApplyResources(this.pageDacceuilToolStripMenuItem, "pageDacceuilToolStripMenuItem");
            this.pageDacceuilToolStripMenuItem.Click += new System.EventHandler(this.pageDacceuilToolStripMenuItem_Click);
            // 
            // statusBarToolStripMenuItem
            // 
            this.statusBarToolStripMenuItem.Checked = true;
            this.statusBarToolStripMenuItem.CheckOnClick = true;
            this.statusBarToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.statusBarToolStripMenuItem.Name = "statusBarToolStripMenuItem";
            resources.ApplyResources(this.statusBarToolStripMenuItem, "statusBarToolStripMenuItem");
            this.statusBarToolStripMenuItem.Click += new System.EventHandler(this.StatusBarToolStripMenuItem_Click);
            // 
            // toolsMenu
            // 
            this.toolsMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.optionsToolStripMenuItem});
            resources.ApplyResources(this.toolsMenu, "toolsMenu");
            this.toolsMenu.Image = global::MyTrans.App.Properties.Resources.Support_32px;
            this.toolsMenu.Name = "toolsMenu";
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Image = global::MyTrans.App.Properties.Resources.Settings_32px;
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            resources.ApplyResources(this.optionsToolStripMenuItem, "optionsToolStripMenuItem");
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // helpMenu
            // 
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            resources.ApplyResources(this.helpMenu, "helpMenu");
            this.helpMenu.Image = global::MyTrans.App.Properties.Resources.Help_32px;
            this.helpMenu.Name = "helpMenu";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Image = global::MyTrans.App.Properties.Resources.Info_32px;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            resources.ApplyResources(this.aboutToolStripMenuItem, "aboutToolStripMenuItem");
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.SystemColors.Control;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            resources.ApplyResources(this.statusStrip, "statusStrip");
            this.statusStrip.Name = "statusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.ForeColor = System.Drawing.Color.Black;
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            resources.ApplyResources(this.toolStripStatusLabel, "toolStripStatusLabel");
            // 
            // timerPourFichier
            // 
            this.timerPourFichier.Interval = 15;
            this.timerPourFichier.Tick += new System.EventHandler(this.timerPourFichier_Tick);
            // 
            // timerPourProgrammer
            // 
            this.timerPourProgrammer.Interval = 15;
            this.timerPourProgrammer.Tick += new System.EventHandler(this.timerPourProgrammer_Tick);
            // 
            // timerPourCheckIn
            // 
            this.timerPourCheckIn.Interval = 15;
            this.timerPourCheckIn.Tick += new System.EventHandler(this.timerPourCheckIn_Tick);
            // 
            // timerPourSplitContainer
            // 
            this.timerPourSplitContainer.Interval = 15;
            this.timerPourSplitContainer.Tick += new System.EventHandler(this.timerPourSplitContainer_Tick);
            // 
            // timerPourReporting
            // 
            this.timerPourReporting.Interval = 15;
            this.timerPourReporting.Tick += new System.EventHandler(this.timerPourReporting_Tick);
            // 
            // FormulaireDeBase
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "FormulaireDeBase";
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.SystemShadow;
            this.Style = MetroFramework.MetroColorStyle.Teal;
            this.TransparencyKey = System.Drawing.Color.Empty;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormulaireDeBase_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelContenuMenu.ResumeLayout(false);
            this.panelReporting.ResumeLayout(false);
            this.panelCheckIn.ResumeLayout(false);
            this.panelProgrammation.ResumeLayout(false);
            this.panelFichierDeBase.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.metroPanelOption.ResumeLayout(false);
            this.groupBoxApparence.ResumeLayout(false);
            this.groupBoxApparence.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewMenu;
        private System.Windows.Forms.ToolStripMenuItem statusBarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsMenu;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpMenu;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Timer timerPourFichier;
        private System.Windows.Forms.Timer timerPourProgrammer;
        private System.Windows.Forms.Timer timerPourCheckIn;
        private System.Windows.Forms.Timer timerPourSplitContainer;
        private MetroFramework.Controls.MetroPanel metroPanelOption;
        private System.Windows.Forms.GroupBox groupBoxApparence;
        private System.Windows.Forms.ComboBox comboBoxTheme;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ToolStripMenuItem pageDacceuilToolStripMenuItem;
        private System.Windows.Forms.Timer timerPourReporting;
        private System.Windows.Forms.Panel panelContenuMenu;
        private System.Windows.Forms.Panel panelReporting;
        private System.Windows.Forms.Button btnListeDeVoyage;
        private System.Windows.Forms.Button btnListePassager;
        private System.Windows.Forms.Button btnListeDestination;
        private System.Windows.Forms.Button btnListeDeVehicule;
        private System.Windows.Forms.Button btnReporting;
        private System.Windows.Forms.Panel panelCheckIn;
        private System.Windows.Forms.Button btnPersonneABord;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Panel panelProgrammation;
        private System.Windows.Forms.Button btnTarification;
        private System.Windows.Forms.Button btnVoyage;
        private System.Windows.Forms.Button btnProgrammation;
        private System.Windows.Forms.Panel panelFichierDeBase;
        private System.Windows.Forms.Button btnDestination;
        private System.Windows.Forms.Button btnPersonne;
        private System.Windows.Forms.Button btnVehicule;
        private System.Windows.Forms.Button btnFichier;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Panel panel1;
    }
}



