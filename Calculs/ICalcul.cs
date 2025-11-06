using Objets;

namespace Calculs {
    public interface ICalcul <Tentree> {
        public static abstract Image appliquer(Image img, Tentree noyau);
    }
}
