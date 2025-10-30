namespace Objets {
    public class Image : IMatrice {
        private uint nLignesImage, nColonnesImage, nLignesCadre, nColonnesCadre, tailleMilieu;
        private double[,] image; 

        public Image(uint li, uint ci, uint lc, uint cc, uint m){
            this.nColonnesImage = ci; 
            this.nLignesImage = li; 

            this.nColonnesCadre = cc;
            this.nLignesCadre = lc; 

            this.tailleMilieu = m;

            this.image = new double[this.nLignesImage,this.nColonnesImage];
            construire();
        }

        public uint getNLignes(){
            return this.nLignesImage;
        }

        public uint getNColonnes(){
            return this.nColonnesImage; 
        }

        public uint getTailleMilieu(){
            return this.tailleMilieu;
        }

        private bool inImage(uint i, uint j){
            return (i < this.nLignesImage && j < this.nColonnesImage);
        }

        public bool setValeur(uint i, uint j, double valeur){
            bool ajoute = false;

            if (inImage(i, j)){
                this.image[i,j] = valeur;
                ajoute = true;
            }

            return ajoute;
        }

        public double getValeur(uint i, uint j){
            double valeur = -1; 

            if (inImage(i, j)){
                valeur = this.image[i,j];
            }

            return valeur;
        }

        private void construire(){
            uint i, j; 

            uint paddingHorizontal = (this.nLignesImage - this.nLignesCadre) / 2; 
            uint paddingVertical = (this.nColonnesImage - this.nColonnesCadre) / 2; 

            uint milieu = this.tailleMilieu / 2; 
            uint milieuHorizontal = this.nLignesImage / 2;
            uint milieuVertical = this.nColonnesImage / 2; 

            for (i = 0; i < this.nLignesImage; i++){
                for (j = 0; j < this.nColonnesImage; j++){
                    if (i >= paddingHorizontal && i < (this.nLignesImage - paddingHorizontal) && j >= paddingVertical && j < (this.nColonnesImage - paddingVertical) && !(i >= (milieuHorizontal - milieu) && i < (milieuHorizontal + milieu) && j >= (milieuVertical - milieu) && j < (milieuVertical + milieu))){
                        this.image[i,j] = 1; 
                    }
                    else {
                        this.image[i,j] = 0; 
                    }
                }
            }
        }
    }
}
