namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Ball = new PictureBox();
            Player = new PictureBox();
            lblScore = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            Bomb = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Ball).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bomb).BeginInit();
            SuspendLayout();
            // 
            // Ball
            // 
            Ball.BackColor = Color.Transparent;
            Ball.Image = (Image)resources.GetObject("Ball.Image");
            Ball.Location = new Point(388, -50);
            Ball.Name = "Ball";
            Ball.Size = new Size(50, 50);
            Ball.SizeMode = PictureBoxSizeMode.StretchImage;
            Ball.TabIndex = 0;
            Ball.TabStop = false;
            // 
            // Player
            // 
            Player.BackColor = Color.Transparent;
            Player.Image = (Image)resources.GetObject("Player.Image");
            Player.Location = new Point(480, 650);
            Player.Name = "Player";
            Player.Size = new Size(100, 100);
            Player.SizeMode = PictureBoxSizeMode.StretchImage;
            Player.TabIndex = 1;
            Player.TabStop = false;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(20, 20);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(146, 46);
            lblScore.TabIndex = 2;
            lblScore.Text = "Score: 0";
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // Bomb
            // 
            Bomb.BackColor = Color.Transparent;
            Bomb.Image = (Image)resources.GetObject("Bomb.Image");
            Bomb.Location = new Point(247, -100);
            Bomb.Name = "Bomb";
            Bomb.Size = new Size(45, 45);
            Bomb.SizeMode = PictureBoxSizeMode.StretchImage;
            Bomb.TabIndex = 3;
            Bomb.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch; // Phủ kín màn hình
            ClientSize = new Size(1052, 791);
            Controls.Add(Bomb);
            Controls.Add(lblScore);
            Controls.Add(Player);
            Controls.Add(Ball);
            DoubleBuffered = true; // Chống nháy hình
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "The Ball Game";
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)Ball).EndInit();
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bomb).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Ball;
        private PictureBox Player;
        private Label lblScore;
        private System.Windows.Forms.Timer gameTimer;
        private PictureBox Bomb;
    }
}