namespace ArtHelper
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
            button1 = new Button();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            menuStrip1 = new MenuStrip();
            minToolStripMenuItem = new ToolStripMenuItem();
            minToolStripMenuItem1 = new ToolStripMenuItem();
            leaveToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Bisque;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(12, 299);
            button1.Name = "button1";
            button1.Size = new Size(140, 77);
            button1.TabIndex = 0;
            button1.Text = "Choose Photo";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Honeydew;
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(178, 299);
            button2.Name = "button2";
            button2.Size = new Size(140, 77);
            button2.TabIndex = 1;
            button2.Text = "Maximazie Photo";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(0, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(343, 269);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { minToolStripMenuItem, minToolStripMenuItem1, leaveToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(343, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // minToolStripMenuItem
            // 
            minToolStripMenuItem.Name = "minToolStripMenuItem";
            minToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.M;
            minToolStripMenuItem.Size = new Size(41, 20);
            minToolStripMenuItem.Text = "Max";
            minToolStripMenuItem.Click += minToolStripMenuItem_Click;
            // 
            // minToolStripMenuItem1
            // 
            minToolStripMenuItem1.Name = "minToolStripMenuItem1";
            minToolStripMenuItem1.ShortcutKeys = Keys.Control | Keys.N;
            minToolStripMenuItem1.Size = new Size(40, 20);
            minToolStripMenuItem1.Text = "Min";
            minToolStripMenuItem1.Click += minToolStripMenuItem1_Click;
            // 
            // leaveToolStripMenuItem
            // 
            leaveToolStripMenuItem.Name = "leaveToolStripMenuItem";
            leaveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            leaveToolStripMenuItem.Size = new Size(49, 20);
            leaveToolStripMenuItem.Text = "Leave";
            leaveToolStripMenuItem.Click += leaveToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(343, 388);
            Controls.Add(menuStrip1);
            Controls.Add(pictureBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Bahnschrift Condensed", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "ArtHelper";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private PictureBox pictureBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem minToolStripMenuItem;
        private ToolStripMenuItem minToolStripMenuItem1;
        private ToolStripMenuItem leaveToolStripMenuItem;
    }
}
