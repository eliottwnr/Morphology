using Affichage;
using Objets;

class Program {
    public static void Main(){
        Image img = new Image(20, 20, 10, 10);

        Objets.Noyaux.NoyauPlein noyau = new Objets.Noyaux.NoyauPlein(3, 3);
        Objets.Noyaux.NoyauCroix noyauC = new Objets.Noyaux.NoyauCroix(5, 5);

        ConsoleApp afficheur = new ConsoleApp();

        Console.WriteLine("Image : ");
        afficheur.afficher(img);

        Console.WriteLine("Image Floue : ");
        Image imgFloue = Calculs.FlouMoyen.appliquer(img, noyau);
        afficheur.afficher(imgFloue);

        Console.WriteLine("Image Dilatée : ");
        Image imgDilatee = Calculs.Dilatation.appliquer(img, noyauC);
        afficheur.afficher(imgDilatee);

//        Console.WriteLine("Noyau plein: ");
//        afficheur.afficher(noyau);
//
//        Console.WriteLine("Noyau Croix : ");
//        afficheur.afficher(noyauC);
    }
}
