namespace Objets.Noyaux {
    public class NoyauCroix : Noyau {
        public NoyauCroix(uint l, uint c) : base(l, c){
            remplir();
        }

        private void remplir(){
            uint i, j;

            for (i = 0; i < this.nLignes; i++){
                for (j = 0; j < this.nColonnes; j++){
                    this.noyau[i,j] = 1;
                }
            }

            // pour les coins
            foreach (uint k in new uint[] {0, this.nLignes - 1}){
                foreach (uint l in new uint[] {0, this.nColonnes - 1}){
                    this.noyau[k,l] = 0;
                }
            }
        }
    }
}
