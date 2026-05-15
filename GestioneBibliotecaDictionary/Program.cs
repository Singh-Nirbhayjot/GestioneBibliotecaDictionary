using GestioneBibliotecaDictionary;
using System;

Dictionary<string, Libro> biblioteca = new Dictionary<string, Libro>();

Libro lib1 = new Libro("123", "Il Signore degli Anelli", "J.R.R. Tolkien", 1954);
Libro lib2 = new Libro("456", "1984", "George Orwell", 1949);
Libro lib3 = new Libro("789", "Il Grande Gatsby", "F. Scott Fitzgerald", 1925);
Libro lib4 = new Libro("312", "Il Piccolo Principe", "Antoine de Saint-Exupéry", 1943);
Libro lib5 = new Libro("984", "Il Gattopardo", "Giuseppe Tomasi di Lampedusa", 1958);
biblioteca.Add(lib1.ISBN, lib1);
biblioteca.Add(lib2.ISBN, lib2);
biblioteca.Add(lib3.ISBN, lib3);
biblioteca.Add(lib4.ISBN, lib4);
biblioteca.Add(lib5.ISBN, lib5);
Console.WriteLine("--------");
Console.WriteLine("Inserisci un ISBN:");
string isbn = Console.ReadLine();
if(isbn != null && biblioteca.ContainsKey(isbn))
{
    Console.WriteLine(biblioteca[isbn].ToString());
}
else
{
    Console.WriteLine("Libro non trovato");
}
Console.WriteLine("------");
Console.WriteLine("Aggiungi nuovo libro");
Console.WriteLine("ISBN:");
string isbnNuovo = Console.ReadLine();
Console.WriteLine("Titolo:");
string titoloNuovo = Console.ReadLine();
Console.WriteLine("Autore:");
string autoreNuovo = Console.ReadLine();
Console.WriteLine("Anno:");
int.TryParse(Console.ReadLine(), out int annoNuovo);
Libro libNuovo = new Libro(isbnNuovo, titoloNuovo, autoreNuovo, annoNuovo);
biblioteca.Add(libNuovo.ISBN, libNuovo);

Console.WriteLine("---------");
Console.WriteLine("Modifica titolo libro esistente:");
Console.WriteLine("Inserisci ISBN:");
string isbnModifica = Console.ReadLine();
foreach(Libro lib in biblioteca.Values)
{
    if(lib.ISBN == isbnModifica)
    {
        Console.WriteLine("Titolo attuale: " + lib.Titolo);
        Console.WriteLine("Nuovo titolo:");
        string nuovoTitolo = Console.ReadLine();
        lib.Titolo = nuovoTitolo;
        Console.WriteLine("Titolo modificato: " + lib.Titolo);
    }
}
Console.WriteLine("-------");
Console.WriteLine("Inserisci ISBN del libro da rimuovere");
Console.WriteLine("ISBN:");
string isbnRimossione = Console.ReadLine();
if (biblioteca.ContainsKey(isbnRimossione))
{
    biblioteca.Remove(isbnRimossione);
    Console.WriteLine("Libro rimosso");
}
else
{
    Console.WriteLine("Libro non trovato");
}
Console.WriteLine("------");
Console.WriteLine("CATALOGO LIBRI:");
foreach(Libro lib in biblioteca.Values)
{
    Console.WriteLine(lib.ToString());
}