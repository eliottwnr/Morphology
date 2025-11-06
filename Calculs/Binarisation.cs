using Objets;

namespace Calculs {
    public class Binarisation : ICalcul <double> {
        public static Image appliquer(Image img, double noyau){
            uint i, j;
            uint nLignesImg = img.getNLignes();
            uint nColonnesImg = img.getNColonnes();

            Image imgBinarisee = new Image(nLignesImg, nColonnesImg, 0, 0, 0);

            for (i = 0; i < nLignesImg; i++){
                for (j = 0; j < nColonnesImg; j++){
                    if (img.getValeur(i, j) <= noyau){
                        imgBinarisee.setValeur(i, j, 0);
                    }
                    else {
                        imgBinarisee.setValeur(i, j, 1);
                    }
                }
            }

            return imgBinarisee;
        }
    }
}
