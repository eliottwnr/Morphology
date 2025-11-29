namespace Models;

using System.Runtime.InteropServices;

public class Image {
    [StructLayout(LayoutKind.Sequential, Pack = 1)] // avoids padding
    public struct Pixel {
        public byte red, green, blue;

        /// <summary> 
        /// Creates a pixel with red, green and blue values
        /// </summary>
        /// <param name="r">Red value</param>
        /// <param name="g">Green value</param>
        /// <param name="b">Blue value</param>
        public Pixel(byte r, byte g, byte b){
            this.red = r;
            this.green = g;
            this.blue = b;
        }
    }

    // readonly width and height
    public uint width {get; private set; }
    public uint height {get; private set; }

    private Pixel[] img;

    /// <summary>
    /// Creates a new Image object 
    /// </summary>
    /// <param name="w">The image's width</param>
    /// <param name="h">The image's height</param>
    public Image(uint w, uint h){
        this.width = w;
        this.height = h;

        this.img = new Pixel[this.height * this.width];
        this.init();
    }

    /// <summary>
    /// Returns 1D index of Pixel when given 2D indexes
    /// </summary>
    /// <param name="xCoords">Pixel's 2D X coordinate</param>
    /// <param name="yCoords">Pixel's 2D Y coordinate</param>
    private uint getIndex(uint xCoords, uint yCoords){
        return (yCoords * this.width + xCoords);
    }

    /// <summary>
    /// Initializes image with 0 values everywhere (black)
    /// </summary>
    public void init(){
        uint pixelIndex;
        uint i, j;

        for (i = 0; i < this.height; i++){
            for (j = 0; j < this.width; j++){
                pixelIndex = getIndex(i, j);

                this.img[pixelIndex].red = 0;
                this.img[pixelIndex].green = 0;
                this.img[pixelIndex].blue = 0;
            }
        }
    }

    public Pixel[] getImg(){
        return this.img;
    }

    public void setImg(Pixel[] i){
        if (i.Length == this.img.Length){
            this.img = i;
        }
        else {
            throw new ArgumentException("The provided array's length doesn't fit the original array's length");
        }
    }

    /// <summary>
    /// Throw an exception if given coordinates aren't in bounds
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if coordinates aren't in bounds</exception>
    private void ensureCoordinatesInBounds(uint xCoords, uint yCoords){
        if (xCoords >= this.width){
            throw new ArgumentOutOfRangeException("xCoords");
        }

        if (yCoords >= this.height){
            throw new ArgumentOutOfRangeException("yCoords");
        }
    }

    /// <summary>
    /// Returns the red value of pixel in coordinates (X, Y) between 0 and 255 included
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public byte getRedValue(uint xCoords, uint yCoords){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        return this.img[getIndex(xCoords, yCoords)].red;
    }

    /// <summary>
    /// Returns the green value of pixel in coordinates (X, Y) between 0 and 255 included
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public byte getGreenValue(uint xCoords, uint yCoords){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        return this.img[getIndex(xCoords, yCoords)].green;
    }

    /// <summary>
    /// Returns the blue value of pixel in coordinates (X, Y) between 0 and 255 included
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public byte getBlueValue(uint xCoords, uint yCoords){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        return this.img[getIndex(xCoords, yCoords)].blue;
    }

    /// <summary>
    /// Returns an array that contains (R, G, B) values of pixel in coordinates (X, Y) 
    /// All values are between 0 and 255 included
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public byte[] getValues(uint xCoords, uint yCoords){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        uint pixelIndex = getIndex(xCoords, yCoords);

        byte[] values = {
            this.img[pixelIndex].red,
            this.img[pixelIndex].green, 
            this.img[pixelIndex].blue
        };
        return values;
    }

    /// <summary>
    /// Sets the red value for pixel in (X, Y) coordinates
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <param name="value">Value to set to pixel</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public void setRedValue(uint xCoords, uint yCoords, byte value){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        this.img[getIndex(xCoords, yCoords)].red = value;
    }

    /// <summary>
    /// Sets the green value for pixel in (X, Y) coordinates
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <param name="value">Value to set pixel</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public void setGreenValue(uint xCoords, uint yCoords, byte value){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        this.img[getIndex(xCoords, yCoords)].green = value;
    }

    /// <summary>
    /// Sets the blue value for pixel in (X, Y) coordinates
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <param name="value">Value to set pixel (must be between 0 and 255 included)</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    public void setBlueValue(uint xCoords, uint yCoords, byte value){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        this.img[getIndex(xCoords, yCoords)].blue = value;
    }

    /// <summary>
    /// Sets the (R, G, B) values for pixel in (X, Y) coordinates
    /// </summary>
    /// <param name="xCoords">Pixel's X coordinate</param>
    /// <param name="yCoords">Pixel's Y coordinate</param>
    /// <param name="values">Array of [R, G, B] values (must be in that order)</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when xCoords or yCoords are out of bounds</exception>
    /// <exception cref="ArgumentException">Thrown when values array doesn't have a length of 3</exception>
    public void setValues(uint xCoords, uint yCoords, byte[] values){
        this.ensureCoordinatesInBounds(xCoords, yCoords);

        if (values.Length != 3){
            throw new ArgumentException("values argument doesn't have a length of 3");
        }

        uint pixelIndex = getIndex(xCoords, yCoords);

        this.img[pixelIndex].red = values[0];
        this.img[pixelIndex].green = values[1];
        this.img[pixelIndex].blue = values[2];
    }
}
