using Objets;

namespace Affichage.Console {
    public class ConsoleApp : IAffichage {
        private string format;

        public ConsoleApp(){
            this.format = "0.00";
        }

        public void ecrire(IMatrice img){
            uint i, j; 
            uint nLignes = img.getNLignes();
            uint nColonnes = img.getNColonnes();

            for (i = 0; i < nLignes; i++){
                for (j = 0; j < nColonnes - 1; j++){
                    System.Console.Write($"{img.getValeur(i, j).ToString(this.format)}  ");
                }
                System.Console.WriteLine(img.getValeur(i, nColonnes - 1).ToString(this.format));
            }
        }
    }
}
