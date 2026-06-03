using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace D_D_characters
{
    internal class Ser
    {
        
        public static void Save(List<Character> list, string fname) 
        {
            //stream = new FileStream("Characters.json", FileMode.OpenOrCreate);
            string js = JsonConvert.SerializeObject(list);
            
            File.WriteAllText(fname, js);          
        }
        public static List<Character> Load(string fname) 
        {if (File.Exists(fname))
            {
                if (JsonConvert.DeserializeObject<List<Character>>(File.ReadAllText(fname)) != null)
                {
                    List<Character> list = JsonConvert.DeserializeObject<List<Character>>(File.ReadAllText(fname));
                    return list;
                }
                else { return new List<Character>(); }
            }
            else { return new List<Character>(); }
        }
    }
}
