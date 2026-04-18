using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace mølle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.MouseClick += Form_MouseClick;

        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void Form_MouseClick(object sender, EventArgs e)
        {
            for (int i = 0; i < 10; i++)
            {

            }

        }

        private void PB_Field1_Click(object sender, EventArgs e)
        {
            PictureBox parentBox = sender as PictureBox;

            if (parentBox.Controls.Count > 0)
                return;
            PictureBox piece = new CirkulærBox();

            piece.Width = 60;
            piece.Height = 60;
            piece.BackColor = Color.Red;
            piece.Left = (parentBox.Width - piece.Width) / 2;
            piece.Top = (parentBox.Height - piece.Height) / 2;

            parentBox.Controls.Add(piece);
        }

        private void PB_Field2_Click(object sender, EventArgs e)
        {

            PictureBox parentBox = sender as PictureBox;

            if (parentBox.Controls.Count > 0)
                return;
            PictureBox piece = new CirkulærBox();

            piece.Width = 60;
            piece.Height = 60;
            piece.BackColor = Color.Red;
            piece.Left = (parentBox.Width - piece.Width) / 2;
            piece.Top = (parentBox.Height - piece.Height) / 2;

            parentBox.Controls.Add(piece);

        }

        private void PB_Field3_Click(object sender, EventArgs e)
        {

            PictureBox parentBox = sender as PictureBox;

            if (parentBox.Controls.Count > 0)
                return;
            PictureBox piece = new CirkulærBox();

            piece.Width = 60;
            piece.Height = 60;
            piece.BackColor = Color.Red;
            piece.Left = (parentBox.Width - piece.Width) / 2;
            piece.Top = (parentBox.Height - piece.Height) / 2;

            parentBox.Controls.Add(piece);
        }

        private void Placer_brik(object sender, EventArgs e)
        {

        }

        private void PB_Field4_Click(object sender, EventArgs e)
        {

        }
    }
}
