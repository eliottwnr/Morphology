namespace Objets.Noyaux {
    public class Noyau : IMatrice {
        protected uint nLignes, nColonnes;
        protected double[,] noyau;

        public Noyau(uint l, uint c){
            this.nLignes = l; 
            this.nColonnes = c; 

            this.noyau = new double[this.nLignes,this.nColonnes];
        }

        public uint getNLignes(){
            return this.nLignes;
        }

        public uint getNColonnes(){
            return this.nColonnes;
        }

        private bool inNoyau(uint i, uint j){
            return (i < this.nLignes && j < this.nColonnes);
        }

        public bool setValeur(uint i, uint j, double valeur){
            bool ajoute = false; 

            if (inNoyau(i, j)){
                this.noyau[i,j] = valeur;
                ajoute = true; 
            }

            return ajoute;
        }

        public double getValeur(uint i, uint j){
            double valeur = -1; 

            if (inNoyau(i, j)){
                valeur = this.noyau[i,j];
            }

            return valeur;
        }
    }
}
