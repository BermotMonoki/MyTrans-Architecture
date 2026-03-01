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
using MyTrans.App.Fomulaires;
using MyTrans.Metier;

namespace MyTrans.App.Controles
{
    public partial class Vehicle : MetroUserControl
    {
        private TrainMetier trainMetier = new TrainMetier();

        private AvionMetier avionMetier = new AvionMetier();

        public Vehicle()
        {
            InitializeComponent();
        }

        private void Vehicle_Load(object sender, EventArgs e)
        {
            this.ActualiserDataGrid();
            this.EffacerChamps();
            this.splitContainer1.SplitterDistance = 560;
            this.metroGridListeVehicule.Columns[4].Width = 200;


            // Verouillage des controles lorsque l'ID est vide.

            if (this.txtIdVehicule.Text == "")
            {
                this.txtPoids.Enabled = false;
                this.txtNombrePassagers.Enabled = false;
                this.radioButtonAvion.Enabled = false;
                this.radioButtonTrain.Enabled = false;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        // Affichage des informations complémentaires du vehicule (Avion)

        private void radioButtonAvion_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonAvion.Checked == true)
            {
                panelLigne.Visible = true;
                panelAvion.Visible = true;
                panelTrain.Visible = false;
            }
            else
            {
                panelLigne.Visible = false;
                panelAvion.Visible = false;
            }
        }

        // Affichage des informations complémentaires du vehicule (Train)

        private void radioButtonTrain_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTrain.Checked == true)
            {
                panelLigne.Visible = true;
                panelTrain.Visible = true;
                panelAvion.Visible = false;

            }
            else
            {
                panelLigne.Visible = false;
                panelTrain.Visible = false;
            }
        }

        // Méthode permettant d'afficher une info-bulle lorsque la souris survole le textbox IdVéhicule

        private void txtIdVehicule_MouseEnter(object sender, EventArgs e)
        {
            if (txtIdVehicule.Text.Length == 0)
            {
                ToolTip myTooltip;
                myTooltip = new ToolTip();
                myTooltip.SetToolTip(txtIdVehicule, "Cliquez sur le bouton nouveau pour générer un ID");
            }
        }

       // Méthode permettant d'actualiser le datagridView

        private void ActualiserDataGrid()
        {
            BindingSource Bindingsource1 = new BindingSource();
            Bindingsource1.DataSource = trainMetier.ChampsDeGrid();
            this.metroGridListeVehicule.DataSource = Bindingsource1;
            this.metroGridListeVehicule.Refresh();
            this.bindingNavigatorVehicule.BindingSource = Bindingsource1;
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            this.txtIdVehicule.Text = this.trainMetier.Nouveau();

            this.txtPoids.Enabled = true;
            this.txtNombrePassagers.Enabled = true;
            this.radioButtonAvion.Enabled = true;
            this.radioButtonTrain.Enabled = true;

            this.txtPoids.Focus();
        }

        #region Mapping couche metier et couche UI.

        /// <summary>
        /// Les Méthodes permettant de faire la liaison entre la couche UI et la couche metier.
        /// Ils ont en paramètre un objet du type TrainMetier ou AvionMetier.
        /// </summary>
        /// <param name="trainMetier"></param>
        /// <param name="avionMetier"></param>
       
        // TRAIN

        private void AjouterTrain(TrainMetier trainMetier)
        {
            // Assignation

            this.trainMetier.IdVehicule = this.txtIdVehicule.Text;
            this.trainMetier.Poids = Convert.ToInt32(this.txtPoids.Value.ToString());
            this.trainMetier.NombrePassagers = Convert.ToInt32(this.txtNombrePassagers.Value.ToString());
            this.trainMetier.NombreWagons = Convert.ToInt32(txtNombreWagons.Value.ToString());

            // Enregistrement

            this.trainMetier.Ajouter(trainMetier);
        }

        private void ModifierTrain(TrainMetier trainMetier)
        {
            // Assignation

            this.trainMetier.IdVehicule = this.txtIdVehicule.Text;
            this.trainMetier.Poids = Convert.ToInt32(this.txtPoids.Value.ToString());
            this.trainMetier.NombrePassagers = Convert.ToInt32(this.txtNombrePassagers.Value.ToString());
            this.trainMetier.NombreWagons = Convert.ToInt32(txtNombreWagons.Value.ToString());

            // Modification

            this.trainMetier.Modifier(trainMetier);
        }

        private void SupprimerTrain(TrainMetier trainMetier)
        {
             // Assignation

            this.trainMetier.IdVehicule = this.txtIdVehicule.Text;

            // Suppression

            this.trainMetier.Supprimer(trainMetier);
        }

        // AVION

        private void AjouterAvion(AvionMetier avionMetier)
        {
            // Assignation

            this.avionMetier.IdVehicule = this.txtIdVehicule.Text;
            this.avionMetier.Poids = Convert.ToInt32(this.txtPoids.Value.ToString());
            this.avionMetier.NombrePassagers = Convert.ToInt32(this.txtNombrePassagers.Value.ToString());
            this.avionMetier.CapaciteReservoir = Convert.ToInt32(txtCapaciteReservoir.Value.ToString());

            // Enregistrement

            this.avionMetier.Ajouter(avionMetier);
        }

        private void ModifierAvion(AvionMetier avionMetier)
        {
            // Assignation

            this.avionMetier.IdVehicule = this.txtIdVehicule.Text;
            this.avionMetier.Poids = Convert.ToInt32(this.txtPoids.Value.ToString());
            this.avionMetier.NombrePassagers = Convert.ToInt32(this.txtNombrePassagers.Value.ToString());
            this.avionMetier.CapaciteReservoir = Convert.ToInt32(txtCapaciteReservoir.Value.ToString());

            // Modification

            this.avionMetier.Modifier(avionMetier);
        }

        private void SupprimerAvion(AvionMetier avionMetier)
        {
            // Assignation

            this.avionMetier.IdVehicule = this.txtIdVehicule.Text;

            // Suppression

            this.avionMetier.Supprimer(avionMetier);
        }

        #endregion

        private void EffacerChamps()
        {
            this.txtIdVehicule.Text = "";
            this.txtPoids.Text = "";
            this.txtNombrePassagers.Text="";
            this.txtNombreWagons.Text = "";
            this.txtCapaciteReservoir.Text = "";
            this.radioButtonAvion.Checked = false;
            this.radioButtonTrain.Checked = false;
            this.radioButtonAvion.Enabled = false;
            this.radioButtonTrain.Enabled = false;
            this.btnMessageSucces.Visible = false;
            this.btnMessageInfo.Visible = false;
            this.errorProvider1.Clear();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            errorProvider1.Clear();

            if (txtPoids.Text == string.Empty)
            {
                errorProvider1.SetError(txtPoids, "veuillez remplir ce champ");
                champVide = true;
            }
            if (txtNombrePassagers.Text == string.Empty)
            {
                errorProvider1.SetError(txtNombrePassagers, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonAvion.Checked == false &&radioButtonTrain.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Cochez un type de véhicule";
            }
            if (txtNombreWagons.Text == string.Empty && radioButtonTrain.Checked == true)
            {
                errorProvider1.SetError(txtNombreWagons, "veuillez remplir ce champ");
                champVide = true;
            }
            if (txtCapaciteReservoir.Text == string.Empty && radioButtonAvion.Checked == true)
            {
                errorProvider1.SetError(txtCapaciteReservoir, "veuillez remplir ce champ");
                champVide = true;
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Veuillez remplir le(s) champ(s) requis";
            }
            else if(radioButtonTrain.Checked == true)
            {
                try
                {
                    this.AjouterTrain(trainMetier);
                    this.ActualiserDataGrid();
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Ajout effectué avec succès ";
                    this.btnMessageSucces.Visible = true;
                    
                }
                catch(Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de l'ajout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (radioButtonAvion.Checked == true)
            {
                try
                {
                    this.AjouterAvion(avionMetier);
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
            errorProvider1.Clear();

            if (txtPoids.Text == string.Empty)
            {
                errorProvider1.SetError(txtPoids, "veuillez remplir ce champ");
                champVide = true;
            }
            if (txtNombrePassagers.Text == string.Empty)
            {
                errorProvider1.SetError(txtNombrePassagers, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonAvion.Checked == false && radioButtonTrain.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Cochez un type de véhicule";
            }
            if (txtNombreWagons.Text == string.Empty && radioButtonTrain.Checked == true)
            {
                errorProvider1.SetError(txtNombreWagons, "veuillez remplir ce champ");
                champVide = true;
            }
            if (txtCapaciteReservoir.Text == string.Empty && radioButtonAvion.Checked == true)
            {
                errorProvider1.SetError(txtCapaciteReservoir, "veuillez remplir ce champ");
                champVide = true;
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else if (radioButtonTrain.Checked == true)
            {
                try
                {
                    this.ModifierTrain(trainMetier);
                    this.EffacerChamps();
                    this.btnMessageSucces.Text = "Modification effectuée avec succès";
                    this.btnMessageSucces.Visible = true;
                    this.btnMessageInfo.Visible = false;
                    this.ActualiserDataGrid();
                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de la modification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (radioButtonAvion.Checked == true)
            {
                try
                {
                    this.ModifierAvion(avionMetier);
                    this.EffacerChamps();
                    this.btnMessageSucces.Text = "Modification effectuée avec succès";
                    this.btnMessageSucces.Visible = true;
                    this.btnMessageInfo.Visible = false;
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

            if (txtIdVehicule.Text == string.Empty)
            {
                errorProvider1.SetError(txtIdVehicule, "veuillez remplir ce champ");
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
                    this.SupprimerTrain(trainMetier);
                    this.SupprimerAvion(avionMetier);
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();
        }

        private void metroGridListeVehicule_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtIdVehicule.Enabled = true;
            this.txtPoids.Enabled = true;
            this.txtNombrePassagers.Enabled = true;
            this.radioButtonTrain.Enabled = true;
            this.radioButtonAvion.Enabled = true;
            int index;
            index = e.RowIndex;
            DataGridViewRow selectedRow;
            try
            {
                selectedRow = metroGridListeVehicule.Rows[index];
                this.txtIdVehicule.Text = selectedRow.Cells[0].Value.ToString();
                this.txtPoids.Text = selectedRow.Cells[1].Value.ToString();
                this.txtNombrePassagers.Text = selectedRow.Cells[2].Value.ToString();
            }
            catch
            {
                this.EffacerChamps();
            }
        }

        private void txtPoids_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (int)Keys.Enter)
            {
                this.txtNombrePassagers.Focus();
            }
        }
    }
}
