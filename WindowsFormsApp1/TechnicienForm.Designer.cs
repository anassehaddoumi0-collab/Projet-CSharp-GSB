namespace WindowsFormsApp1
{
    partial class TechnicienForm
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
            this.buttonajoutermateriel = new System.Windows.Forms.Button();
            this.textBoxtypetechnicien = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxnomMattechni = new System.Windows.Forms.TextBox();
            this.Mail = new System.Windows.Forms.Label();
            this.textBoxdescriptiontechnicien = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxconsultermat = new System.Windows.Forms.ComboBox();
            this.comboBoxsuppmateriel = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonconsultermateriel = new System.Windows.Forms.Button();
            this.buttonsupprimermateriel = new System.Windows.Forms.Button();
            this.listBoxconsultermateriel = new System.Windows.Forms.ListBox();
            this.listBoxincidentaffiche = new System.Windows.Forms.ListBox();
            this.buttonconsulterincident = new System.Windows.Forms.Button();
            this.comboBoxconsulterincident = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxmodifierincident = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxetattechnicien = new System.Windows.Forms.TextBox();
            this.buttonmodifieretat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonajoutermateriel
            // 
            this.buttonajoutermateriel.Location = new System.Drawing.Point(8, 210);
            this.buttonajoutermateriel.Name = "buttonajoutermateriel";
            this.buttonajoutermateriel.Size = new System.Drawing.Size(167, 23);
            this.buttonajoutermateriel.TabIndex = 28;
            this.buttonajoutermateriel.Text = "ajouter";
            this.buttonajoutermateriel.UseVisualStyleBackColor = true;
            this.buttonajoutermateriel.Click += new System.EventHandler(this.buttonajoutermateriel_Click);
            // 
            // textBoxtypetechnicien
            // 
            this.textBoxtypetechnicien.Location = new System.Drawing.Point(85, 64);
            this.textBoxtypetechnicien.Name = "textBoxtypetechnicien";
            this.textBoxtypetechnicien.Size = new System.Drawing.Size(100, 22);
            this.textBoxtypetechnicien.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 26;
            this.label1.Text = "type";
            // 
            // textBoxnomMattechni
            // 
            this.textBoxnomMattechni.Location = new System.Drawing.Point(126, 9);
            this.textBoxnomMattechni.Name = "textBoxnomMattechni";
            this.textBoxnomMattechni.Size = new System.Drawing.Size(100, 22);
            this.textBoxnomMattechni.TabIndex = 25;
            // 
            // Mail
            // 
            this.Mail.AutoSize = true;
            this.Mail.Location = new System.Drawing.Point(27, 15);
            this.Mail.Name = "Mail";
            this.Mail.Size = new System.Drawing.Size(84, 16);
            this.Mail.TabIndex = 24;
            this.Mail.Text = "nom materiel";
            // 
            // textBoxdescriptiontechnicien
            // 
            this.textBoxdescriptiontechnicien.Location = new System.Drawing.Point(126, 107);
            this.textBoxdescriptiontechnicien.Name = "textBoxdescriptiontechnicien";
            this.textBoxdescriptiontechnicien.Size = new System.Drawing.Size(100, 22);
            this.textBoxdescriptiontechnicien.TabIndex = 30;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 16);
            this.label2.TabIndex = 29;
            this.label2.Text = "description";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(55, 160);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 31;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 16);
            this.label3.TabIndex = 32;
            this.label3.Text = "date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(332, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 33;
            this.label4.Text = " materiel";
            // 
            // comboBoxconsultermat
            // 
            this.comboBoxconsultermat.FormattingEnabled = true;
            this.comboBoxconsultermat.Location = new System.Drawing.Point(426, 27);
            this.comboBoxconsultermat.Name = "comboBoxconsultermat";
            this.comboBoxconsultermat.Size = new System.Drawing.Size(121, 24);
            this.comboBoxconsultermat.TabIndex = 34;
            // 
            // comboBoxsuppmateriel
            // 
            this.comboBoxsuppmateriel.FormattingEnabled = true;
            this.comboBoxsuppmateriel.Location = new System.Drawing.Point(770, 35);
            this.comboBoxsuppmateriel.Name = "comboBoxsuppmateriel";
            this.comboBoxsuppmateriel.Size = new System.Drawing.Size(121, 24);
            this.comboBoxsuppmateriel.TabIndex = 36;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(676, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 16);
            this.label5.TabIndex = 35;
            this.label5.Text = " materiel";
            // 
            // buttonconsultermateriel
            // 
            this.buttonconsultermateriel.Location = new System.Drawing.Point(380, 90);
            this.buttonconsultermateriel.Name = "buttonconsultermateriel";
            this.buttonconsultermateriel.Size = new System.Drawing.Size(167, 23);
            this.buttonconsultermateriel.TabIndex = 37;
            this.buttonconsultermateriel.Text = "consulter";
            this.buttonconsultermateriel.UseVisualStyleBackColor = true;
            this.buttonconsultermateriel.Click += new System.EventHandler(this.buttonconsultermateriel_Click);
            // 
            // buttonsupprimermateriel
            // 
            this.buttonsupprimermateriel.Location = new System.Drawing.Point(724, 100);
            this.buttonsupprimermateriel.Name = "buttonsupprimermateriel";
            this.buttonsupprimermateriel.Size = new System.Drawing.Size(167, 23);
            this.buttonsupprimermateriel.TabIndex = 38;
            this.buttonsupprimermateriel.Text = "supprimer";
            this.buttonsupprimermateriel.UseVisualStyleBackColor = true;
            this.buttonsupprimermateriel.Click += new System.EventHandler(this.buttonsupprimermateriel_Click);
            // 
            // listBoxconsultermateriel
            // 
            this.listBoxconsultermateriel.FormattingEnabled = true;
            this.listBoxconsultermateriel.ItemHeight = 16;
            this.listBoxconsultermateriel.Location = new System.Drawing.Point(380, 141);
            this.listBoxconsultermateriel.Name = "listBoxconsultermateriel";
            this.listBoxconsultermateriel.Size = new System.Drawing.Size(171, 116);
            this.listBoxconsultermateriel.TabIndex = 39;
            // 
            // listBoxincidentaffiche
            // 
            this.listBoxincidentaffiche.FormattingEnabled = true;
            this.listBoxincidentaffiche.ItemHeight = 16;
            this.listBoxincidentaffiche.Location = new System.Drawing.Point(85, 462);
            this.listBoxincidentaffiche.Name = "listBoxincidentaffiche";
            this.listBoxincidentaffiche.Size = new System.Drawing.Size(171, 116);
            this.listBoxincidentaffiche.TabIndex = 43;
            // 
            // buttonconsulterincident
            // 
            this.buttonconsulterincident.Location = new System.Drawing.Point(85, 414);
            this.buttonconsulterincident.Name = "buttonconsulterincident";
            this.buttonconsulterincident.Size = new System.Drawing.Size(167, 23);
            this.buttonconsulterincident.TabIndex = 42;
            this.buttonconsulterincident.Text = "consulter";
            this.buttonconsulterincident.UseVisualStyleBackColor = true;
            this.buttonconsulterincident.Click += new System.EventHandler(this.buttonconsulterincident_Click);
            // 
            // comboBoxconsulterincident
            // 
            this.comboBoxconsulterincident.FormattingEnabled = true;
            this.comboBoxconsulterincident.Location = new System.Drawing.Point(131, 351);
            this.comboBoxconsulterincident.Name = "comboBoxconsulterincident";
            this.comboBoxconsulterincident.Size = new System.Drawing.Size(121, 24);
            this.comboBoxconsulterincident.TabIndex = 41;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(37, 351);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 40;
            this.label6.Text = "incidents";
            // 
            // comboBoxmodifierincident
            // 
            this.comboBoxmodifierincident.FormattingEnabled = true;
            this.comboBoxmodifierincident.Location = new System.Drawing.Point(586, 351);
            this.comboBoxmodifierincident.Name = "comboBoxmodifierincident";
            this.comboBoxmodifierincident.Size = new System.Drawing.Size(121, 24);
            this.comboBoxmodifierincident.TabIndex = 45;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(491, 359);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 16);
            this.label7.TabIndex = 44;
            this.label7.Text = "incidents";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(502, 414);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 16);
            this.label8.TabIndex = 46;
            this.label8.Text = "état :";
            // 
            // textBoxetattechnicien
            // 
            this.textBoxetattechnicien.Location = new System.Drawing.Point(586, 411);
            this.textBoxetattechnicien.Name = "textBoxetattechnicien";
            this.textBoxetattechnicien.Size = new System.Drawing.Size(100, 22);
            this.textBoxetattechnicien.TabIndex = 47;
            // 
            // buttonmodifieretat
            // 
            this.buttonmodifieretat.Location = new System.Drawing.Point(494, 478);
            this.buttonmodifieretat.Name = "buttonmodifieretat";
            this.buttonmodifieretat.Size = new System.Drawing.Size(167, 23);
            this.buttonmodifieretat.TabIndex = 48;
            this.buttonmodifieretat.Text = "modifier etat";
            this.buttonmodifieretat.UseVisualStyleBackColor = true;
            this.buttonmodifieretat.Click += new System.EventHandler(this.buttonmodifieretat_Click);
            // 
            // TechnicienForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 608);
            this.Controls.Add(this.buttonmodifieretat);
            this.Controls.Add(this.textBoxetattechnicien);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.comboBoxmodifierincident);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.listBoxincidentaffiche);
            this.Controls.Add(this.buttonconsulterincident);
            this.Controls.Add(this.comboBoxconsulterincident);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.listBoxconsultermateriel);
            this.Controls.Add(this.buttonsupprimermateriel);
            this.Controls.Add(this.buttonconsultermateriel);
            this.Controls.Add(this.comboBoxsuppmateriel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBoxconsultermat);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.textBoxdescriptiontechnicien);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonajoutermateriel);
            this.Controls.Add(this.textBoxtypetechnicien);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxnomMattechni);
            this.Controls.Add(this.Mail);
            this.Name = "TechnicienForm";
            this.Text = "TechnicienForm";
            this.Load += new System.EventHandler(this.TechnicienForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonajoutermateriel;
        private System.Windows.Forms.TextBox textBoxtypetechnicien;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxnomMattechni;
        private System.Windows.Forms.Label Mail;
        private System.Windows.Forms.TextBox textBoxdescriptiontechnicien;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxconsultermat;
        private System.Windows.Forms.ComboBox comboBoxsuppmateriel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonconsultermateriel;
        private System.Windows.Forms.Button buttonsupprimermateriel;
        private System.Windows.Forms.ListBox listBoxconsultermateriel;
        private System.Windows.Forms.ListBox listBoxincidentaffiche;
        private System.Windows.Forms.Button buttonconsulterincident;
        private System.Windows.Forms.ComboBox comboBoxconsulterincident;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBoxmodifierincident;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxetattechnicien;
        private System.Windows.Forms.Button buttonmodifieretat;
    }
}