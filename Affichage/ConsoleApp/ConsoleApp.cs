using Objets;

namespace Affichage {
    public class ConsoleApp : IAffichage {
        public ConsoleApp(){
        }

        public void afficher(IMatrice img){
            uint i, j; 
            uint nLignes = img.getNLignes();
            uint nColonnes = img.getNColonnes();

            for (i = 0; i < nLignes; i++){
                for (j = 0; j < nColonnes - 1; j++){
                    Console.Write($"{img.getValeur(i, j)}  ");
                }
                Console.WriteLine(img.getValeur(i, nColonnes - 1));
            }
        }
    }
}
