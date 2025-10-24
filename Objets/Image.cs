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

        public bool setValeur(uint i, uint j, double valeur){
            return true;
        }

        public double getValeur(uint i, uint j){
            return 0;
        }

        private void construire(){
        }
    }
}
