using Objets;

namespace Affichage.Fichier {
    public class SauvegardeCSV : IAffichage {
        private string cheminAcces;

        private string format;
        private string separateur;

        private StreamWriter writer;

        public SauvegardeCSV(string c){
            this.cheminAcces = c;

            this.format = "0.00";
            this.separateur = ",";

            this.writer = new StreamWriter(this.cheminAcces, true); // true pour ajouter à la fin du fichier
        }

        private void ecrireLigne(string ligne){
            this.writer.WriteLine(ligne);
        }

        public void ecrire(IMatrice img){
            uint nLignesImg = img.getNLignes();
            uint nColonnesImg = img.getNColonnes();
            string ligne;
            uint i, j;

            for (i = 0; i < nLignesImg; i++){
                ligne = "";
                for (j = 0; j < nColonnesImg - 1; j++){
                    ligne += img.getValeur(i, j).ToString(this.format) + this.separateur;
                }
                ligne += img.getValeur(i, nColonnesImg - 1).ToString(this.format);
                ecrireLigne(ligne);
            }
        }
        
        public void fermer(){
            this.writer.Close();
        }
    }
}
