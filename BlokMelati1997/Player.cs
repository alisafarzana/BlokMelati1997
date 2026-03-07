using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlokMelati1997
{
    public class Player : Character
    {
        public Player(PictureBox box, int speed) : base(box, speed)
        {

        }

        //public string? CheckPickup(List<Item> items)
        //{
        //    foreach (var item in items)
        //    {
        //        if (item.IsPickedUp) continue;
        //        if (CharacterBox.Bounds.IntersectsWith(item.ItemBox.Bounds))
        //        {
        //            item.PickUp();
        //            Inventory.Add(item.Name);
        //            return item.Name;
        //        }
        //    }
        //    return null;
        //}
    }
}
