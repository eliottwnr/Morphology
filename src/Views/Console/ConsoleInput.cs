namespace Views;

public partial class Console : IViews {
    /// <summary>
    /// General purpose input
    /// </summary>
    public string? input(){
        return System.Console.ReadLine();
    }

    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputImageWidth(){
        System.Console.Write("Input image's width: ");
        return System.Console.ReadLine();
    }

    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputImageHeight(){
        System.Console.Write("Input image's height: ");
        return System.Console.ReadLine();
    }

    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputKernelWidth(){
        System.Console.Write("Input kernel's width: ");
        return System.Console.ReadLine();
    }

    /// <summary>
    /// Prints a prompt and read user input
    /// </summary>
    public string? inputKernelHeight(){
        System.Console.Write("Input kernel's height: ");
        return System.Console.ReadLine();
    }

    public string? quitPreview(){
        System.Console.Write("press any key to quit preview...");
        return System.Console.ReadLine();
    }
}
