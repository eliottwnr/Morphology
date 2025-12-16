namespace Services.Conversions;

using Libraries.CSV;
using Models;

public class CSVService {
    /// <summary>
    /// Creates a Models.Image from a .csv file
    /// </summary>
    /// <param name="path">File's path</param>
    /// <exception cref="FormatException">Thrown when given file is empty, or not in the right format</exception>
    /// <exception cref="InvalidDataException">Thrown when given file haven't a constant line size<exception>
    /// <exception cref="FileNotFoundException">Thrown when file in given path doesn't exists</exception>
    public static Image import(string path){
        uint width, height;

        Image.Pixel[] pixels = CSVManagement.import(path, out width, out height);
        Image img = new Image(width, height);
        img.setImg(pixels);

        return img;
    }

    /// <summary>
    /// Creates a .csv file (or appends to existing content) in <paramref name="path"/> from a Models.Image
    /// </summary>
    /// <param name="path">File's path</param>
    /// <param name="img">Models.Image to export</param>
    public static void export(string path, Image img){
        CSVManagement.export(img.getImg(), img.width, img.height, path);
    }
}
