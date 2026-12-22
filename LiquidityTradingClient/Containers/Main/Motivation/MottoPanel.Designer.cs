namespace LiquidityTradingClient.Containers.Motivation
{
    partial class MottoPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBoxMotto = new PictureBox();
            timerSlide = new System.Windows.Forms.Timer(components);
            buttonPrev = new Button();
            buttonPlay = new Button();
            buttonNext = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMotto).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxMotto
            // 
            pictureBoxMotto.Dock = DockStyle.Fill;
            pictureBoxMotto.Location = new Point(0, 0);
            pictureBoxMotto.Name = "pictureBoxMotto";
            pictureBoxMotto.Size = new Size(835, 479);
            pictureBoxMotto.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxMotto.TabIndex = 0;
            pictureBoxMotto.TabStop = false;
            // 
            // timerSlide
            // 
            timerSlide.Enabled = true;
            timerSlide.Interval = 2000;
            timerSlide.Tick += timerSlide_Tick;
            // 
            // buttonPrev
            // 
            buttonPrev.Location = new Point(8, 8);
            buttonPrev.Name = "buttonPrev";
            buttonPrev.Size = new Size(50, 40);
            buttonPrev.TabIndex = 1;
            buttonPrev.Text = "<";
            buttonPrev.UseVisualStyleBackColor = true;
            buttonPrev.Click += buttonPrev_Click;
            // 
            // buttonPlay
            // 
            buttonPlay.Location = new Point(64, 8);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(50, 40);
            buttonPlay.TabIndex = 2;
            buttonPlay.Text = "◼";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(120, 8);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(50, 40);
            buttonNext.TabIndex = 3;
            buttonNext.Text = ">";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // MottoPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonNext);
            Controls.Add(buttonPlay);
            Controls.Add(buttonPrev);
            Controls.Add(pictureBoxMotto);
            Name = "MottoPanel";
            Size = new Size(835, 479);
            Load += MottoPanel_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxMotto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxMotto;
        private System.Windows.Forms.Timer timerSlide;
        private Button buttonPrev;
        private Button buttonPlay;
        private Button buttonNext;
    }
}
