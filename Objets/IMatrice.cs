namespace Objets {
    public interface IMatrice {
        public uint getNLignes();
        public uint getNColonnes();

        public bool setValeur(uint i, uint j, double valeur);
        public double getValeur(uint i, uint j);
    }
}

