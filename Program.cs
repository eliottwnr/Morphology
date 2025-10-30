using Objets;

class Program {
    public static void Main(){
        Image img = new Image(500, 700, 250, 350, 150);
//        Image img = new Image(20, 30, 10, 1, 5);

        Objets.Noyaux.NoyauCroix noyau = new Objets.Noyaux.NoyauCroix(50, 50);

        Image imgFloue = Calculs.FlouMoyen.appliquer(img, noyau);
        Image imgDilatee = Calculs.Dilatation.appliquer(img, noyau);

        Affichage.Fichier.SauvegardeCSV csv = new Affichage.Fichier.SauvegardeCSV("Affichage/Fichier/image.csv");
        Affichage.Console.ConsoleApp afficheur = new Affichage.Console.ConsoleApp();
        
        Console.WriteLine("Image : ");
        afficheur.ecrire(img);

        Console.WriteLine("Image Floue : ");
        afficheur.ecrire(imgFloue);

        Console.WriteLine("Image Dilatée : ");
        afficheur.ecrire(imgDilatee);

        csv.ecrire(img);
        csv.ecrire(imgFloue);
        csv.ecrire(imgDilatee);

//        Console.WriteLine("Noyau plein: ");
//        afficheur.afficher(noyau);
//
//        Console.WriteLine("Noyau Croix : ");
//        afficheur.afficher(noyauC);
    }

    public static void saisieDimensionsImage(out uint hauteurImg, out uint largeurImg, out uint hauteurCadre, out uint largeurCadre, out uint tailleMilieu){
        Console.Write("Saisir la hauteur de l'image : ");
        hauteurImg = UInt32.Parse(Console.ReadLine());
        Console.Write("Saisir la largeur de l'image : ");
        largeurImg = UInt32.Parse(Console.ReadLine());

        Console.Write("Saisir la hauteur du cadre : ");
        hauteurCadre = UInt32.Parse(Console.ReadLine());
        Console.Write("Saisir la largeur du cadre : ");
        largeurCadre = UInt32.Parse(Console.ReadLine());

        Console.Write("Saisir la taille du milieu : ");
        tailleMilieu = UInt32.Parse(Console.ReadLine());
    }
}
