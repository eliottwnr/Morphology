using Objets;

class Program {
    public static void Main(string[] args){
        uint hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu;
        uint typeNoyau, hauteurNoyau, largeurNoyau;
        bool affichageCsv = false;
        bool affichageTerminal = false;
        string cheminImage = "image.csv";

        saisieDimensionsImage(out hauteurImg, out largeurImg, out hauteurCadre, out largeurCadre, out tailleMilieu);
        Image img = new Image(hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu);

        saisieTypeNoyau(out typeNoyau);
        saisieDimensionsNoyau(out hauteurNoyau, out largeurNoyau);
        Objets.Noyaux.Noyau noyau = new Objets.Noyaux.Noyau(hauteurNoyau, largeurNoyau);

        switch(typeNoyau){
            case 1: 
                noyau = new Objets.Noyaux.NoyauPlein(hauteurNoyau, largeurNoyau);
                break;
            case 2:
                noyau = new Objets.Noyaux.NoyauCroix(hauteurNoyau, largeurNoyau);
                break;
            default: 
                break;
        }

        Image imgFloue = Calculs.FlouMoyen.appliquer(img, noyau);
        Image imgDilatee = Calculs.Dilatation.appliquer(img, noyau);
        Image imgFloueBinarisee = Calculs.Binarisation.appliquer(imgFloue, 0.5);

        Affichage.IAffichage afficheur;

        for (uint i = 0; i < args.Length; i++){
            if (args[i] == "-term"){
                affichageTerminal = true;
            }

            else if (args[i] == "-csv" && !affichageCsv){
                affichageCsv = true;
                i++;
                cheminImage = args[i];
            }
        }

        Console.Clear();
        if (affichageTerminal){
            afficheur = new Affichage.Console.ConsoleApp();
            Console.WriteLine("Image :");
            afficheur.ecrire(img);
            Console.WriteLine("Image Floue :");
            afficheur.ecrire(imgFloue);
            Console.WriteLine("Image Dilatée :");
            afficheur.ecrire(imgDilatee);
            Console.WriteLine("Image Floue puis binarisée :");
            afficheur.ecrire(imgFloueBinarisee);
        }

        if (affichageCsv){
            afficheur = new Affichage.Fichier.SauvegardeCSV(cheminImage);
            afficheur.ecrire(img);
            afficheur.ecrire(imgFloue);
            afficheur.ecrire(imgDilatee);
            afficheur.ecrire(imgFloueBinarisee);
        }
    }

    public static void saisieDimensionsImage(out uint hauteurImg, out uint largeurImg, out uint hauteurCadre, out uint largeurCadre, out uint tailleMilieu){
        string? saisie;
        bool saisieJuste;

        Console.Clear();
        Console.WriteLine("--- Saisie des dimensions de l'image ---");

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

    public static void saisieTypeNoyau(out uint typeNoyau){
        string? saisie;
        bool saisieJuste;

        Console.Clear();
        Console.WriteLine("--- Type de Noyau ---");
        Console.WriteLine("1. Noyau Plein");
        Console.WriteLine("2. Noyau en Croix");

        do {
            Console.Write("-> ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out typeNoyau);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);
    }

    public static void saisieDimensionsNoyau(out uint hauteur, out uint largeur){
        string? saisie;
        bool saisieJuste;

        Console.Clear();
        Console.WriteLine("--- Dimensions du noyau ---");

        do {
            Console.Write("Saisir la hauteur du noyau : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out hauteur);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);

        do {
            Console.Write("Saisir la largeur du noyau : ");
            saisie = Console.ReadLine();
            saisieJuste = uint.TryParse(saisie, out largeur);

            if (!saisieJuste){
                Console.WriteLine("Saisie incorrecte !");
            }
        } while (!saisieJuste);
    }
}
