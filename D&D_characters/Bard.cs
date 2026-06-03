using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Bard : Character
    {
        private string cl = "Бард";
        public string Cl { get => this.cl; }
        private int hpdice = 8;
        private int hp;
        private int inspiration = 1;
       // private int[] spellslots = new int[9];
      //  public int[] Spellslots { get { return this.spellslots; }set { this.spellslots = value; } }
        public int Inspiration { get => this.inspiration;set { this.inspiration = value; } }
        private int inspirationdice = 6;
        public int Inspirationdice { get => this.inspirationdice;set { this.inspirationdice = value; } }
        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox, lvlbox);
            if (chamod > 1) { Inspiration = chamod; }
            if (Lvl == 5) { Inspirationdice = 8; }
            if (Lvl == 10) { Inspirationdice = 10; }
            if (Lvl == 15) { Inspirationdice = 12; }
        }
        public Bard(string name) : base(name){ 
            //Spellslots[0] = 2;
            if (chamod > 1) { Inspiration = chamod; }
        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp = this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Бард";
        }
    }
}
