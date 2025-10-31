using Objets;

class Program {
    public static void Main(){
        uint hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu;
        saisieDimensionsImage(out hauteurImg, out largeurImg, out hauteurCadre, out largeurCadre, out tailleMilieu);
        Image img = new Image(hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu);

//        Objets.Noyaux.NoyauCroix noyau = new Objets.Noyaux.NoyauCroix(50, 50);
//
//        Image imgFloue = Calculs.FlouMoyen.appliquer(img, noyau);
//        Image imgDilatee = Calculs.Dilatation.appliquer(img, noyau);
//
//        Affichage.Fichier.SauvegardeCSV csv = new Affichage.Fichier.SauvegardeCSV("Affichage/Fichier/image.csv");
//        Affichage.Console.ConsoleApp afficheur = new Affichage.Console.ConsoleApp();
//        
//        Console.WriteLine("Image : ");
//        afficheur.ecrire(img);
//
//        Console.WriteLine("Image Floue : ");
//        afficheur.ecrire(imgFloue);
//
//        Console.WriteLine("Image Dilatée : ");
//        afficheur.ecrire(imgDilatee);
//
//        csv.ecrire(img);
//        csv.ecrire(imgFloue);
//        csv.ecrire(imgDilatee);

//        Console.WriteLine("Noyau plein: ");
//        afficheur.afficher(noyau);
//
//        Console.WriteLine("Noyau Croix : ");
//        afficheur.afficher(noyauC);
    }

    public static void saisieDimensionsImage(out uint hauteurImg, out uint largeurImg, out uint hauteurCadre, out uint largeurCadre, out uint tailleMilieu){
        string? saisie;
        bool saisieJuste;

        do {
            Console.Write("Saisir la hauteur de l'image : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out hauteurImg);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);

        do {
            Console.Write("Saisir la largeur de l'image : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out largeurImg);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);


        do {
            Console.Write("Saisir la hauteur du cadre : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out hauteurCadre);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);

        do {
            Console.Write("Saisir la largeur du cadre : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out largeurCadre);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);


        do {
            Console.Write("Saisir la taille du milieu : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out tailleMilieu);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);
    }
}
