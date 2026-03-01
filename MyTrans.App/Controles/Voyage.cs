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
using Bunifu.Framework.UI;
using MyTrans.Metier;

namespace MyTrans.App.Controles
{
    public partial class Voyage : MetroUserControl
    {
        private VoyageMetier voyageMetier = new VoyageMetier();

        private PassagerParVoyageMetier passagerParVoyageMetier = new PassagerParVoyageMetier();

        private PiloteParVoyageMetier piloteParVoyageMetier = new PiloteParVoyageMetier();

        public Voyage()
        {
            InitializeComponent();
        }

        private void Voyage_Load(object sender, EventArgs e)
        {
            this.splitContainer1.SplitterDistance = 400;
            this.ActualiserDataGrid();
            this.GridViewCellSize();
            this.CheckedListBoxListePassgerFill();
            this.CheckedListBoxListePiloteFill();
            this.CbxVehiculeFill();
            this.CbxDestinationDepartFill();
            this.CbxDestinationArriveeFill();
            this.EffacerChamps();

            // Verouillage des controles lorsque l'ID est vide.

            if (this.txtIdVoyage.Text == "")
            {
                this.cbxVehicule.Enabled = false;
                this.cbxDestinationDepart.Enabled = false;
                this.cbxDestinationArrivee.Enabled = false;
                this.maskedTextBoxHeureDepart.Enabled = false;
                this.numericUpDownDuree.Enabled = false;
                this.checkedListBoxListePassager.Enabled = false;
                this.checkedListBoxListePilote.Enabled = false;
            }
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Hide();
        }

        // Méthode permettant d'actualiser le datagridView

        private void ActualiserDataGrid()
        {
            BindingSource Bindingsource1 = new BindingSource();
            Bindingsource1.DataSource = voyageMetier.ChampsDeGrid();
            this.metroGridListeVoyage.DataSource = Bindingsource1;
            this.metroGridListeVoyage.Refresh();
            this.bindingNavigatorVoyage.BindingSource = Bindingsource1;
        }

        private void GridViewCellSize()
        {
            this.metroGridListeVoyage.Columns[0].Width = 180;
            this.metroGridListeVoyage.Columns[1].Width = 180;
            this.metroGridListeVoyage.Columns[2].Width = 180;
            this.metroGridListeVoyage.Columns[3].Width = 180;
            this.metroGridListeVoyage.Columns[4].Width = 180;
            this.metroGridListeVoyage.Columns[5].Width = 165;
        }

        private void EffacerChamps()
        {
            this.txtIdVoyage.Text = "";
            this.cbxVehicule.Text = "";
            this.cbxDestinationDepart.Text = "";
            this.cbxDestinationArrivee.Text = "";
            this.maskedTextBoxHeureDepart.Text = "";
            this.numericUpDownDuree.ResetText();
            this.btnMessageSucces.Visible = false;
            this.btnMessageInfo.Visible = false;
            this.errorProvider1.Clear();

            foreach (int i in checkedListBoxListePassager.CheckedIndices)
            {
                checkedListBoxListePassager.SetItemCheckState(i, CheckState.Unchecked);
            }
            foreach (int i in checkedListBoxListePilote.CheckedIndices)
            {
                checkedListBoxListePilote.SetItemCheckState(i, CheckState.Unchecked);
            }
        }

        #region

        // Méthode permettant de remplir le checkedListBox.
        private void CheckedListBoxListePassgerFill()
        {
            this.checkedListBoxListePassager.DataSource = this.voyageMetier.CheckedListBoxListePassagerFill().Tables["MyTrans.Personne"];
            this.checkedListBoxListePassager.DisplayMember = "Passager";
        }
        private void CheckedListBoxListePiloteFill()
        {
            this.checkedListBoxListePilote.DataSource = this.voyageMetier.CheckedListBoxListePiloteFill().Tables["MyTrans.Personne"];
            this.checkedListBoxListePilote.DisplayMember = "Pilote";
        }

        // Méthode permettant de remplir le comboBox.
        private void CbxVehiculeFill()
        {
            this.cbxVehicule.DataSource = this.voyageMetier.CbxVehiculeFill().Tables["MyTrans.Vehicule"];
            this.cbxVehicule.DisplayMember = "id_vehicule";
        }
 
        private void CbxDestinationDepartFill()
        {
            this.cbxDestinationDepart.DataSource = this.voyageMetier.CbxDestinationDepartFill().Tables["MyTrans.Destination"];
            this.cbxDestinationDepart.DisplayMember = "libelle_destination";
        }

        private void CbxDestinationArriveeFill()
        {
            this.cbxDestinationArrivee.DataSource = this.voyageMetier.CbxDestinationArriveeFill().Tables["MyTrans.Destination"];
            this.cbxDestinationArrivee.DisplayMember = "libelle_destination";
        }

        #endregion

        private void txtIdVoyage_MouseEnter(object sender, EventArgs e)
        {
            if (txtIdVoyage.Text.Length == 0)
            {
                ToolTip myTooltip;
                myTooltip = new ToolTip();
                myTooltip.SetToolTip(txtIdVoyage, "Cliquez sur le bouton nouveau pour générer un ID");
            }
        }

        private void comboBoxVehicule_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.cbxDestinationDepart.Focus();
            }
        }

        private void comboBoxDestinationDepart_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.cbxDestinationArrivee.Focus();
            }
        }

        private void comboBoxDestinationArrivee_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.maskedTextBoxHeureDepart.Focus();
            }
        }

        private void maskedTextBoxHeureDepart_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.numericUpDownDuree.Focus();
            }
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            this.txtIdVoyage.Text = this.voyageMetier.Nouveau().ToString();

            this.cbxVehicule.Enabled = true;
            this.cbxDestinationDepart.Enabled = true;
            this.cbxDestinationArrivee.Enabled = true;
            this.maskedTextBoxHeureDepart.Enabled = true;
            this.numericUpDownDuree.Enabled = true;
            this.checkedListBoxListePassager.Enabled = true;
            this.checkedListBoxListePilote.Enabled = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();

            this.cbxVehicule.Enabled = false;
            this.cbxDestinationDepart.Enabled = false;
            this.cbxDestinationArrivee.Enabled = false;
            this.maskedTextBoxHeureDepart.Enabled = false;
            this.numericUpDownDuree.Enabled = false;
            this.checkedListBoxListePassager.Enabled = false;
            this.checkedListBoxListePilote.Enabled = false;

            foreach (int i in checkedListBoxListePassager.CheckedIndices)
            {
                checkedListBoxListePassager.SetItemCheckState(i, CheckState.Unchecked);
            }

            foreach (int i in checkedListBoxListePilote.CheckedIndices)
            {
                checkedListBoxListePilote.SetItemCheckState(i, CheckState.Unchecked);
            }
        }

        #region Mapping couche metier et couche UI.

        private string GetIdPassager(string prenom, string nom)
        {
            return this.voyageMetier.GetIdPassager(prenom, nom);
        }

        private string GetIdPilote(string prenom, string nom)
        {
            return this.voyageMetier.GetIdPilote(prenom, nom); 
        }

        private string GetIdDestinationDepart(string libelleDestination)
        {
            return this.voyageMetier.GetIdDestinationDepart(libelleDestination);
        }

        private string GetIdDestinationArrivee(string libelleDestination)
        {
            return this.voyageMetier.GetIdDestinationArrivee(libelleDestination);
        }
        private void AjouterVoyage(VoyageMetier voyageMetier)
        {
            // Assignation

            this.voyageMetier.IdVoyage = this.txtIdVoyage.Text.ToString();
            this.voyageMetier.IdVehicule = this.cbxVehicule.Text.ToString();
            this.voyageMetier.IdPassager = this.GetIdPassager(PrenomPassager().Trim().ToString(), NomPassager().Trim().ToString());
            this.voyageMetier.IdPilote = this.GetIdPilote(PrenomPilote().Trim().ToString(), NomPilote().Trim().ToString());
            this.voyageMetier.IdDestinationDepart = this.GetIdDestinationDepart(this.cbxDestinationDepart.Text.ToString());
            this.voyageMetier.IdDestinationArrivee = this.GetIdDestinationArrivee(this.cbxDestinationArrivee.Text.ToString());
            this.voyageMetier.HeureDepart = this.maskedTextBoxHeureDepart.Text.ToString();
            this.voyageMetier.Duree = Convert.ToInt32(this.numericUpDownDuree.Value);

            // Ajout

            this.voyageMetier.Ajouter(voyageMetier);
        }

        private void ModifierVoyage(VoyageMetier voyageMetier)
        {
            // Assignation

            this.voyageMetier.IdVoyage = this.txtIdVoyage.Text.ToString();
            this.voyageMetier.IdVehicule = this.cbxVehicule.Text.ToString();
            this.voyageMetier.IdPassager = this.GetIdPassager(PrenomPassager().Trim().ToString(), NomPassager().Trim().ToString());
            this.voyageMetier.IdPilote = this.GetIdPilote(PrenomPilote().Trim().ToString(), NomPilote().Trim().ToString());
            this.voyageMetier.IdDestinationDepart = this.GetIdDestinationDepart(this.cbxDestinationDepart.Text.ToString());
            this.voyageMetier.IdDestinationArrivee = this.GetIdDestinationArrivee(this.cbxDestinationArrivee.Text.ToString());
            this.voyageMetier.HeureDepart = this.maskedTextBoxHeureDepart.Text.ToString();
            this.voyageMetier.Duree = Convert.ToInt32(this.numericUpDownDuree.Value);

            // Modification

            this.voyageMetier.Modifier(voyageMetier);
        }

        private void SupprimerVoyage(VoyageMetier voyageMetier)
        {
            this.voyageMetier.IdVoyage = this.txtIdVoyage.Text.ToString();
            this.voyageMetier.Supprimer(voyageMetier);
        }

        // Passager

        #endregion

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.cbxVehicule.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxVehicule, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxDestinationDepart.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxDestinationDepart, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxDestinationArrivee.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxDestinationArrivee, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.maskedTextBoxHeureDepart.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.maskedTextBoxHeureDepart, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.checkedListBoxListePassager.CheckedItems.Count == 0)
            {
                this.errorProvider1.SetError(this.checkedListBoxListePassager, "veuillez au moins cocher un élément");
                champVide = true;
            }
            if (this.checkedListBoxListePilote.CheckedItems.Count == 0)
            {
                this.errorProvider1.SetError(this.checkedListBoxListePilote, "veuillez cocher un élément");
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
                    this.AjouterVoyage(voyageMetier);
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
        
        private void checkedListBoxListePassager_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Permet de ne selectionner qu'un seul élément du CheckedListBox.

            if (this.checkedListBoxListePassager.CheckedItems.Count >= 1 && e.CurrentValue != CheckState.Checked)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        private void checkedListBoxListePilote_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Permet de ne selectionner qu'un seul élément du CheckedListBox.

            if (this.checkedListBoxListePilote.CheckedItems.Count >= 1 && e.CurrentValue != CheckState.Checked)
            {
                e.NewValue = e.CurrentValue;
            }
        }

        // Méthode permettant de récupérer le Prenom du Passager.
        private string PrenomPassager()
        {
            string prenomPassager = string.Empty;
            char[] Passager = this.checkedListBoxListePassager.GetItemText(this.checkedListBoxListePassager.SelectedItem).Trim().ToCharArray();
            prenomPassager = Passager[0].ToString();

            for (int i = 0; i < Passager.Length; i++)
            {
                if (i + 1 < Passager.Length)
                {
                    if (Passager[i + 1] != ' ')
                    {
                        prenomPassager = (prenomPassager + Passager[i + 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }

            return prenomPassager;
        }

        // Méthode permettant de récupérer le Nom du passager.
        private string NomPassager()
        {
            string nomPassager = string.Empty;
            char[] Passager = this.checkedListBoxListePassager.GetItemText(this.checkedListBoxListePassager.SelectedItem).Trim().ToCharArray();
            nomPassager = Passager[Passager.Length - 1].ToString();

            for (int i = Passager.Length - 1; i >= 0; i--)
            {
                if (i - 1 > 0)
                {
                    if (Passager[i - 1] != ' ')
                    {
                        nomPassager = (nomPassager + Passager[i - 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }
            char[] nom = nomPassager.Trim().ToCharArray();
            int n = nom.Length - 1;
            char temp = '\0';

            for (int j = 0; j < n / 2; j++)
            {
                temp = nom[j];
                nom[j] = nom[n - j];
                nom[n - j] = temp;
            }

            string name = String.Empty;
            name = nom[0].ToString();
            for (int i = 0; i < 0; i++)
            {
                if (i + 1 < nom.Length)
                {
                    if (nom[i + 1] != ' ')
                    {
                        name = (name + nom[i + 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }

            return name;
        }

        // Méthode permettant de récupérer le Prenom du Pilote.
        private string PrenomPilote()
        {
            string prenomPilote = string.Empty;
            char[] Pilote = this.checkedListBoxListePilote.GetItemText(this.checkedListBoxListePilote.SelectedItem).Trim().ToCharArray();
            prenomPilote = Pilote[0].ToString();

            for (int i = 0; i < Pilote.Length; i++)
            {
                if (i + 1 < Pilote.Length)
                {
                    if (Pilote[i + 1] != ' ')
                    {
                        prenomPilote = (prenomPilote + Pilote[i + 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }

            return prenomPilote;
        }

        // Méthode permettant de récupérer le Nom du pilote.
        private string NomPilote()
        {
            string nomPilote = string.Empty;
            char[] Pilote = this.checkedListBoxListePilote.GetItemText(this.checkedListBoxListePilote.SelectedItem).Trim().ToCharArray();
            nomPilote = Pilote[Pilote.Length - 1].ToString();

            for (int i = Pilote.Length - 1; i >= 0; i--)
            {
                if (i - 1 > 0)
                {
                    if (Pilote[i - 1] != ' ')
                    {
                        nomPilote = (nomPilote + Pilote[i - 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }
            char[] nom = nomPilote.Trim().ToCharArray();
            int n = nom.Length - 1;
            char temp = '\0';

            for (int j = 0; j < n / 2; j++)
            {
                temp = nom[j];
                nom[j] = nom[n - j];
                nom[n - j] = temp;
            }

            string name = String.Empty;
            name = nom[0].ToString();
            for (int i = 0; i < 0; i++)
            {
                if (i + 1 < nom.Length)
                {
                    if (nom[i + 1] != ' ')
                    {
                        name = (name + nom[i + 1]).ToString().Trim();
                    }
                    else
                        break;
                }
                else
                    break;
            }

            return name;
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {

            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.cbxVehicule.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxVehicule, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxDestinationDepart.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxDestinationDepart, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxDestinationArrivee.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxDestinationArrivee, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.maskedTextBoxHeureDepart.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.maskedTextBoxHeureDepart, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.checkedListBoxListePassager.CheckedItems.Count == 0)
            {
                this.errorProvider1.SetError(this.checkedListBoxListePassager, "veuillez au moins cocher un élément");
                champVide = true;
            }
            if (this.checkedListBoxListePilote.CheckedItems.Count == 0)
            {
                this.errorProvider1.SetError(this.checkedListBoxListePilote, "veuillez cocher un élément");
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
                    this.ModifierVoyage(voyageMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Modification effectuée avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();

                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de l'ajout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void metroGridListeVoyage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtIdVoyage.Enabled = true;
            this.cbxVehicule.Enabled = true;
            this.cbxDestinationDepart.Enabled = true;
            this.cbxDestinationArrivee.Enabled = true;
            this.maskedTextBoxHeureDepart.Enabled = true;
            this.numericUpDownDuree.Enabled = true;
            this.checkedListBoxListePassager.Enabled = true;
            this.checkedListBoxListePilote.Enabled = true;
            int index;
            index = e.RowIndex;
            DataGridViewRow selectedRow;
            try
            {
                selectedRow = metroGridListeVoyage.Rows[index];
                this.txtIdVoyage.Text = selectedRow.Cells[0].Value.ToString();
                this.cbxVehicule.Text = selectedRow.Cells[1].Value.ToString();
                this.cbxDestinationDepart.Text = selectedRow.Cells[2].Value.ToString();
                this.cbxDestinationArrivee.Text = selectedRow.Cells[3].Value.ToString();
                this.maskedTextBoxHeureDepart.Text = selectedRow.Cells[4].Value.ToString();
                this.numericUpDownDuree.Text = selectedRow.Cells[5].Value.ToString();
            }
            catch
            {
                this.EffacerChamps();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            errorProvider1.Clear();

            if (txtIdVoyage.Text == string.Empty)
            {
                errorProvider1.SetError(txtIdVoyage, "veuillez remplir ce champ");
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
                    this.SupprimerVoyage(voyageMetier);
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
    }
}
