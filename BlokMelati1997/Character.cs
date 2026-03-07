using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlokMelati1997
{
    public class Character
    {
        private PictureBox CharacterBox;
        private int speed;
        private int frameIndex = 0;
        private int animationCounter = 0;

        private string direction;

        private Dictionary<string, List<Image>> animations;



        public Character(PictureBox box, int speed)
        {
            this.CharacterBox = box;
            this.speed = speed;
            this.animations = new Dictionary<string, List<Image>>()
            {
                { "right", new List<Image>()
                {
                    Properties.Resources.R1,
                    Properties.Resources.R2,
                    Properties.Resources.R3
                }

                },
                { "left", new List<Image>()
                {
                    Properties.Resources.L1,
                    Properties.Resources.L2,
                    Properties.Resources.L3
                }
                },
                { "up", new List<Image>()
                {
                    Properties.Resources.T1,
                    Properties.Resources.T2,
                    Properties.Resources.T3
                }
                },
                { "down", new List<Image>()
                {
                    Properties.Resources.D1,
                    Properties.Resources.D2,
                    Properties.Resources.D3
                }
                }
            };
        }

        public void Move(string dir)
        {
            direction = dir;
            switch (dir)
            {
                case "right":
                    CharacterBox.Left += speed;
                    break;
                case "left":
                    CharacterBox.Left -= speed;
                    break;
                case "up":
                    CharacterBox.Top -= speed;
                    break;
                case "down":
                    CharacterBox.Top += speed;
                    break;

            }
            Animate();
        }

        private void Animate()
        {
            animationCounter++;
            if ( animationCounter >= speed)
            {
                animationCounter = 0;
                frameIndex++;
                if (frameIndex >= animations[direction].Count) frameIndex = 0;  //make sure frame index not more than 2 (0,1,2)
                CharacterBox.Image = animations[direction][frameIndex]; //change picture in picture box
            }
           
        }
}

    
}
