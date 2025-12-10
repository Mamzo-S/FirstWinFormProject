using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WINFORMFIRSTPROJECT
{
    internal class Personne
    {
        public int Id { get; set; }
        public String Prenom { get; set; }
        public String Nom { get; set; }
        public int Age { get; set; }
        public String Langue { get; set; }
        public String Sexe { get; set; }
        public String Classe { get; set; }

        public Personne(int id, string prenom, string nom, int age, string langue, string sexe, string classe)
        {
            Id = id;
            Prenom = prenom;
            Nom = nom;
            Age = age;
            Langue = langue;
            Sexe = sexe;
            Classe = classe;
        }

        public Personne()
        {
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
