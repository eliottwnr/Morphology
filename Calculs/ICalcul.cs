using Objets;

namespace Calculs {
    public interface ICalcul {
        public static abstract Image appliquer(Image img, Objets.Noyaux.Noyau noyau);
    }
}
