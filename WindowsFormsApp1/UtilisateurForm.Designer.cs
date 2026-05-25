namespace WindowsFormsApp1
{
    partial class UtilisateurForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Mail = new System.Windows.Forms.Label();
            this.textBoxtypeutili = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxdescri = new System.Windows.Forms.TextBox();
            this.buttondeclarerutilisateur = new System.Windows.Forms.Button();
            this.comboBoxincidentutilisateur = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonafficheretatutilisateur = new System.Windows.Forms.Button();
            this.label1seule = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // Mail
            // 
            this.Mail.AutoSize = true;
            this.Mail.Location = new System.Drawing.Point(62, 56);
            this.Mail.Name = "Mail";
            this.Mail.Size = new System.Drawing.Size(33, 16);
            this.Mail.TabIndex = 1;
            this.Mail.Text = "type";
            // 
            // textBoxtypeutili
            // 
            this.textBoxtypeutili.Location = new System.Drawing.Point(133, 53);
            this.textBoxtypeutili.Name = "textBoxtypeutili";
            this.textBoxtypeutili.Size = new System.Drawing.Size(100, 22);
            this.textBoxtypeutili.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(62, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 21;
            this.label1.Text = "description";
            // 
            // textBoxdescri
            // 
            this.textBoxdescri.Location = new System.Drawing.Point(173, 108);
            this.textBoxdescri.Name = "textBoxdescri";
            this.textBoxdescri.Size = new System.Drawing.Size(100, 22);
            this.textBoxdescri.TabIndex = 22;
            // 
            // buttondeclarerutilisateur
            // 
            this.buttondeclarerutilisateur.Location = new System.Drawing.Point(53, 186);
            this.buttondeclarerutilisateur.Name = "buttondeclarerutilisateur";
            this.buttondeclarerutilisateur.Size = new System.Drawing.Size(167, 23);
            this.buttondeclarerutilisateur.TabIndex = 23;
            this.buttondeclarerutilisateur.Text = "declarer";
            this.buttondeclarerutilisateur.UseVisualStyleBackColor = true;
            this.buttondeclarerutilisateur.Click += new System.EventHandler(this.buttondeclarerutilisateur_Click);
            // 
            // comboBoxincidentutilisateur
            // 
            this.comboBoxincidentutilisateur.FormattingEnabled = true;
            this.comboBoxincidentutilisateur.Location = new System.Drawing.Point(455, 24);
            this.comboBoxincidentutilisateur.Name = "comboBoxincidentutilisateur";
            this.comboBoxincidentutilisateur.Size = new System.Drawing.Size(121, 24);
            this.comboBoxincidentutilisateur.TabIndex = 24;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(380, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 16);
            this.label2.TabIndex = 25;
            this.label2.Text = "incident";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // buttonafficheretatutilisateur
            // 
            this.buttonafficheretatutilisateur.Location = new System.Drawing.Point(432, 84);
            this.buttonafficheretatutilisateur.Name = "buttonafficheretatutilisateur";
            this.buttonafficheretatutilisateur.Size = new System.Drawing.Size(167, 23);
            this.buttonafficheretatutilisateur.TabIndex = 26;
            this.buttonafficheretatutilisateur.Text = "afficher l etat";
            this.buttonafficheretatutilisateur.UseVisualStyleBackColor = true;
            this.buttonafficheretatutilisateur.Click += new System.EventHandler(this.buttonafficheretatutilisateur_Click);
            // 
            // label1seule
            // 
            this.label1seule.AutoSize = true;
            this.label1seule.Location = new System.Drawing.Point(501, 141);
            this.label1seule.Name = "label1seule";
            this.label1seule.Size = new System.Drawing.Size(25, 16);
            this.label1seule.TabIndex = 27;
            this.label1seule.Text = "......";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 28;
            this.label3.Text = "date";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(123, 149);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker2.TabIndex = 29;
            // 
            // UtilisateurForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1seule);
            this.Controls.Add(this.buttonafficheretatutilisateur);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxincidentutilisateur);
            this.Controls.Add(this.buttondeclarerutilisateur);
            this.Controls.Add(this.textBoxdescri);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxtypeutili);
            this.Controls.Add(this.Mail);
            this.Name = "UtilisateurForm";
            this.Text = "UtilisateurForm";
            this.Load += new System.EventHandler(this.UtilisateurForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Mail;
        private System.Windows.Forms.TextBox textBoxtypeutili;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxdescri;
        private System.Windows.Forms.Button buttondeclarerutilisateur;
        private System.Windows.Forms.ComboBox comboBoxincidentutilisateur;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonafficheretatutilisateur;
        private System.Windows.Forms.Label label1seule;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
    }
}