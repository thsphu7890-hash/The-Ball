using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Điều khiển di chuyển
        bool goLeft, goRight;
        int playerSpeed = 20;
        int ballSpeed = 8;
        int bombSpeed = 10;
        int score = 0;
        int scoreTarget = 30;
        int level = 1;

        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();

            // 1. Tối ưu hiển thị
            this.KeyPreview = true;
            this.DoubleBuffered = true; // Chống nháy hình khi có background

            // 2. Xóa viền trắng/caro bằng cách gán Parent
            // Lưu ý: Phải dùng ảnh .PNG đã tách nền chuẩn
            InitObject(Ball);
            InitObject(Bomb);
            InitObject(Player);
            InitObject(lblScore);

            ResetBall();
            ResetBomb();
            UpdateScoreDisplay();
        }

        private void InitObject(Control c)
        {
            c.Parent = this;
            c.BackColor = Color.Transparent;
            c.BringToFront(); // Đảm bảo vật thể hiện lên trên Background
        }

        // Bắt phím hệ thống giúp di chuyển cực mượt
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left) { goLeft = true; return true; }
            if (keyData == Keys.Right) { goRight = true; return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) goLeft = false;
            if (e.KeyCode == Keys.Right) goRight = false;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Di chuyển người chơi
            if (goLeft && Player.Left > 0) Player.Left -= playerSpeed;
            if (goRight && Player.Right < this.ClientSize.Width) Player.Left += playerSpeed;

            // Vật phẩm rơi
            Ball.Top += ballSpeed;
            Bomb.Top += bombSpeed;

            // Xử lý va chạm
            if (Player.Bounds.IntersectsWith(Ball.Bounds))
            {
                score++;
                ResetBall();
                if (score >= scoreTarget) WinLevel();
                else
                {
                    UpdateScoreDisplay();
                    if (score % 5 == 0) ballSpeed++;
                }
            }

            if (Player.Bounds.IntersectsWith(Bomb.Bounds)) GameOver("BÙM! Bạn trúng bom rồi!");
            if (Ball.Top > this.ClientSize.Height) GameOver("Để rơi bóng rồi!");
            if (Bomb.Top > this.ClientSize.Height) ResetBomb();
        }

        private void UpdateScoreDisplay()
        {
            lblScore.Text = $"Score: {score}/{scoreTarget} (Lvl: {level})";
            lblScore.ForeColor = Color.White; // Để nổi bật trên background
        }

        private void ResetBall()
        {
            Ball.Top = -Ball.Height - rand.Next(10, 100);
            Ball.Left = rand.Next(10, this.ClientSize.Width - Ball.Width - 10);
        }

        private void ResetBomb()
        {
            Bomb.Top = -Bomb.Height - rand.Next(200, 500);
            Bomb.Left = rand.Next(10, this.ClientSize.Width - Bomb.Width - 10);
        }

        private void WinLevel()
        {
            gameTimer.Stop();
            goLeft = false; goRight = false; // Reset trạng thái phím

            MessageBox.Show($"Chúc mừng! Level {level} hoàn tất!");

            level++; score = 0; scoreTarget += 20; ballSpeed += 2;
            UpdateScoreDisplay();
            ResetBall(); ResetBomb();

            gameTimer.Start();
            this.Focus(); // Lấy lại tiêu điểm bàn phím
        }

        private void GameOver(string msg)
        {
            gameTimer.Stop();
            goLeft = false; goRight = false; // Reset trạng thái phím

            MessageBox.Show(msg + $"\nLevel đạt được: {level}");

            score = 0; level = 1; scoreTarget = 30; ballSpeed = 8;
            UpdateScoreDisplay();
            ResetBall(); ResetBomb();

            gameTimer.Start();
            this.Focus(); // Lấy lại tiêu điểm bàn phím
        }
    }
}