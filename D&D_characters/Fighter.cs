using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Fighter : Character
    {
        private string cl = "Воин";
        public string Cl { get => this.cl; }
        private int hpdice = 10;
        private int hp;
       
        public override void lvlup(TextBox hpbox, TextBox lvlbox)
        {
            base.lvlup(hpbox, lvlbox);

        }
        public Fighter(string name) : base(name)
        {

        }
        public override void Create(string name, string race, string racedesc, int str, int dex, int con, int wis, int iq, int cha)
        {
            base.Create(name, race, racedesc, str, dex, con, wis, iq, cha);
            this.hp = this.hpdice + this.conmod;
        }
        public override string ToString()
        {
            return base.ToString() + "Воин";
        }
    }
}

