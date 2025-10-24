namespace Objets {
    public class Image : IMatrice {
        public Image(uint ci, uint li, uint cc, uint lc){
        }

        public uint getNLignes(){
            return 0;
        }

        public uint getNColonnes(){
            return 0; 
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
