namespace Objets {
    public interface IMatrice {
        public uint getNLignes();
        public uint getNColonnes();

        public bool setValue(uint i, uint j, uint valeur);
        public double getValue(uint i, uint j);
    }
}

