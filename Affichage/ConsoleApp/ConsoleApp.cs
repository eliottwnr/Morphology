using Objets;

namespace Affichage {
    public class ConsoleApp : IAffichage {
        public ConsoleApp(){
        }

        public void afficher(IMatrice img){
            uint i, j; 
            uint nLignes = img.getNLignes();
            uint nColonnes = img.getNColonnes();

            string format = "0.00";

            for (i = 0; i < nLignes; i++){
                for (j = 0; j < nColonnes - 1; j++){
                    Console.Write($"{img.getValeur(i, j).ToString(format)}  ");
                }
                Console.WriteLine(img.getValeur(i, nColonnes - 1).ToString(format));
            }
        }
    }
}
