using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MetroFramework.Controls;
using MyTrans.Metier;

namespace MyTrans.App.Controles
{
    public partial class Personne : MetroUserControl
    {
        private PassagerMetier passagerMetier = new PassagerMetier();

        private PiloteMetier piloteMetier = new PiloteMetier();

        private bool isCollapsed = true;

        private bool isCollapsedtwo = true;

        private string photo = string.Empty;

        public Personne()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void timerPourInformationSurPilote_Tick(object sender, EventArgs e)
        {
            if (isCollapsed)
            {
                groupBoxInfosPilote.Width += 10;

                if (groupBoxInfosPilote.Size == groupBoxInfosPilote.MaximumSize)
                {
                    timerPourInformationSurPilote.Stop();
                    isCollapsed = false;
                }
            }
        }

        private void GridViewCellSize()
        {
            this.metroGridListePersonne.Columns[0].Width = 180;
            this.metroGridListePersonne.Columns[1].Width = 180;
            this.metroGridListePersonne.Columns[2].Width = 180;
            this.metroGridListePersonne.Columns[3].Width = 180;
            this.metroGridListePersonne.Columns[4].Width = 180;
            this.metroGridListePersonne.Columns[5].Width = 165;
        }

        // FORM LOAD
        private void Personne_Load(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();
            this.GridViewCellSize();
            this.splitContainer1.SplitterDistance = 400;

            // Verouillage des controles lorsque l'ID est vide.

            if (this.txtIdPersonne.Text == "")
            {
                this.txtNom.Enabled = false;
                this.txtPrenom.Enabled = false;
                this.radioButtonPassager.Enabled = false;
                this.radioButtonPilote.Enabled = false;
            }
        }

        private void radioButtonPilote_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonPilote.Checked == true)
            {
                timerPourInfosPilote2.Stop();
                timerPourInformationSurPilote.Start();
            }
            else
            {
                timerPourInformationSurPilote.Stop();
                timerPourInfosPilote2.Start();
            }
        }

        private void timerPourInfosPilote2_Tick(object sender, EventArgs e)
        {
            if(isCollapsedtwo)
            {
                groupBoxInfosPilote.Width -= 10;

                if (groupBoxInfosPilote.Size == groupBoxInfosPilote.MinimumSize)
                {
                    timerPourInformationSurPilote.Stop();
                    isCollapsed = true;
                }
            }
        }

        // Méthode permettant d'actualiser le datagridView

        private void ActualiserDataGrid()
        {
            BindingSource Bindingsource1 = new BindingSource();
            Bindingsource1.DataSource = passagerMetier.ChampsDeGrid();
            this.metroGridListePersonne.DataSource = Bindingsource1;
            this.metroGridListePersonne.Refresh();
            this.bindingNavigatorPersonne.BindingSource = Bindingsource1;
        }

        private void txtIdPersonne_MouseEnter(object sender, EventArgs e)
        {
            if (txtIdPersonne.Text.Length == 0)
            {
                ToolTip myTooltip;
                myTooltip = new ToolTip();
                myTooltip.SetToolTip(txtIdPersonne, "Cliquez sur le bouton nouveau pour générer un ID");
            }
        }

        private void EffacerChamps()
        {
            this.txtIdPersonne.Text = "";
            this.txtNom.Text = "";
            this.txtPrenom.Text = "";
            this.radioButtonPassager.Checked = false;
            this.radioButtonPilote.Checked = false;
            this.radioButtonPassager.Enabled = false;
            this.radioButtonPilote.Enabled = false;
            this.btnMessageSucces.Visible = false;
            this.btnMessageInfo.Visible = false;
            this.checkedListBoxPermisAvion.ClearSelected();
            this.checkedListBoxPermisTrain.ClearSelected();
            this.errorProvider1.Clear();
        }

        // Méthode appelée lorsqu'on clique sur le bouton nouveau.
        private void btnNouveau_Click(object sender, EventArgs e)
        {
            this.txtIdPersonne.Text = this.passagerMetier.Nouveau();

            this.txtNom.Enabled = true;
            this.txtPrenom.Enabled = true;
            this.radioButtonPassager.Enabled = true;
            this.radioButtonPilote.Enabled = true;

            this.txtNom.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();
            this.pbxPhotoPilote.Image = null;

            foreach (int i in checkedListBoxPermisAvion.CheckedIndices)
            {
                checkedListBoxPermisAvion.SetItemCheckState(i, CheckState.Unchecked);
            }

            foreach (int i in checkedListBoxPermisTrain.CheckedIndices)
            {
                checkedListBoxPermisTrain.SetItemCheckState(i, CheckState.Unchecked);
            }
        }

        #region Mapping couche metier et couche UI.

        /// <summary>
        /// Les Méthodes permettant de faire la liaison entre la couche UI et la couche metier.
        /// Ils ont en paramètre un objet du type PassagerMetier ou PiloteMetier.
        /// </summary>
        /// <param name="passagerMetier"></param>
        /// <param name="piloteMetier"></param>

        // Passager

        private void AjouterPassager(PassagerMetier passagerMetier)
        {
            // Assignation

            this.passagerMetier.IdPersonne = this.txtIdPersonne.Text.ToString();
            this.passagerMetier.Nom = this.txtNom.Text.ToString();
            this.passagerMetier.Prenom =this.txtPrenom.Text.ToString();

            // Enregistrement

            this.passagerMetier.Ajouter(passagerMetier);

        }
        private void ModifierPassager(PassagerMetier passagerMetier)
        {
            // Assignation

            this.passagerMetier.IdPersonne = this.txtIdPersonne.Text.ToString();
            this.passagerMetier.Nom = this.txtNom.Text.ToString();
            this.passagerMetier.Prenom = this.txtPrenom.Text.ToString();

            // Modification

            this.passagerMetier.Modifier(passagerMetier);
        }

        private void SupprimerPassager(PassagerMetier passagerMetier)
        {
            // Assignation

            this.passagerMetier.IdPersonne = this.txtIdPersonne.Text;

            // Suppression

            this.passagerMetier.Supprimer(passagerMetier);
        }

        // PILOTE
        
        private void AjouterPilote(PiloteMetier piloteMetier)
        {
            // Assignation

            this.piloteMetier.IdPersonne = this.txtIdPersonne.Text.ToString();
            this.piloteMetier.Nom = this.txtNom.Text.ToString();
            this.piloteMetier.Prenom = this.txtPrenom.Text.ToString();
            this.piloteMetier.PermisTrain =this.checkedListBoxPermisTrain.GetItemText(this.checkedListBoxPermisTrain.SelectedItem).ToString();
            this.piloteMetier.PermisAvion = this.checkedListBoxPermisAvion.GetItemText(this.checkedListBoxPermisAvion.SelectedItem).ToString();
            this.piloteMetier.DateEmbauche = this.dtpDateEmbauche.Value;
            this.piloteMetier.Photo = this.photo;

            // Enregistrement

            this.piloteMetier.Ajouter(piloteMetier);
        }

        private void ModifierPilote(PiloteMetier piloteMetier)
        {
            // Assignation

            this.piloteMetier.IdPersonne = this.txtIdPersonne.Text.ToString();
            this.piloteMetier.Nom = this.txtNom.Text.ToString();
            this.piloteMetier.Prenom = this.txtPrenom.Text.ToString();
            this.piloteMetier.PermisTrain = this.checkedListBoxPermisTrain.GetItemText(this.checkedListBoxPermisTrain.SelectedItem).ToString();
            this.piloteMetier.PermisAvion =  this.checkedListBoxPermisAvion.GetItemText(this.checkedListBoxPermisAvion.SelectedItem).ToString();
            this.piloteMetier.DateEmbauche = this.dtpDateEmbauche.Value;
            this.piloteMetier.Photo = this.photo;

            // Modification

            this.piloteMetier.Modifier(piloteMetier);
        }

        private void SupprimerPilote(PiloteMetier piloteMetier)
        {
            // Assignation

            this.piloteMetier.IdPersonne = this.txtIdPersonne.Text;

            // Suppression

            this.piloteMetier.Supprimer(piloteMetier);
        }

        #endregion

        private void checkedListBoxPermisTrain_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Permet de ne selectionner qu'un seul élément du CheckedListBox.
            
            if (this.checkedListBoxPermisTrain.CheckedItems.Count >= 1 && e.CurrentValue != CheckState.Checked)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        private void checkedListBoxPermisAvion_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (this.checkedListBoxPermisAvion.CheckedItems.Count >= 1 && e.CurrentValue != CheckState.Checked)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.txtNom.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtNom, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.txtPrenom.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtPrenom, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonPassager.Checked == false && radioButtonPilote.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Veuillez cocher une catégorie";
            }
            if (this.checkedListBoxPermisTrain.CheckedItems.Count == 0 && radioButtonPilote.Checked == true)
            {
                this.errorProvider1.SetError(this.checkedListBoxPermisTrain, "veuillez cocher un élément");
                champVide = true;
            }
            if (this.checkedListBoxPermisAvion.CheckedItems.Count == 0 && radioButtonPilote.Checked == true)
            {
                this.errorProvider1.SetError(this.checkedListBoxPermisAvion, "veuillez cocher un élément");
                champVide = true;
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else if (radioButtonPassager.Checked == true)
            {
                try
                {
                    this.AjouterPassager(passagerMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Ajout effectué avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();

                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de l'ajout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (radioButtonPilote.Checked == true)
            {
                try
                {
                    this.AjouterPilote(piloteMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Ajout effectué avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();

                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de l'ajout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.txtNom.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtNom, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.txtPrenom.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtPrenom, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonPassager.Checked == false && radioButtonPilote.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Veuillez cocher une catégorie";
            }
            if (this.checkedListBoxPermisTrain.CheckedItems.Count == 0 && radioButtonPilote.Checked == true)
            {
                this.errorProvider1.SetError(this.checkedListBoxPermisTrain, "veuillez cocher un élément");
                champVide = true;
            }
            if (this.checkedListBoxPermisAvion.CheckedItems.Count == 0 && radioButtonPilote.Checked == true)
            {
                this.errorProvider1.SetError(this.checkedListBoxPermisAvion, "veuillez cocher un élément");
                champVide = true;
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else if (radioButtonPassager.Checked == true)
            {
                try
                {
                    this.ModifierPassager(passagerMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Modification effectuée avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();

                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de la modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (radioButtonPilote.Checked == true)
            {
                try
                {
                    this.ModifierPilote(piloteMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Mofication effectuée avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();

                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de la modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            errorProvider1.Clear();

            if (txtIdPersonne.Text == string.Empty)
            {
                errorProvider1.SetError(txtIdPersonne, "veuillez remplir ce champ");
                champVide = true;
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else
            {
                try
                {
                    this.SupprimerPassager(passagerMetier);
                    this.SupprimerPilote(piloteMetier);
                    this.EffacerChamps();
                    this.btnMessageSucces.Text = "Suppression effectuée avec succès";
                    this.btnMessageSucces.Visible = true;
                    this.btnMessageInfo.Visible = false;
                    this.ActualiserDataGrid();
                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de la suppression", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Méthode utilisée lorsqu'on clique sur une cellule du DataGridView.

        private void metroGridListePersonne_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtIdPersonne.Enabled = true;
            this.txtNom.Enabled = true;
            this.txtPrenom.Enabled = true;
            this.radioButtonPassager.Enabled = true;
            this.radioButtonPilote.Enabled = true;
            int index;
            index = e.RowIndex;
            DataGridViewRow selectedRow;
            try
            {
                selectedRow = metroGridListePersonne.Rows[index];
                this.txtIdPersonne.Text = selectedRow.Cells[0].Value.ToString();
                this.txtNom.Text = selectedRow.Cells[1].Value.ToString();
                this.txtPrenom.Text = selectedRow.Cells[2].Value.ToString();
            }
            catch
            {
                this.EffacerChamps();
            }
        }
        
        private string ImporterImage()
        {
            string FileName = string.Empty;
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Tous les fichiers image (*.png;*.jpeg;*;*.jpg;*.jpe)|*.png;*jpeg;*.jpg;*.jpe*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            { 
                FileName = openFileDialog.FileName;
                pbxPhotoPilote.Image = Image.FromFile(openFileDialog.FileName);
            }
            return FileName;
        }

        // Méthode appelée  lorsqu'on clique sur le bouton Importer.
        private void btnImporter_Click(object sender, EventArgs e)
        {
            this.photo = this.ImporterImage();
        }

        private void textBoxRercherche_TextChanged(object sender, EventArgs e)
        {
            if (this.textBoxRercherche.Text == string.Empty)
            {
                this.EffacerChamps();
                this.ActualiserDataGrid();
                this.GridViewCellSize();
                this.textBoxRercherche.Select();
            }
            else
            {
                passagerMetier.RechercherPersonne(this.txtIdPersonne,this.txtNom,this.txtPrenom,this.textBoxRercherche,this.metroGridListePersonne);
            }
        }

        private void txtNom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.txtPrenom.Focus();
            }
        }
    }
}
