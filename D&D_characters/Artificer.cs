using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Artificer : Character
    {
        private string cl = "Изобретатель";
        public string Cl { get => this.cl; }
        private int hpdice = 8;
        private int hp = 8;
        private int iteminfusion = 0;
        // private int[] spellslots = new int[9];
        //  public int[] Spellslots { get { return this.spellslots; }set { this.spellslots = value; } }
        public int Iteminfusion { get => this.iteminfusion; set { this.iteminfusion = value; } }

        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox,lvlbox);
            if (Lvl == 2) { Iteminfusion = 2; }
            if (Lvl == 6) { Iteminfusion = 3; }
            if (Lvl == 10) { Iteminfusion = 4; }
            if (Lvl == 14) { Iteminfusion = 5; }
            if (Lvl == 18) { Iteminfusion = 6; }
        }
        public Artificer(string name) : base(name)
        {
            //Spellslots[0] = 2;

        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp = this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Изобретатель";
        }
    }
}
