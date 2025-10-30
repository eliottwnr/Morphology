using Objets;

namespace Affichage.Fichier {
    public class SauvegardeCSV : IAffichage {
        private string cheminAcces;

        private string format;
        private string separateur;

        public SauvegardeCSV(string c){
            this.cheminAcces = c;

            this.format = "0.00";
            this.separateur = ",";
        }

        private void ecrireLigne(string ligne, StreamWriter writer){
            writer.WriteLine(ligne);
        }

        public void ecrire(IMatrice img){
            StreamWriter writer = new StreamWriter(this.cheminAcces, true); // true pour ajouter à la fin du fichier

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
                ecrireLigne(ligne, writer);
            }

            fermer(writer);
        }
        
        public void fermer(StreamWriter writer){
            writer.Close();
        }
    }
}
