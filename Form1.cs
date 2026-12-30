using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe_Game
{
    public partial class frmTicTacToeGame : Form
    {
        public frmTicTacToeGame()
        {
            InitializeComponent();
        }

        private bool CheckValues(PictureBox pb1, PictureBox pb2, PictureBox pb3)
        {
            if(pb1.Tag.ToString() != "?" && pb1.Tag.ToString() == pb2.Tag.ToString() && pb1.Tag.ToString() == pb3.Tag.ToString())
            {
                pb1.BackColor = Color.GreenYellow;
                pb2.BackColor = Color.GreenYellow;
                pb3.BackColor = Color.GreenYellow;

                lbTurn.Text = "Game Over";

                if(pb1.Tag.ToString() == "X")
                {
                    lbWinner.Text = "Player1";
                }
                else
                {
                    lbWinner.Text = "Player2";
                }
                MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            return false;
        }

        private bool IsBoardFull()
        {
            PictureBox[] boxes =
            {
               pictureBox1, pictureBox2, pictureBox3,
               pictureBox4, pictureBox5, pictureBox6,
               pictureBox7, pictureBox8, pictureBox9
            };

            foreach(PictureBox pb in boxes)
            {
                if(pb.Tag.ToString() == "?" )
                {
                    return false;
                }
            }
            return true;

        }

        private void CheckTheWinner()
        {
            if (CheckValues(pictureBox1, pictureBox2, pictureBox3)) return;
            if (CheckValues(pictureBox4, pictureBox5, pictureBox6)) return;
            if (CheckValues(pictureBox7, pictureBox8, pictureBox9)) return;
            if (CheckValues(pictureBox1, pictureBox4, pictureBox7)) return;
            if (CheckValues(pictureBox2, pictureBox5, pictureBox8)) return;
            if (CheckValues(pictureBox3, pictureBox6, pictureBox9)) return;
            if (CheckValues(pictureBox1, pictureBox5, pictureBox9)) return;
            if (CheckValues(pictureBox3, pictureBox5, pictureBox7)) return;
            if(IsBoardFull())
            {
                lbTurn.Text = "Game Over";
                lbWinner.Text = "Draw";
                MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmTicTacToeGame_Paint(object sender, PaintEventArgs e)
        {
            Pen WhitePen = new Pen(Color.White);
            WhitePen.Width = 10;

            WhitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            WhitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(WhitePen, 550, 140, 550, 540);
            e.Graphics.DrawLine(WhitePen, 700, 140, 700, 540);

            e.Graphics.DrawLine(WhitePen, 380, 273, 850, 273);
            e.Graphics.DrawLine(WhitePen, 380, 406, 850, 406);
        }

        private void ChangeImage(PictureBox pb)
        {
            if (pb.Tag.ToString() != "?")
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                if (lbTurn.Text == "Player1")
                {
                    pb.Image = Properties.Resources.X;
                    pb.Tag = "X";
                    lbTurn.Text = "Player2";
                }
                else
                {
                    pb.Image = Properties.Resources.O;
                    pb.Tag = "O";
                    lbTurn.Text = "Player1";

                }
                CheckTheWinner();
            }
        }
        private void pictureBox_Click(object sender, EventArgs e)
        {
            ChangeImage((PictureBox) sender);

        }


        private void RestPicture(PictureBox pb)
        {
            pb.BackColor = SystemColors.WindowText;
            pb.Image = Properties.Resources.question_mark_96;
            pb.Tag = "?";
        }

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            RestPicture(pictureBox1);
            RestPicture(pictureBox2);
            RestPicture(pictureBox3);
            RestPicture(pictureBox4);
            RestPicture(pictureBox5);
            RestPicture(pictureBox6);
            RestPicture(pictureBox7);
            RestPicture(pictureBox8);
            RestPicture(pictureBox9);
            lbTurn.Text = "Player1";
            lbWinner.Text = "In Progress";
        }
    }
}
