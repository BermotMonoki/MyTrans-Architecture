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
    public partial class Tarification : MetroUserControl
    {
        private TarificationMetier tarificationMetier = new TarificationMetier();
        public Tarification()
        {
            InitializeComponent();
        }

        private void Tarification_Load(object sender, EventArgs e)
        {
            ActualiserDataGrid();
            CbxVoyageFill();
            EffacerChamps();
            GridViewCellSize();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        private void ActualiserDataGrid()
        {
            BindingSource Bindingsource1 = new BindingSource();
            Bindingsource1.DataSource = tarificationMetier.Champsdegrid();
            this.metroGridListeTarification.DataSource = Bindingsource1;
            this.metroGridListeTarification.Refresh();
            this.bindingNavigatorTarification.BindingSource = Bindingsource1;
        }

        private void GridViewCellSize()
        {
            this.metroGridListeTarification.Columns[0].Width = 180;
            this.metroGridListeTarification.Columns[1].Width = 180;
        }
        private void EffacerChamps()
        {
            this.txtIdTarification.Text = "";
            this.cbxVoyage.Text = "";
            this.txtTarif.Text = "";
            this.btnMessageSucces.Visible = false;
            this.btnMessageInfo.Visible = false;
            this.errorProvider1.Clear();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            this.txtIdTarification.Text = this.tarificationMetier.Nouveau();

            this.txtIdTarification.Enabled = true;
            this.cbxVoyage.Enabled = true;
            this.txtTarif.Enabled = true;

            this.cbxVoyage.Focus();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.ActualiserDataGrid();
            this.EffacerChamps();

            this.txtIdTarification.Enabled = false;
            this.cbxVoyage.Enabled = false;
            this.txtTarif.Enabled = false;
        }

        #region Mapping couche metier et couche UI.

        /// <summary>
        /// Les Méthodes permettant de faire la liaison entre la couche UI et la couche metier.
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>


        private void Ajouter(TarificationMetier tarificationMetier)
        {
            // Assignation

            this.tarificationMetier.IdTarification = this.txtIdTarification.Text.Trim().ToString();
            this.tarificationMetier.IdVoyage = this.cbxVoyage.Text.Trim().ToString();
            this.tarificationMetier.Tarif = float.Parse(this.txtTarif.Text.Trim().ToString());


            // Ajout

            this.tarificationMetier.Ajouter(tarificationMetier);

        }
        private void Modifier(TarificationMetier tarificationMetier)
        {
            // Assignation

            this.tarificationMetier.IdTarification = this.txtIdTarification.Text.Trim().ToString();
            this.tarificationMetier.IdVoyage = this.cbxVoyage.Text.Trim().ToString();
            this.tarificationMetier.Tarif = float.Parse(this.txtTarif.Text.Trim().ToString());

            // Modification

            this.tarificationMetier.Modifier(tarificationMetier);
        }

        private void Supprimer(TarificationMetier tarificationMetier)
        {
            // Assignation

            this.tarificationMetier.IdTarification = this.txtIdTarification.Text.Trim().ToString();

            // Suppression

            this.tarificationMetier.Supprimer(tarificationMetier);
        }

        // Méthode permettant de remplir le comboBox.
        private void CbxVoyageFill()
        {
            this.cbxVoyage.DataSource = this.tarificationMetier.CbxVoyageFill().Tables["MyTrans.Voyage"];
            this.cbxVoyage.DisplayMember = "id_voyage";
        }

        #endregion

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.txtIdTarification.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtIdTarification, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxVoyage.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxVoyage, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.txtTarif.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtTarif, "veuillez remplir ce champ");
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
                    this.Ajouter(tarificationMetier);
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

            if (this.txtIdTarification.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtIdTarification, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.cbxVoyage.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.cbxVoyage, "veuillez remplir ce champ");
                champVide = true;
            }
            if (this.txtTarif.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtTarif, "veuillez remplir ce champ");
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
                    this.Modifier(tarificationMetier);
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

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            bool champVide = false;
            this.errorProvider1.Clear();

            if (this.txtIdTarification.Text == string.Empty)
            {
                this.errorProvider1.SetError(this.txtIdTarification, "veuillez remplir ce champ");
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
                    this.Supprimer(tarificationMetier);
                    this.EffacerChamps();
                    this.btnMessageInfo.Visible = false;
                    this.btnMessageSucces.Text = "Suppression effectuée avec succès ";
                    this.btnMessageSucces.Visible = true;
                    this.ActualiserDataGrid();
                }
                catch (Exception ex)
                {
                    MetroFramework.MetroMessageBox.Show(this, ex.Message, "Echec de l'ajout", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
