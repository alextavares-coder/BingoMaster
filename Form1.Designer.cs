namespace BingoMaster
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNumeroGrande = new Label();
            btnSortear = new Button();
            btnReiniciar = new Button();
            lstHistorico = new ListBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblNumeroGrande
            // 
            lblNumeroGrande.AutoSize = true;
            lblNumeroGrande.Font = new Font("Segoe UI", 72F, FontStyle.Bold);
            lblNumeroGrande.Location = new Point(209, 14);
            lblNumeroGrande.Name = "lblNumeroGrande";
            lblNumeroGrande.Size = new Size(246, 191);
            lblNumeroGrande.TabIndex = 0;
            lblNumeroGrande.Text = "00\r\n";
            // 
            // btnSortear
            // 
            btnSortear.Location = new Point(56, 254);
            btnSortear.Name = "btnSortear";
            btnSortear.Size = new Size(218, 34);
            btnSortear.TabIndex = 1;
            btnSortear.Text = "SORTEAR PRÓXIMO";
            btnSortear.UseVisualStyleBackColor = true;
            btnSortear.Click += btnSortear_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(390, 254);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(218, 34);
            btnReiniciar.TabIndex = 2;
            btnReiniciar.Text = "Reiniciar Jogo";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // lstHistorico
            // 
            lstHistorico.FormattingEnabled = true;
            lstHistorico.Location = new Point(56, 441);
            lstHistorico.Name = "lstHistorico";
            lstHistorico.Size = new Size(552, 129);
            lstHistorico.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(230, 354);
            label2.Name = "label2";
            label2.Size = new Size(174, 25);
            label2.TabIndex = 4;
            label2.Text = "Histórico de Sorteio:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 606);
            Controls.Add(label2);
            Controls.Add(lstHistorico);
            Controls.Add(btnReiniciar);
            Controls.Add(btnSortear);
            Controls.Add(lblNumeroGrande);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumeroGrande;
        private Button btnSortear;
        private Button btnReiniciar;
        private ListBox lstHistorico;
        private Label label2;
    }
}
