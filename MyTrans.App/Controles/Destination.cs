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
    public partial class Destination : MetroUserControl
    {
        private DestinationDepartMetier destinationDepartMetier = new DestinationDepartMetier();
        private DestinationArriveeMetier destinationArriveeMetier = new DestinationArriveeMetier();
        public Destination()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void ActualiserDataGrid()
        {
            BindingSource Bindingsource1 = new BindingSource();
            Bindingsource1.DataSource = destinationDepartMetier.ChampsDeGrid();
            this.metroGridListeDestination.DataSource = Bindingsource1;
            this.metroGridListeDestination.Refresh();
            this.bindingNavigatorDestination.BindingSource = Bindingsource1;
        }

        private void GridViewCellSize()
        {
            this.metroGridListeDestination.Columns[0].Width = 235;
            this.metroGridListeDestination.Columns[1].Width = 232;
        }

        private void Destination_Load(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();
            this.GridViewCellSize();

            this.txtLibelleDestination.Enabled = false;
        }

        private void txtIdDestination_MouseEnter(object sender, EventArgs e)
        {
            if (txtIdDestination.Text.Length == 0)
            {
                ToolTip myTooltip;
                myTooltip = new ToolTip();
                myTooltip.SetToolTip(txtIdDestination, "Cliquez sur le bouton nouveau pour générer un ID");
            }
        }
        private void EffacerChamps()
        {
            this.txtIdDestination.Text = "";
            this.txtLibelleDestination.Text = "";
            this.radioButtonDestinationDepart.Checked = false;
            this.radioButtonDestinationArrivee.Checked = false;
            this.radioButtonDestinationDepart.Enabled = false;
            this.radioButtonDestinationArrivee.Enabled = false;
            this.btnMessageSucces.Visible = false;
            this.btnMessageInfo.Visible = false;
            this.errorProvider1.Clear();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            this.txtIdDestination.Text = this.destinationDepartMetier.Nouveau();

            this.txtLibelleDestination.Enabled = true;
            this.radioButtonDestinationDepart.Enabled = true;
            this.radioButtonDestinationArrivee.Enabled = true;

            this.txtLibelleDestination.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.EffacerChamps();
            this.ActualiserDataGrid();

            this.txtIdDestination.Enabled = false;
            this.txtLibelleDestination.Enabled = false;
        }

        #region Mapping couche metier et couche UI.

        /// <summary>
        /// Les Méthodes permettant de faire la liaison entre la couche UI et la couche metier.
        /// Ils ont en paramètre un objet du type DestinationDepartMetier ou DestinationArriveeMetier.
        /// </summary>
        /// <param name="destinationDepartrMetier"></param>
        /// <param name="destinationArriveeMetier"></param>

        // Destination de départ

        private void AjouterDestinationDepart(DestinationDepartMetier destinationDepartMetier)
        {
            // Assignation

            this.destinationDepartMetier.IdDestination = this.txtIdDestination.Text.ToString();
            this.destinationDepartMetier.LibelleDestination = this.txtLibelleDestination.Text.ToString();
            

            // Ajout

            this.destinationDepartMetier.Ajouter(destinationDepartMetier);

        }
        private void ModifierDestinationDepart(DestinationDepartMetier destinationDepartMetier)
        {
            // Assignation

            this.destinationDepartMetier.IdDestination = this.txtIdDestination.Text.ToString();
            this.destinationDepartMetier.LibelleDestination = this.txtLibelleDestination.Text.ToString();

            // Modification

            this.destinationDepartMetier.Modifier(destinationDepartMetier);
        }

        private void SupprimerDestinationDepart(DestinationDepartMetier destinationDepartMetier)
        {
            // Assignation

            this.destinationDepartMetier.IdDestination = this.txtIdDestination.Text.ToString();

            // Suppression

            this.destinationDepartMetier.Supprimer(destinationDepartMetier);
        }

        // Destination d'arrivée.

        private void AjouterDestinationArrivee(DestinationArriveeMetier destinationArriveeMetier)
        {
            // Assignation

            this.destinationArriveeMetier.IdDestination = this.txtIdDestination.Text.ToString();
            this.destinationArriveeMetier.LibelleDestination = this.txtLibelleDestination.Text.ToString();

            // Ajout

            this.destinationArriveeMetier.Ajouter(destinationArriveeMetier);
        }

        private void ModifierDestinationArrivee(DestinationArriveeMetier destinationArriveeMetier)
        {
            // Assignation

            this.destinationArriveeMetier.IdDestination = this.txtIdDestination.Text.ToString();
            this.destinationArriveeMetier.LibelleDestination = this.txtLibelleDestination.Text.ToString();

            // Modification

            this.destinationArriveeMetier.Modifier(destinationArriveeMetier);
        }

        private void SupprimerDestinationArrivee(DestinationArriveeMetier destinationArriveeMetier)
        {
            // Assignation

            this.destinationArriveeMetier.IdDestination = this.txtIdDestination.Text.ToString();

            // Suppression

            this.destinationArriveeMetier.Supprimer(destinationArriveeMetier);
        }

        #endregion

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.txtLibelleDestination.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtLibelleDestination, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonDestinationDepart.Checked == false && radioButtonDestinationArrivee.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Cochez un type de destination";
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else if (radioButtonDestinationDepart.Checked == true)
            {
                try
                {
                    this.AjouterDestinationDepart(destinationDepartMetier);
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
            else if (radioButtonDestinationArrivee.Checked == true)
            {
                try
                {
                    this.AjouterDestinationArrivee(destinationArriveeMetier);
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

            if (this.txtLibelleDestination.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtLibelleDestination, "veuillez remplir ce champ");
                champVide = true;
            }
            if (radioButtonDestinationDepart.Checked == false && radioButtonDestinationArrivee.Checked == false)
            {
                this.btnMessageSucces.Visible = false;
                this.btnMessageInfo.Visible = true;
                this.btnMessageInfo.Text = "Cochez un type de destination";
            }
            if (champVide)
            {
                this.btnMessageInfo.Visible = true;
                this.btnMessageSucces.Visible = false;
            }
            else if (radioButtonDestinationDepart.Checked == true)
            {
                try
                {
                    this.ModifierDestinationDepart(destinationDepartMetier);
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
            else if (radioButtonDestinationArrivee.Checked == true)
            {
                try
                {
                    this.ModifierDestinationArrivee(destinationArriveeMetier);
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
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            errorProvider1.Clear();

            if (txtIdDestination.Text == string.Empty)
            {
                errorProvider1.SetError(txtIdDestination, "veuillez compléter ce champ");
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
                    this.SupprimerDestinationDepart(destinationDepartMetier);
                    this.SupprimerDestinationArrivee(destinationArriveeMetier);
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

        private void metroGridListeDestination_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtIdDestination.Enabled = true;
            this.txtLibelleDestination.Enabled = true;
            this.radioButtonDestinationDepart.Enabled = true;
            this.radioButtonDestinationArrivee.Enabled = true;
            int index;
            index = e.RowIndex;
            DataGridViewRow selectedRow;
            try
            {
                selectedRow = metroGridListeDestination.Rows[index];
                this.txtIdDestination.Text = selectedRow.Cells[0].Value.ToString();
                this.txtLibelleDestination.Text = selectedRow.Cells[1].Value.ToString();
            }
            catch
            {
                this.EffacerChamps();
            }
        }
    }
}
