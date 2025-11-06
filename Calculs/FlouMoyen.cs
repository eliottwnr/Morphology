using Objets;

namespace Calculs {
    public class FlouMoyen : ICalcul <Objets.Noyaux.Noyau> {
        public static Image appliquer(Image img, Objets.Noyaux.Noyau noyau){
            uint nLignesImg = img.getNLignes();
            uint nColonnesImg = img.getNColonnes();

            Image imgFloue = new Image(nLignesImg, nColonnesImg, 0, 0, img.getTailleMilieu()); // Nouvelle image de mêmes dimensions que img initialisée avec que des 0

            uint nLignesNoyau = noyau.getNLignes();
            uint nColonnesNoyau = noyau.getNColonnes();
            uint moitieNLignesNoyau = nLignesNoyau / 2;
            uint moitieNColonnesNoyau = nColonnesNoyau / 2;

            uint i, j, k, l;
            double valeurActuelle;

            for (i = moitieNLignesNoyau; i < nLignesImg - moitieNLignesNoyau; i++){
                for (j = moitieNColonnesNoyau; j < nColonnesImg - moitieNColonnesNoyau; j++){
                    valeurActuelle = 0; 
                    for (k = 0; k < nLignesNoyau; k++){
                        for (l = 0; l < nColonnesNoyau; l++){
                            valeurActuelle += noyau.getValeur(k, l) * img.getValeur((i - moitieNLignesNoyau) + k, (j - moitieNColonnesNoyau) + l);
                        }
                    }
                    valeurActuelle /= (nLignesNoyau * nColonnesNoyau);
                    imgFloue.setValeur(i, j, valeurActuelle);
                }
            }

            return imgFloue;
        }
    }
}
