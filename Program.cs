using Objets;

class Program {
    public static void Main(){
        uint hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu;
        saisieDimensionsImage(out hauteurImg, out largeurImg, out hauteurCadre, out largeurCadre, out tailleMilieu);
        Image img = new Image(hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu);

        uint typeNoyau, hauteurNoyau, largeurNoyau;
        saisieTypeNoyau(out typeNoyau);
        saisieDimensionsNoyau(out hauteurNoyau, out largeurNoyau);

        Objets.IMatrice noyau;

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
    }

    public static void saisieDimensionsImage(out uint hauteurImg, out uint largeurImg, out uint hauteurCadre, out uint largeurCadre, out uint tailleMilieu){
        string? saisie;
        bool saisieJuste;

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
