using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Druid : Character
    {
        private string cl = "Друид";
        public string Cl { get => this.cl; }
        private int hpdice = 8;
        private int hp;
        private int beastform = 2;
        // private int[] spellslots = new int[9];
        //  public int[] Spellslots { get { return this.spellslots; }set { this.spellslots = value; } }
        public int Beastform { get => this.beastform; set { this.beastform = value; } }

        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox,lvlbox);
        }
        public Druid(string name) : base(name)
        {

        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp = this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Друид";
        }
    }
}
