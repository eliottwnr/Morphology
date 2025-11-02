using Objets;

class Program {
    public static void Main(){
        uint hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu;
        saisieDimensionsImage(out hauteurImg, out largeurImg, out hauteurCadre, out largeurCadre, out tailleMilieu);
        Image img = new Image(hauteurImg, largeurImg, hauteurCadre, largeurCadre, tailleMilieu);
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
}
