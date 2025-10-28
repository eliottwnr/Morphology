using Affichage;
using Objets;

class Program {
    public static void Main(){
        Objets.Image img = new Image(20, 20, 10, 10);
        Affichage.ConsoleApp afficheur = new ConsoleApp();

        afficheur.afficher(img);
    }
}
