namespace Models;

public class Kernel : Image {
    private Image img; // binds the kernel with an image

    /// <summary>
    /// Creates a Kernel object only if given width and height are less than image's width and height
    /// </summary>
    /// <param name="w">Kernel's width</param>
    /// <param name="h">Kernel's height</param>
    /// <param name="i">Image to work with</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when given width or height are more than image's width and height</exception>
    public Kernel(uint w, uint h, Image i) 
        : base(validateWidth(w, i.width), validateHeight(h, i.height)){
            this.img = i;
        }

    /// <summary>
    /// Checks if given width is in bounds
    /// Returns given width if it is, else throw an error
    /// </summary>
    /// <param name="width">Kernel's future width</param>
    /// <param name="imageWidth">Image's width</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when given width is more than image's width</exception>
    private static uint validateWidth(uint width, uint imageWidth){
        if (width > imageWidth){
            throw new ArgumentOutOfRangeException("Kernel's width must be less than image's width");
        }

        return width;
    }

    /// <summary>
    /// Checks if given height is in bounds
    /// Returns given height if it is, else throw an error
    /// </summary>
    /// <param name="height">Kernel's future height</param>
    /// <param name="imageHeight">Image's height</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when given height is more than image's height</exception>
    private static uint validateHeight(uint height, uint imageHeight){
        if (height > imageHeight){
            throw new ArgumentOutOfRangeException("Kernel's height must be less than image's height");
        }

        return height;
    }
}
