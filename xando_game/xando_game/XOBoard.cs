using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xando_game
{
    public partial class XOBoard : Form
    {
        public XOBoard()
        {
            InitializeComponent();
        }
        public int playernumber = 0;
        public int i = 0;
        public bool win = false;
        public  bool draw = true;
        private void Game_Load(object sender, EventArgs e)
        {

            i = FillBlank(i);
            Random rnd = new Random();
            playernumber = rnd.Next(2);
            if(playernumber ==0)
            {
                lbl_currentplayer.Text = "Player 1";
            }
            else
            {
                lbl_currentplayer.Text = "Player 2";
            }

        }
        private void FillImage(object sender, EventArgs e,bool go)
        {
                PictureBox pbx = sender as PictureBox;
                
                    if (lbl_currentplayer.Text == "Player 1")
                    {
                        pbx.Image = pbx_x.Image;
                    }
                    else
                    {
                        pbx.Image = pbx_o.Image;
                    }
                    go = true;
                
            
            
        }
        private int FillBlank(int i)
        {
            i = 0;
            if (pictureBox1.Image != pbx_blank.Image)
            {
                
                pictureBox1.Image = pbx_blank.Image;
            }
            if (pictureBox2.Image != pbx_blank.Image)
            {
                
                pictureBox2.Image = pbx_blank.Image;
            }
            if (pictureBox3.Image != pbx_blank.Image)
            {
               
                pictureBox3.Image = pbx_blank.Image;

            }
            if (pictureBox4.Image != pbx_blank.Image)
            {
               
                pictureBox4.Image = pbx_blank.Image;
            }
            if (pictureBox5.Image != pbx_blank.Image)
            {
                
                pictureBox5.Image = pbx_blank.Image;

            }
            if (pictureBox6.Image != pbx_blank.Image)
            {
                
                pictureBox6.Image = pbx_blank.Image;
            }
            if (pictureBox7.Image != pbx_blank.Image)
            {
                
                pictureBox7.Image = pbx_blank.Image;
            }
            if (pictureBox8.Image != pbx_blank.Image)
            {
                
                pictureBox8.Image = pbx_blank.Image;
            }
            if (pictureBox9.Image != pbx_blank.Image)
            {
               
                pictureBox9.Image = pbx_blank.Image;
            }

            i = 0;
            draw = true;
            return i;

        }

        private void ChangePlayer()
        {
            if (lbl_currentplayer.Text == "Player 1")
            {
                lbl_currentplayer.Text = "Player 2";
            }
            else
            {
                lbl_currentplayer.Text = "Player 1";
            }
        }
        private void Count()
        {
            i++;
            if (i>3)
            {
                Winner();
            }
            if (i==9)
            {
                MessageBox.Show("It is a draw");
                i = FillBlank(i);
            }
            
                
                       
        }

        private void Winner()
        {

            if (pictureBox1.Image == pictureBox2.Image && pictureBox1.Image == pictureBox3.Image)
            {
                if (pictureBox1.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0;
                    i = FillBlank(i);
                }
                else if (pictureBox1.Image == pbx_o.Image)
                {

                    MessageBox.Show("Player 2 Wins!");
                    i = 0;
                    i = FillBlank(i);
                }
                
            }
            else if (pictureBox4.Image == pictureBox5.Image && pictureBox4.Image == pictureBox6.Image)
            {
                if (pictureBox4.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0;
                    i = FillBlank(i);
                }
                else if (pictureBox4.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0;
                    i = FillBlank(i);
                }
                
            }
            else if (pictureBox7.Image == pictureBox8.Image && pictureBox7.Image == pictureBox9.Image)
            {
                if (pictureBox7.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox7.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else if (pictureBox1.Image == pictureBox4.Image && pictureBox4.Image == pictureBox7.Image)
            {
                if (pictureBox1.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox1.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else if (pictureBox2.Image == pictureBox5.Image && pictureBox5.Image == pictureBox8.Image)
            {
                if (pictureBox2.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox2.Image == pbx_o.Image)
                {

                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else if (pictureBox3.Image == pictureBox6.Image && pictureBox6.Image == pictureBox9.Image)
            {
                if (pictureBox3.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox3.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else if (pictureBox1.Image == pictureBox5.Image && pictureBox5.Image == pictureBox9.Image)
            {
                if (pictureBox1.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox1.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else if (pictureBox7.Image == pictureBox5.Image && pictureBox5.Image == pictureBox3.Image)
            {
                if (pictureBox3.Image == pbx_x.Image)
                {
                    MessageBox.Show("Player 1 Wins!");
                    i = 0; i = FillBlank(i);
                }
                else if (pictureBox3.Image == pbx_o.Image)
                {
                    MessageBox.Show("Player 2 Wins!");
                    i = 0; i = FillBlank(i);
                }
                
            }
            else
            {
                draw = false;
            }
            
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            bool go = false;
           
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            bool go = false;
           
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            bool go = false;
             FillImage(sender, e, go);
          
            ChangePlayer();
            Count();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            bool go = false;
            
                FillImage(sender, e, go);
            
            ChangePlayer();
            Count();
        }
    }
}
