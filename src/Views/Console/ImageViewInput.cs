namespace Views.Console;

public partial class ImageView : IViews {
    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputImageWidth(){
        System.Console.Write("Input image width: ");
        return System.Console.ReadLine();
    }

    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputImageHeight(){
        System.Console.Write("Input image height: ");
        return System.Console.ReadLine();
    }
}
