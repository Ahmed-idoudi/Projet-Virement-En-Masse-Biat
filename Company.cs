using System;

namespace ProjetBiat
{
    public class Company
    {
        public int Id { get; set; }
        public string RaisonSociale { get; set; }
        public string Adresse { get; set; }
        public string Activite { get; set; }
        public string RibSociete { get; set; }
        public string MatriculeFiscal { get; set; }
        public string Categorie { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }

        public Company()
        {
            DateCreated = DateTime.Now;
            DateModified = DateTime.Now;
        }

        public override string ToString()
        {
            return RaisonSociale ?? "Nouvelle Société";
        }
    }
}