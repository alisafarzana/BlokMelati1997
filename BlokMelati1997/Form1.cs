using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlokMelati1997
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Player player;
    

        private void Form1_Load(object sender, EventArgs e)
        {
            player = new Player(characterPic, 5);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            {
                if (e.KeyCode == Keys.A) player.Move("left");
                if (e.KeyCode == Keys.D) player.Move("right");
                if (e.KeyCode == Keys.W) player.Move("up");
                if (e.KeyCode == Keys.S) player.Move("down");
            }
        }
    }
}
