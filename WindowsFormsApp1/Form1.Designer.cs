namespace WindowsFormsApp1
{
    partial class Form1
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
            this.Mail = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1seconnecter = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxMailconn = new System.Windows.Forms.TextBox();
            this.textBoxMdpconn = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Mail
            // 
            this.Mail.AutoSize = true;
            this.Mail.Location = new System.Drawing.Point(34, 19);
            this.Mail.Name = "Mail";
            this.Mail.Size = new System.Drawing.Size(32, 16);
            this.Mail.TabIndex = 0;
            this.Mail.Text = "Mail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(325, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = " Mot de passe";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(316, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 3;
            // 
            // button1seconnecter
            // 
            this.button1seconnecter.Location = new System.Drawing.Point(64, 174);
            this.button1seconnecter.Name = "button1seconnecter";
            this.button1seconnecter.Size = new System.Drawing.Size(167, 23);
            this.button1seconnecter.TabIndex = 4;
            this.button1seconnecter.Text = "Se connecter";
            this.button1seconnecter.UseVisualStyleBackColor = true;
            this.button1seconnecter.Click += new System.EventHandler(this.button1seconnecter_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(316, 174);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 16);
            this.label6.TabIndex = 10;
            // 
            // textBoxMailconn
            // 
            this.textBoxMailconn.Location = new System.Drawing.Point(93, 12);
            this.textBoxMailconn.Name = "textBoxMailconn";
            this.textBoxMailconn.Size = new System.Drawing.Size(100, 22);
            this.textBoxMailconn.TabIndex = 19;
            // 
            // textBoxMdpconn
            // 
            this.textBoxMdpconn.Location = new System.Drawing.Point(144, 71);
            this.textBoxMdpconn.Name = "textBoxMdpconn";
            this.textBoxMdpconn.Size = new System.Drawing.Size(100, 22);
            this.textBoxMdpconn.TabIndex = 20;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 583);
            this.Controls.Add(this.textBoxMdpconn);
            this.Controls.Add(this.textBoxMailconn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button1seconnecter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Mail);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Mail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1seconnecter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxMailconn;
        private System.Windows.Forms.TextBox textBoxMdpconn;
    }
}

