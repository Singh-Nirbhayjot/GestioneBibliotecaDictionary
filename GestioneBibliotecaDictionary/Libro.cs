using System;
using System.Collections.Generic;
using System.Text;

namespace GestioneBibliotecaDictionary
{
    public class Libro
    {
        private string isbn;
        private string titolo;
        private string autore;
        private int anno;
        public Libro(string isbn, string titolo, string autore, int anno)
        {
            this.isbn = isbn;
            this.titolo = titolo;
            this.autore = autore;
            this.anno = anno;
        }
        public string ISBN
        {
            get { return isbn; }
            set { if(!string.IsNullOrEmpty(value)) isbn = value; }
        }
        public string Titolo
        {
            get { return titolo; }
            set { if(!string.IsNullOrEmpty(value)) titolo = value; }
        }
        public string Autore
        {
            get { return autore; }
            set { if(!string.IsNullOrEmpty(value)) autore = value; }
        }
        public int Anno
        {
            get { return anno; }
            set { if(value > 0) anno = value; }
        }
         public override string ToString()
        {
            return $"{isbn} -> {titolo}({autore}, {anno})";
        }
    }
}
