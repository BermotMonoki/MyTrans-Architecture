using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetroFramework.Forms;
using MetroFramework.Controls;
using System.Windows.Forms;
using MyTrans.App.Controles;
using MyTrans.Reporting;

namespace MyTrans.App.Fomulaires
{
    public partial class FormulaireDeBase : MetroForm
    {
        private bool isCollapsedOne = true;
        private bool isCollapsedTwo = true;
        private bool isCollapsedThree = true;
        private bool isCollapsedFour = true;
        private bool isCollapsedFive = true;

        public FormulaireDeBase()
        {
            InitializeComponent();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Fichiers texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Fichiers texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void FormulaireDeBase_Load(object sender, EventArgs e)
        {
            this.splitContainer1.SplitterDistance = 50;
            this.comboBoxTheme.SelectedIndex = 0;
            this.AfficherAcceuil();
        }

        private void timerPourFichier_Tick(object sender, EventArgs e)
        {
            if (isCollapsedOne)
            {
                panelFichierDeBase.Height += 10;

                if (panelFichierDeBase.Size == panelFichierDeBase.MaximumSize)
                {
                    timerPourFichier.Stop();
                    isCollapsedOne = false;
                    
                }
            }
            else
            {
                panelFichierDeBase.Height -= 10;

                if (panelFichierDeBase.Size == panelFichierDeBase.MinimumSize)
                {
                    timerPourFichier.Stop();
                    isCollapsedOne = true;
                }
            }
        }

        private void timerPourProgrammer_Tick(object sender, EventArgs e)
        {
            if (isCollapsedTwo)
            {
                panelProgrammation.Height += 10;

                if (panelProgrammation.Size == panelProgrammation.MaximumSize)
                {
                    timerPourProgrammer.Stop();
                    isCollapsedTwo = false;
                }
            }
            else
            {
                panelProgrammation.Height -= 10;

                if (panelProgrammation.Size == panelProgrammation.MinimumSize)
                {
                    timerPourProgrammer.Stop();
                    isCollapsedTwo = true;
                }
            }
        }

        private void timerPourCheckIn_Tick(object sender, EventArgs e)
        {
            if (isCollapsedThree)
            {
                panelCheckIn.Height += 10;

                if (panelCheckIn.Size == panelCheckIn.MaximumSize)
                {
                    timerPourCheckIn.Stop();
                    isCollapsedThree = false;
                }
            }
            else
            {
                panelCheckIn.Height -= 10;

                if (panelCheckIn.Size == panelCheckIn.MinimumSize)
                {
                    timerPourCheckIn.Stop();
                    isCollapsedThree = true;
                }
            }
        }

        private void timerPourSplitContainer_Tick(object sender, EventArgs e)
        {
            if (isCollapsedFour)
            {
                panelContenuMenu.Width += 10;

                if (panelContenuMenu.Size == panelContenuMenu.MaximumSize)
                {
                    timerPourSplitContainer.Stop();
                    isCollapsedFour = false;
                }
            }
            else
            {
                panelContenuMenu.Width -= 10;

                if (panelContenuMenu.Size == panelContenuMenu.MinimumSize)
                {
                    timerPourSplitContainer.Stop();
                    isCollapsedFour = true;
                }
            }
        }

        private void btnMenu_Click_1(object sender, EventArgs e)
        {
            if (splitContainer1.SplitterDistance >= 50 && splitContainer1.SplitterDistance <=52)
            {
                splitContainer1.SplitterDistance = 185;
                timerPourSplitContainer.Start();
            }
            else
            {
                splitContainer1.SplitterDistance = 50;
                timerPourSplitContainer.Start();
            }
        }

        private void btnVehicule_Click_1(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Vehicle monVehicule = new Vehicle();
            monVehicule.Parent = this.splitContainer1.Panel2;
            monVehicule.Dock = DockStyle.Fill;
            monVehicule.Show();
            monVehicule.BringToFront();
        }

        private void btnFichier_Click_1(object sender, EventArgs e)
        {
            timerPourFichier.Start();
        }

        private void btnProgrammation_Click_1(object sender, EventArgs e)
        {
            timerPourProgrammer.Start();
        }

        private void btnCheckIn_Click_1(object sender, EventArgs e)
        {
            timerPourCheckIn.Start();
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            this.metroPanelOption.Show();
        }

        private void btnPersonne_Click(object sender, EventArgs e)
        {
            foreach(Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Personne personne = new Personne();
            personne.Parent = this.splitContainer1.Panel2;
            personne.Dock = DockStyle.Fill;
            personne.Show();
            personne.BringToFront();
        }

        private void btnDestination_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Destination destination = new Destination();
            destination.Parent = this.splitContainer1.Panel2;
            destination.Dock = DockStyle.Fill;
            destination.Show();
            destination.BringToFront();
        }

        private void comboBoxTheme_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (comboBoxTheme.SelectedIndex)
            {
                case 0:
                    this.Theme = MetroFramework.MetroThemeStyle.Light;
                    this.Refresh();
                    break;
                case 1:
                    this.Theme = MetroFramework.MetroThemeStyle.Dark;
                    this.Refresh();
                    break;
            }
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.metroPanelOption.Hide();
        }

        private void AfficherAcceuil()
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Acceuil acceuil = new  Acceuil();
            acceuil.Parent = this.splitContainer1.Panel2;
            acceuil.Dock = DockStyle.Fill;
            acceuil.Show();
            acceuil.BringToFront();
        }

        private void pageDacceuilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.AfficherAcceuil();
        }

        private void btnVoyage_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Voyage voyage = new Voyage();
            voyage.Parent = this.splitContainer1.Panel2;
            voyage.Dock = DockStyle.Fill;
            voyage.Show();
            voyage.BringToFront();
        }

        private void btnTarification_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Tarification tarification = new Tarification();
            tarification.Parent = this.splitContainer1.Panel2;
            tarification.Dock = DockStyle.Fill;
            tarification.Show();
            tarification.BringToFront();
        }

        private void btnPersonneABord_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            Abord abord = new Abord();
            abord.Parent = this.splitContainer1.Panel2;
            abord.Dock = DockStyle.Fill;
            abord.Show();
            abord.BringToFront();
        }

        private void timerPourReporting_Tick(object sender, EventArgs e)
        {
            if (isCollapsedFive)
            {
                panelReporting.Height += 10;

                if (panelReporting.Size == panelReporting.MaximumSize)
                {
                    timerPourReporting.Stop();
                    isCollapsedFive = false;
                }
            }
            else
            {
                panelReporting.Height -= 10;

                if (panelReporting.Size == panelReporting.MinimumSize)
                {
                    timerPourReporting.Stop();
                    isCollapsedFive = true;
                }
            }
        }

        private void btnReporting_Click(object sender, EventArgs e)
        {
            timerPourReporting.Start();
        }

        private void btnListeDeVehicule_Click(object sender, EventArgs e)
        {
            foreach (Control metroUserControl in splitContainer1.Panel2.Controls)
            {
                metroUserControl.Hide();
            }
            ListeVehicule listeVehicule = new ListeVehicule();
            listeVehicule.Parent = this.splitContainer1.Panel2;
            listeVehicule.Dock = DockStyle.Fill;
            listeVehicule.Show();
            listeVehicule.BringToFront();
        }

        private void metroPanelOption_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
