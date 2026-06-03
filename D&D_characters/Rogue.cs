using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Rogue : Character
    {
        private string cl = "Плут";
        public string Cl { get => this.cl; }
        private int hpdice = 8;
        private int hp;
        private int sneakat = 1;
        // private int[] spellslots = new int[9];
        //  public int[] Spellslots { get { return this.spellslots; }set { this.spellslots = value; } }
        public int Sneakat { get => this.sneakat; set { this.sneakat = value; } }
        private int sneakatdice = 6;
        public int Sneakatdice { get => this.sneakatdice; set { this.sneakatdice = value; } }
        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox,lvlbox);
            Sneakat = Convert.ToInt32(Math.Floor((Convert.ToDecimal(lvl) + 1) / 2));
        }
        public Rogue(string name) : base(name)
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
            return base.ToString() + "Плут";
        }
    }
}