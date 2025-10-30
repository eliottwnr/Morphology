using Objets;

class Program {
    public static void Main(){
        Image img = new Image(20, 20, 10, 10);

        Objets.Noyaux.NoyauPlein noyau = new Objets.Noyaux.NoyauPlein(3, 3);
        Objets.Noyaux.NoyauCroix noyauC = new Objets.Noyaux.NoyauCroix(5, 5);

        Affichage.Console.ConsoleApp afficheur = new Affichage.Console.ConsoleApp();
        Affichage.Fichier.SauvegardeCSV csv = new Affichage.Fichier.SauvegardeCSV("Affichage/Fichier/image.csv");

        Console.WriteLine("Image : ");
        afficheur.ecrire(img);

        Console.WriteLine("Image Floue : ");
        Image imgFloue = Calculs.FlouMoyen.appliquer(img, noyau);
        afficheur.ecrire(imgFloue);

        Console.WriteLine("Image Dilatée : ");
        Image imgDilatee = Calculs.Dilatation.appliquer(img, noyauC);
        afficheur.ecrire(imgDilatee);

        csv.ecrire(imgFloue);
        csv.fermer();

//        Console.WriteLine("Noyau plein: ");
//        afficheur.afficher(noyau);
//
//        Console.WriteLine("Noyau Croix : ");
//        afficheur.afficher(noyauC);
    }
}
