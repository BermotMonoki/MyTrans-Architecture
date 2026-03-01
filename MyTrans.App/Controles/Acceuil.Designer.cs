namespace MyTrans.App.Controles
{
    partial class Acceuil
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
            this.btnAffichageMessageAcceuil = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnNouveauVehicule = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAffichageMessageAcceuil
            // 
            this.btnAffichageMessageAcceuil.Enabled = false;
            this.btnAffichageMessageAcceuil.FlatAppearance.BorderSize = 0;
            this.btnAffichageMessageAcceuil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAffichageMessageAcceuil.Font = new System.Drawing.Font("Comic Sans MS", 36F);
            this.btnAffichageMessageAcceuil.Image = global::MyTrans.App.Properties.Resources.Need_For_Speed_Color_96px;
            this.btnAffichageMessageAcceuil.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAffichageMessageAcceuil.Location = new System.Drawing.Point(189, 60);
            this.btnAffichageMessageAcceuil.Name = "btnAffichageMessageAcceuil";
            this.btnAffichageMessageAcceuil.Size = new System.Drawing.Size(694, 137);
            this.btnAffichageMessageAcceuil.TabIndex = 33;
            this.btnAffichageMessageAcceuil.Text = "Bienvenue dans MyTrans";
            this.btnAffichageMessageAcceuil.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAffichageMessageAcceuil.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Enabled = false;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::MyTrans.App.Properties.Resources.Location_96px;
            this.button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button2.Location = new System.Drawing.Point(667, 204);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(182, 148);
            this.button2.TabIndex = 32;
            this.button2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Enabled = false;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::MyTrans.App.Properties.Resources.Direction_96px;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(407, 204);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(182, 148);
            this.button1.TabIndex = 31;
            this.button1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnNouveauVehicule
            // 
            this.btnNouveauVehicule.BackColor = System.Drawing.Color.White;
            this.btnNouveauVehicule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNouveauVehicule.Enabled = false;
            this.btnNouveauVehicule.FlatAppearance.BorderSize = 0;
            this.btnNouveauVehicule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveauVehicule.Image = global::MyTrans.App.Properties.Resources.Airplane_96px;
            this.btnNouveauVehicule.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnNouveauVehicule.Location = new System.Drawing.Point(189, 204);
            this.btnNouveauVehicule.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnNouveauVehicule.Name = "btnNouveauVehicule";
            this.btnNouveauVehicule.Size = new System.Drawing.Size(167, 148);
            this.btnNouveauVehicule.TabIndex = 30;
            this.btnNouveauVehicule.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnNouveauVehicule.UseVisualStyleBackColor = false;
            // 
            // Acceuil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAffichageMessageAcceuil);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnNouveauVehicule);
            this.Name = "Acceuil";
            this.Size = new System.Drawing.Size(1090, 660);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAffichageMessageAcceuil;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnNouveauVehicule;
    }
}
