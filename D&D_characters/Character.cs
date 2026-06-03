using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal class Character
    {
        protected string cl;
        public string Cl { get => this.cl; set { this.cl = value; } }

        //  private static string[][] allfeats = new string[42][];
        // public static string[][] Allfeats { get => allfeats;set { allfeats = value; } }
        //private static string[][] allraces = new string[50][];
        //public static string[][] Allraces { get => allraces;set { allraces = value; } }

        // private int abilitypoints = 27;
        //public int Abilitypoint {  get=>this.abilitypoints; set { this.abilitypoints = value; } }
        private int abilitycoef = 1;
        public int Abiliticoef { get => this.abilitycoef; set {this.abilitycoef = value; }  }
        protected string name, race, racedesc;
        protected int hpdice;
        protected int lvl=1;
        protected int hp;
        protected int str, dex, con, wis, iq, cha;
        protected int strmod, dexmod, conmod, wismod, iqmod, chamod;
        public string Name { get => this.name; set { if (value.Length < 2 || value.Length > 100){ throw new ArgumentOutOfRangeException("Неподобающее количество символов!"); }; this.name = value; } }
        public string Race { get => this.race; set { if (value.Length < 1) { throw new ArgumentOutOfRangeException("Неподобающее количество символов!"); } this.race = value; } }
        public string Racedesc { get => this.racedesc; set { this.racedesc = value; } }
        public int Str { get => this.str;set { this.str = value; } }
        public int Dex { get => this.dex; set { this.dex = value; } }
        public int Con { get => this.con; set { this.con = value; } }
        public int Wis { get => this.wis; set { this.wis = value; } }
        public int Iq { get => this.iq; set { this.iq = value; } }
        public int Cha { get => this.cha; set { this.cha = value; } }

        //private List<Feat> feats = new List<Feat>();
        public int Lvl {  get=>this.lvl; set { this.lvl = value; } }
        public int Hp { get => this.hp; set { this.hp = value; } }
        //public void featgain(Feat feat) { this.feats.Add(feat); }
        public Character(string name) { Name = name; }
        public virtual void lvlup(TextBox hpbox, TextBox lvlbox) 
        {
            Lvl += 1;
            Hp += (this.hpdice/2+1)+this.conmod;
            lvlbox.Text = Convert.ToString(Lvl);
            hpbox.Text = Convert.ToString(Hp);
        }
        public int increasestat(int stat, int points, NumericUpDown nud)
        {
            if (stat <= 12) { this.abilitycoef = 1;  }
            else { abilitycoef = 2; }
            if (stat == 15) { return stat; }
            if (points < abilitycoef) { return stat; throw new ArgumentOutOfRangeException("Too litle points"); }
            points -= abilitycoef;
            nud.Value = points;
            stat += 1;
            //this.abilitypoints -= this.abilitycoef;
            return stat;
        }
        public int decresestat(int stat, int points, NumericUpDown nud)
        {
            if (stat >= 14) { this.abilitycoef = 2; }
            else { this.abilitycoef = 1; }
            if (stat == 8) { return stat; }
            points += abilitycoef;
            nud.Value = points;
            stat -= 1;
            //this.abilitypoints += this.abilitycoef;
            return stat;
        }
        public int increaseadstat(int stat, int points, NumericUpDown nud)
        {
            if (stat == 2) { return stat; }
            if (points < 1) { return stat; throw new ArgumentOutOfRangeException("Too litle points"); }
            points -= 1;
            nud.Value = points;
            stat += 1;
            //this.abilitypoints -= this.abilitycoef;
            return stat;
        }
        public int decreseadstat(int stat, int points, NumericUpDown nud)
        {
            if (stat == 0) { return stat; }
            points += 1;
            nud.Value = points;
            stat -= 1;
            //this.abilitypoints += this.abilitycoef;
            return stat;
        }
        public void SetStats(int str, int dex, int con, int wis, int iq, int cha)
        {
            Str = str;
            Dex = dex;
            Con = con;
            Wis = wis;
            Iq = iq;
            Cha = cha;
            this.strmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Str - 10) / 2)));
            this.dexmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Dex - 10) / 2)));
            this.conmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Con - 10) / 2)));
            this.wismod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Wis - 10) / 2)));
            this.iqmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Iq - 10) / 2)));
            this.chamod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Cha - 10) / 2)));
        }
        public virtual void Create(string name, string race, string racedesc, int str,int dex, int con, int wis, int iq, int cha) 
        {
            Name = name;
            Race = race;
            Racedesc = racedesc;
            Str = str;
            Dex = dex;
            Con = con;
            Wis = wis;
            Iq = iq;
            Cha = cha;
            this.strmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Str - 10) / 2)));
            this.dexmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Dex - 10) / 2)));
            this.conmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Con - 10) / 2)));
            this.wismod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Wis - 10) / 2)));
            this.iqmod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Iq - 10) / 2)));
            this.chamod = Convert.ToInt32(Math.Floor(Convert.ToDecimal((Cha - 10) / 2)));
        }
        public override string ToString()
        {
            return Name+' ' + Race +' ';
        }
    }
}
