namespace Libraries.CSV;

using Models;
using Files;

public class CSVManagement {
    /// <summary>
    /// Imports a CSV Image
    /// </summary>
    /// <param name="path">Path of the file</param>
    /// <param name="width">The width of the array based on file's content</param>
    /// <param name="height">The height of the array based on file's content</param>
    /// <exception cref="FormatException">Thrown when given file is empty, or not in the right format</exception>
    /// <exception cref="InvalidDataException">Thrown when given file haven't a constant line size<exception>
    /// <exception cref="FileNotFoundException">Thrown when file in given path doesn't exists</exception>
    public static Image.Pixel[] import(string path, out uint width, out uint height){
        string content = FileManagement.getAllContent(path);
        string[] lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        height = (uint) lines.Length;
        width = (uint) lines[0].Count(f => f == ';') + 1;

        if (height == 0 || width == 0){
            throw new FormatException();
        }

        Image.Pixel[] pixels = new Image.Pixel[width * height];
        Image.Pixel current;

        uint index = 0;

        foreach(string line in lines){
            string[] pixelsInLine = line.Split(';');

            if (pixelsInLine.Length != width){
                throw new InvalidDataException();
            }

            foreach (string pixel in pixelsInLine){
                string[] values = pixel.Split(',');

                if (values.Length != 3){
                    throw new FormatException();
                }

                current = new Image.Pixel(byte.Parse(values[0]), byte.Parse(values[1]), byte.Parse(values[2]));
                pixels[index] = current;
                index++;
            }
        }

        return pixels;
    }

    /// <summary>
    /// Exports Models.Image.Pixels to a CSV file
    /// </summary>
    /// <param name="pixels">Pixel array to export</param>
    /// <param name="width">Width of the array</param>
    /// <param name="height">Height of the array</param>
    /// <param name="path">Path to save the file</param>
    public static void export(Image.Pixel[] pixels, uint width, uint height, string path = "img.csv"){
        string line = "";
        string pixel;
        Image.Pixel current;
        uint indexCurrent = 0;

        for (uint i = 0; i < height; i++){
            for (uint j = 0; j < width; j++){
                current = pixels[indexCurrent];
                pixel = $"{current.red},{current.green},{current.blue}";
                
                line += pixel;
                if (j != width - 1){
                    line += ";";
                }
                indexCurrent += 1;
            }
            FileManagement.writeLine(path, line);
            line = "";
        }
    }

}
