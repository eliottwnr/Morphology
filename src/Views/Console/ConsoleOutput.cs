namespace Views;

using Models;

public partial class Console : IViews {
    /// <summary>
    /// Prints given R, G, B values
    /// </summary>
    /// <param name="red">Red value</param>
    /// <param name="green">Green value</param>
    /// <param name="blue">Blue value</param>
    private void printRGB(byte red, byte green, byte blue){
        System.Console.Write($"({red}, {green}, {blue})");
    }

    /// <summary>
    /// Prints given image
    /// </summary>
    /// <param name="img">Models.Image object to be displayed</param>
    public void printImage(Image img){
        uint x, y;

        for (y = 0; y < img.height; y++){
            for (x = 0; x < img.width; x++){
                this.printRGB(img.getRedValue(x, y), img.getGreenValue(x, y), img.getBlueValue(x, y));
                System.Console.Write(" ");
            }
            System.Console.WriteLine();
        }
    }

    /// <summary>
    /// Prints an error message related to image displaying issue
    /// </summary>
    public void printPrintError(){
        System.Console.WriteLine("Error displaying the image...");
    }

    /// <summary>
    /// Prints an invalid input message
    /// </summary>
    public void printInvalidInput(){
        System.Console.WriteLine("Invalid input !");
    }

    /// <summary>
    /// Prints a set value error
    /// </summary>
    public void printSetError(){
        System.Console.WriteLine("Unable to set value !");
    }

    /// <summary>
    /// Prints a get value error
    /// </summary>
    public void printGetError(){
        System.Console.WriteLine("Unable to get value !");
    }

    /// <summary> 
    /// Clears the console
    /// </summary>
    private void clearConsole(){
        System.Console.Clear();
    }

    /// <summary>
    /// Prints the menu
    /// </summary>
    public void printMenu(){
        this.clearConsole();

        System.Console.WriteLine("-- Main menu --\n");

        System.Console.WriteLine("1. Manage images");
        System.Console.WriteLine("\t1. Create");
        System.Console.WriteLine("\t2. Display");
        System.Console.WriteLine("2. Manage kernels");
        System.Console.WriteLine("\t1. Create");
        System.Console.WriteLine("\t2. Display");
        System.Console.WriteLine("3. Apply morphology");
        System.Console.WriteLine("\t1. Averaging");
        System.Console.WriteLine("\t2. Dilating");
        System.Console.WriteLine("\t3. Eroding");
        System.Console.WriteLine("4. Quit");
    }

    /// <summary>
    /// Prints a prompt
    /// </summary>
    public void printPrompt(){
        System.Console.Write("--> ");
    }
}
