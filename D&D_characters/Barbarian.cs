using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Barbarian : Character
    {
        private string cl = "Варвар";
        public string Cl { get => this.cl; }
        private int hpdice = 12;
        private int hp=12;
        private int rage = 1;
        public int Rage { get => this.rage; set { this.rage = value; } }
 
        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox,lvlbox);
            if (Lvl == 3) { Rage = 3; }
            if (Lvl == 6) { Rage = 4; }
            if (Lvl == 12) { Rage = 5; }
            if (Lvl == 17) { Rage = 6; }
        }
        public Barbarian(string name) : base(name)
        {

        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp = this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Варвар";
        }
    }
}

