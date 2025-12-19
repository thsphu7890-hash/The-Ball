namespace WinFormsApp1
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1 (Tiêu đề Game)
            // 
            label1.BackColor = Color.Transparent; // Làm trong suốt nền chữ
            label1.Font = new Font("Showcard Gothic", 48F, FontStyle.Bold, GraphicsUnit.Point); // Font chữ kiểu game
            label1.ForeColor = Color.Gold; // Màu vàng nổi bật
            label1.Location = new Point(12, 100); // Đặt ở phía trên
            label1.Name = "label1";
            label1.Size = new Size(1066, 150);
            label1.TabIndex = 0;
            label1.Text = "THE BALL";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1 (Nút Start)
            // 
            button1.BackColor = Color.Crimson; // Màu nền nút
            button1.Cursor = Cursors.Hand; // Đổi con trỏ thành hình bàn tay khi di chuột vào
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat; // Làm nút phẳng hiện đại
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(415, 450); // Căn giữa nút
            button1.Name = "button1";
            button1.Size = new Size(260, 80);
            button1.TabIndex = 1;
            button1.Text = "START GAME";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            // Background đã có sẵn từ resources của bạn
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch; // Quan trọng: Để ảnh phủ kín Form
            ClientSize = new Size(1090, 736);
            Controls.Add(button1);
            Controls.Add(label1);
            DoubleBuffered = true; // Chống nháy hình
            FormBorderStyle = FormBorderStyle.FixedSingle; // Không cho người dùng kéo dãn kích thước
            MaximizeBox = false; // Tắt nút phóng to
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen; // Luôn hiện giữa màn hình
            Text = "The Ball - Main Menu";
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label1;
        private Button button1;
    }
}