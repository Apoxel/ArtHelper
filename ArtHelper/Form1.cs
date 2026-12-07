namespace ArtHelper
{
    using System.Runtime.InteropServices;
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Max boyut için 'ctrl + M', min boyut için 'ctrl + N' , çıkmak için 'ctrl + L' tuşlarını kullanın.", "Bilgilendirme",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public OpenFileDialog ofd = new OpenFileDialog();

        //----------------AI desteği + ben-----------------Yaklaşık 1.5 sat gpt  
        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy,
            uint uFlags
        );

        // pencere ozellikleri fln
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;

        // click kontrolü
        private void SetClickThrough(bool active)
        {
            int style = GetWindowLong(this.Handle, GWL_EXSTYLE);

            style |= WS_EX_LAYERED;

            if (active)
            {
                style |= WS_EX_TRANSPARENT | WS_EX_NOACTIVATE;
            }
            else
            {
                style &= ~(WS_EX_TRANSPARENT | WS_EX_NOACTIVATE);
            }

            SetWindowLong(this.Handle, GWL_EXSTYLE, style);

            SetWindowPos(
                this.Handle,
                active ? HWND_TOPMOST : IntPtr.Zero,
                0, 0, 0, 0,
                SWP_NOSIZE | SWP_NOMOVE |
                SWP_NOACTIVATE | SWP_FRAMECHANGED
            );
        }

        //-------------------------------------------
        public bool catchError()
        {
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Lütfen bir resim seçin.");
                return true;
            }
            return false;
        }
        public void max()
        {
            if (catchError() != true)
            {
                this.Opacity = 0.3;
                pictureBox1.Size = this.Size;

                SetClickThrough(true);
            }
        }
        public void min()
        {
            if (catchError() != true)
            {
                this.Opacity = 1;
                pictureBox1.Size = new Size(200, 200);

                SetClickThrough(false);
            }
        }
        public void buttonHide()
        {
            button1.Visible = false;
            button2.Visible = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            max();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void minToolStripMenuItem_Click(object sender, EventArgs e) // maxToolStrip, name problemi
        {
            max();
        }

        private void minToolStripMenuItem1_Click(object sender, EventArgs e)// minToolStrip, name problemi
        {
            min();
        }

        private void leaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

 
    }
}
