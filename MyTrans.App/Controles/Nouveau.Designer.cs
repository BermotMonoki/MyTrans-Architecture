namespace MyTrans.App.Fomulaires
{
    partial class Nouveau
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
            this.btnNouveauVehicule = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnNouveauVehicule
            // 
            this.btnNouveauVehicule.FlatAppearance.BorderSize = 0;
            this.btnNouveauVehicule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveauVehicule.Image = global::MyTrans.App.Properties.Resources.Food_Truck_96px;
            this.btnNouveauVehicule.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnNouveauVehicule.Location = new System.Drawing.Point(44, 41);
            this.btnNouveauVehicule.Name = "btnNouveauVehicule";
            this.btnNouveauVehicule.Size = new System.Drawing.Size(125, 113);
            this.btnNouveauVehicule.TabIndex = 3;
            this.btnNouveauVehicule.Text = "Vehicule";
            this.btnNouveauVehicule.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnNouveauVehicule.UseVisualStyleBackColor = true;
            // 
            // Nouveau
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnNouveauVehicule);
            this.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Nouveau";
            this.Size = new System.Drawing.Size(935, 525);
            this.Style = MetroFramework.MetroColorStyle.Blue;
            this.Load += new System.EventHandler(this.Nouveau_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNouveauVehicule;
    }
}
