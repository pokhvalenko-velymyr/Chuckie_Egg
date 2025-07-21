namespace ChuckieEgg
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
            components = new System.ComponentModel.Container();
            TimerHry = new System.Windows.Forms.Timer(components);
            label1Hra = new Label();
            LabelBodyHra = new Label();
            LabelJmenoHra = new Label();
            label2Hra = new Label();
            LabelLevelHra = new Label();
            label3Hra = new Label();
            LabelBonusHra = new Label();
            label4Hra = new Label();
            LabelTimeHra = new Label();
            groupBoxHra = new GroupBox();
            label4 = new Label();
            labelVejce = new Label();
            labelZivoty = new Label();
            label1 = new Label();
            groupBoxMenu = new GroupBox();
            label2 = new Label();
            textBoxJmeno = new TextBox();
            labelScores = new Label();
            richTextBoxScores = new RichTextBox();
            LabelMenu = new Label();
            buttonZacitHru = new Button();
            groupBoxVyhra = new GroupBox();
            buttonVratNaMenu = new Button();
            buttonZapisBodyAVrat = new Button();
            label3 = new Label();
            timerCekani = new System.Windows.Forms.Timer(components);
            groupBoxHra.SuspendLayout();
            groupBoxMenu.SuspendLayout();
            groupBoxVyhra.SuspendLayout();
            SuspendLayout();
            // 
            // TimerHry
            // 
            TimerHry.Tick += TimerHry_Tick;
            // 
            // label1Hra
            // 
            label1Hra.Anchor = AnchorStyles.Top;
            label1Hra.AutoSize = true;
            label1Hra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            label1Hra.ForeColor = Color.Black;
            label1Hra.Location = new Point(112, 21);
            label1Hra.Name = "label1Hra";
            label1Hra.Size = new Size(113, 37);
            label1Hra.TabIndex = 0;
            label1Hra.Text = "SCORE:";
            // 
            // LabelBodyHra
            // 
            LabelBodyHra.Anchor = AnchorStyles.Top;
            LabelBodyHra.AutoSize = true;
            LabelBodyHra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            LabelBodyHra.ForeColor = Color.Black;
            LabelBodyHra.Location = new Point(231, 21);
            LabelBodyHra.Name = "LabelBodyHra";
            LabelBodyHra.Size = new Size(137, 37);
            LabelBodyHra.TabIndex = 1;
            LabelBodyHra.Text = "000000";
            // 
            // LabelJmenoHra
            // 
            LabelJmenoHra.Anchor = AnchorStyles.Top;
            LabelJmenoHra.AutoSize = true;
            LabelJmenoHra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            LabelJmenoHra.ForeColor = Color.Black;
            LabelJmenoHra.Location = new Point(112, 58);
            LabelJmenoHra.Name = "LabelJmenoHra";
            LabelJmenoHra.Size = new Size(141, 37);
            LabelJmenoHra.TabIndex = 2;
            LabelJmenoHra.Text = "PLAYER 1";
            // 
            // label2Hra
            // 
            label2Hra.Anchor = AnchorStyles.Top;
            label2Hra.AutoSize = true;
            label2Hra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            label2Hra.ForeColor = Color.Black;
            label2Hra.Location = new Point(337, 58);
            label2Hra.Name = "label2Hra";
            label2Hra.Size = new Size(138, 37);
            label2Hra.TabIndex = 3;
            label2Hra.Text = "UROVEN";
            // 
            // LabelLevelHra
            // 
            LabelLevelHra.Anchor = AnchorStyles.Top;
            LabelLevelHra.AutoSize = true;
            LabelLevelHra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            LabelLevelHra.ForeColor = Color.Black;
            LabelLevelHra.Location = new Point(480, 58);
            LabelLevelHra.Name = "LabelLevelHra";
            LabelLevelHra.Size = new Size(49, 37);
            LabelLevelHra.TabIndex = 4;
            LabelLevelHra.Text = "01";
            // 
            // label3Hra
            // 
            label3Hra.Anchor = AnchorStyles.Top;
            label3Hra.AutoSize = true;
            label3Hra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            label3Hra.ForeColor = Color.Black;
            label3Hra.Location = new Point(659, 57);
            label3Hra.Name = "label3Hra";
            label3Hra.Size = new Size(114, 37);
            label3Hra.TabIndex = 5;
            label3Hra.Text = "BONUS";
            // 
            // LabelBonusHra
            // 
            LabelBonusHra.Anchor = AnchorStyles.Top;
            LabelBonusHra.AutoSize = true;
            LabelBonusHra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            LabelBonusHra.ForeColor = Color.Black;
            LabelBonusHra.Location = new Point(769, 57);
            LabelBonusHra.Name = "LabelBonusHra";
            LabelBonusHra.Size = new Size(97, 37);
            LabelBonusHra.TabIndex = 6;
            LabelBonusHra.Text = "0000";
            // 
            // label4Hra
            // 
            label4Hra.Anchor = AnchorStyles.Top;
            label4Hra.AutoSize = true;
            label4Hra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            label4Hra.ForeColor = Color.Black;
            label4Hra.Location = new Point(905, 57);
            label4Hra.Name = "label4Hra";
            label4Hra.Size = new Size(74, 37);
            label4Hra.TabIndex = 7;
            label4Hra.Text = "ČAS";
            // 
            // LabelTimeHra
            // 
            LabelTimeHra.Anchor = AnchorStyles.Top;
            LabelTimeHra.AutoSize = true;
            LabelTimeHra.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold);
            LabelTimeHra.ForeColor = Color.Black;
            LabelTimeHra.Location = new Point(985, 57);
            LabelTimeHra.Name = "LabelTimeHra";
            LabelTimeHra.Size = new Size(97, 37);
            LabelTimeHra.TabIndex = 8;
            LabelTimeHra.Text = "0000";
            // 
            // groupBoxHra
            // 
            groupBoxHra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxHra.Controls.Add(label4);
            groupBoxHra.Controls.Add(labelVejce);
            groupBoxHra.Controls.Add(labelZivoty);
            groupBoxHra.Controls.Add(label1);
            groupBoxHra.Controls.Add(LabelTimeHra);
            groupBoxHra.Controls.Add(label1Hra);
            groupBoxHra.Controls.Add(label4Hra);
            groupBoxHra.Controls.Add(LabelBodyHra);
            groupBoxHra.Controls.Add(LabelBonusHra);
            groupBoxHra.Controls.Add(LabelJmenoHra);
            groupBoxHra.Controls.Add(label3Hra);
            groupBoxHra.Controls.Add(label2Hra);
            groupBoxHra.Controls.Add(LabelLevelHra);
            groupBoxHra.Location = new Point(45, 2);
            groupBoxHra.Name = "groupBoxHra";
            groupBoxHra.Size = new Size(1194, 100);
            groupBoxHra.TabIndex = 9;
            groupBoxHra.TabStop = false;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(830, 20);
            label4.Name = "label4";
            label4.Size = new Size(173, 37);
            label4.TabIndex = 12;
            label4.Text = "Zbyva vejec:";
            // 
            // labelVejce
            // 
            labelVejce.Anchor = AnchorStyles.Top;
            labelVejce.AutoSize = true;
            labelVejce.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelVejce.Location = new Point(1019, 20);
            labelVejce.Name = "labelVejce";
            labelVejce.Size = new Size(49, 37);
            labelVejce.TabIndex = 11;
            labelVejce.Text = "10";
            // 
            // labelZivoty
            // 
            labelZivoty.Anchor = AnchorStyles.Top;
            labelZivoty.AutoSize = true;
            labelZivoty.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelZivoty.Location = new Point(683, 20);
            labelZivoty.Name = "labelZivoty";
            labelZivoty.Size = new Size(49, 37);
            labelZivoty.TabIndex = 10;
            labelZivoty.Text = "10";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(442, 20);
            label1.Name = "label1";
            label1.Size = new Size(233, 37);
            label1.TabIndex = 9;
            label1.Text = "POČET ŽIVOTU:";
            // 
            // groupBoxMenu
            // 
            groupBoxMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxMenu.Controls.Add(label2);
            groupBoxMenu.Controls.Add(textBoxJmeno);
            groupBoxMenu.Controls.Add(labelScores);
            groupBoxMenu.Controls.Add(richTextBoxScores);
            groupBoxMenu.Controls.Add(LabelMenu);
            groupBoxMenu.Controls.Add(buttonZacitHru);
            groupBoxMenu.Location = new Point(17, 28);
            groupBoxMenu.Name = "groupBoxMenu";
            groupBoxMenu.Size = new Size(1247, 650);
            groupBoxMenu.TabIndex = 10;
            groupBoxMenu.TabStop = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(361, 242);
            label2.Name = "label2";
            label2.Size = new Size(257, 39);
            label2.TabIndex = 13;
            label2.Text = "Uveďte sve jmeno:";
            // 
            // textBoxJmeno
            // 
            textBoxJmeno.Anchor = AnchorStyles.Top;
            textBoxJmeno.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxJmeno.Location = new Point(675, 238);
            textBoxJmeno.Name = "textBoxJmeno";
            textBoxJmeno.Size = new Size(215, 43);
            textBoxJmeno.TabIndex = 12;
            textBoxJmeno.Text = "Player 1";
            // 
            // labelScores
            // 
            labelScores.Anchor = AnchorStyles.Top;
            labelScores.AutoSize = true;
            labelScores.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScores.Location = new Point(257, 306);
            labelScores.Name = "labelScores";
            labelScores.Size = new Size(242, 39);
            labelScores.TabIndex = 11;
            labelScores.Text = "Nejlepší výsledky:";
            // 
            // richTextBoxScores
            // 
            richTextBoxScores.Anchor = AnchorStyles.Top;
            richTextBoxScores.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBoxScores.Location = new Point(216, 363);
            richTextBoxScores.Name = "richTextBoxScores";
            richTextBoxScores.Size = new Size(819, 248);
            richTextBoxScores.TabIndex = 10;
            richTextBoxScores.Text = "";
            // 
            // LabelMenu
            // 
            LabelMenu.Anchor = AnchorStyles.Top;
            LabelMenu.AutoSize = true;
            LabelMenu.Font = new Font("Tempus Sans ITC", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelMenu.ForeColor = Color.Gold;
            LabelMenu.Location = new Point(455, 39);
            LabelMenu.Name = "LabelMenu";
            LabelMenu.Size = new Size(341, 61);
            LabelMenu.TabIndex = 9;
            LabelMenu.Text = "CHUCKIE EGG";
            // 
            // buttonZacitHru
            // 
            buttonZacitHru.Anchor = AnchorStyles.Top;
            buttonZacitHru.Font = new Font("Tempus Sans ITC", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonZacitHru.Location = new Point(506, 131);
            buttonZacitHru.Name = "buttonZacitHru";
            buttonZacitHru.Size = new Size(246, 64);
            buttonZacitHru.TabIndex = 0;
            buttonZacitHru.Text = "Začni hru";
            buttonZacitHru.UseVisualStyleBackColor = true;
            buttonZacitHru.Click += buttonZacitHru_Click;
            // 
            // groupBoxVyhra
            // 
            groupBoxVyhra.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxVyhra.Controls.Add(buttonVratNaMenu);
            groupBoxVyhra.Controls.Add(buttonZapisBodyAVrat);
            groupBoxVyhra.Controls.Add(label3);
            groupBoxVyhra.Location = new Point(10, 54);
            groupBoxVyhra.Name = "groupBoxVyhra";
            groupBoxVyhra.Size = new Size(1262, 642);
            groupBoxVyhra.TabIndex = 11;
            groupBoxVyhra.TabStop = false;
            // 
            // buttonVratNaMenu
            // 
            buttonVratNaMenu.Anchor = AnchorStyles.Top;
            buttonVratNaMenu.Location = new Point(800, 172);
            buttonVratNaMenu.Name = "buttonVratNaMenu";
            buttonVratNaMenu.Size = new Size(109, 42);
            buttonVratNaMenu.TabIndex = 12;
            buttonVratNaMenu.Text = "NE";
            buttonVratNaMenu.UseVisualStyleBackColor = true;
            buttonVratNaMenu.Click += button2_Click;
            // 
            // buttonZapisBodyAVrat
            // 
            buttonZapisBodyAVrat.Anchor = AnchorStyles.Top;
            buttonZapisBodyAVrat.Location = new Point(366, 172);
            buttonZapisBodyAVrat.Name = "buttonZapisBodyAVrat";
            buttonZapisBodyAVrat.Size = new Size(109, 42);
            buttonZapisBodyAVrat.TabIndex = 11;
            buttonZapisBodyAVrat.Text = "ANO";
            buttonZapisBodyAVrat.UseVisualStyleBackColor = true;
            buttonZapisBodyAVrat.Click += button1_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Tempus Sans ITC", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Gold;
            label3.Location = new Point(300, 43);
            label3.Name = "label3";
            label3.Size = new Size(675, 61);
            label3.TabIndex = 10;
            label3.Text = "Chcete si zaznamenat své body?";
            // 
            // timerCekani
            // 
            timerCekani.Interval = 500;
            timerCekani.Tick += timerCekani_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1281, 708);
            Controls.Add(groupBoxVyhra);
            Controls.Add(groupBoxMenu);
            Controls.Add(groupBoxHra);
            DoubleBuffered = true;
            KeyPreview = true;
            Name = "Form1";
            Text = "ChuckieEgg";
            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            groupBoxHra.ResumeLayout(false);
            groupBoxHra.PerformLayout();
            groupBoxMenu.ResumeLayout(false);
            groupBoxMenu.PerformLayout();
            groupBoxVyhra.ResumeLayout(false);
            groupBoxVyhra.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer TimerHry;
        private Label label1Hra;
        private Label LabelBodyHra;
        private Label LabelJmenoHra;
        private Label label2Hra;
        private Label LabelLevelHra;
        private Label label3Hra;
        private Label LabelBonusHra;
        private Label label4Hra;
        private Label LabelTimeHra;
        private GroupBox groupBoxHra;
        private GroupBox groupBoxMenu;
        private Label LabelMenu;
        private Button buttonZacitHru;
        private System.Windows.Forms.Timer timerCekani;
        private Label labelScores;
        private RichTextBox richTextBoxScores;
        private Label labelZivoty;
        private Label label1;
        private Label label2;
        private TextBox textBoxJmeno;
        private Label labelVejce;
        private GroupBox groupBoxVyhra;
        private Label label3;
        private Button buttonVratNaMenu;
        private Button buttonZapisBodyAVrat;
        private Label label4;
    }
}
