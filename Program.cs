using Affichage;
using Objets;

class Program {
    public static void Main(){
        Objets.Image img = new Image(20, 20, 10, 10);
        Objets.Noyaux.NoyauPlein noyau = new Objets.Noyaux.NoyauPlein(3, 3);

        Affichage.ConsoleApp afficheur = new ConsoleApp();

        Console.WriteLine("Image : ");
        afficheur.afficher(img);

        Console.WriteLine("Noyau : ");
        afficheur.afficher(noyau);
    }
}
