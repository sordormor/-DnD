using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Wizard : Character
    {
        private string cl = "Волшебник";
        public string Cl { get => this.cl; }
        private int hpdice = 6;
        private int hp;
        // private int[] spellslots = new int[9];
        //  public int[] Spellslots { get { return this.spellslots; }set { this.spellslots = value; } }
 
        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox,lvlbox);

        }
        public Wizard(string name) : base(name)
        {
            //Spellslots[0] = 2;
        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp =  this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Волшебник";
        }
    }
}
