namespace Objets {
    public class Image : IMatrice {
        private uint nLignesImage, nColonnesImage, nLignesCadre, nColonnesCadre;
        private double[,] image; 

        public Image(uint ci, uint li, uint cc, uint lc){
            this.nColonnesImage = ci; 
            this.nLignesImage = li; 

            this.nColonnesCadre = cc;
            this.nLignesCadre = lc; 

            this.image = new double[this.nLignesImage,this.nColonnesImage];
        }

        public uint getNLignes(){
            return this.nLignesImage;
        }

        public uint getNColonnes(){
            return this.nColonnesImage; 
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
        }
    }
}
