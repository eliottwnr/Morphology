namespace Controllers;

using Views;
using Models;

public class ViewController {
    private IViews view;

    /// <summary>
    /// Creates a new ImageController 
    /// </summary>
    /// <param name="v">The Views.IViews to use</param>
    public ViewController(IViews v){
        this.view = v;
    }

    /// <summary>
    /// Sets the used Views.IViews to use
    /// </summary>
    /// <param name="v">The Views.IViews to use</param>
    public void setView(IViews v){
        this.view = v;
    }

    /// <summary>
    /// Displays the full image, or an error message if not possible
    /// </summary>
    /// <param name="img">Image to be displayed</param>
    public void displayImage(Image img){
        try {
            this.view.printImage(img);
        }
        catch (ArgumentOutOfRangeException){
            this.view.printPrintError();
        }
    }

    /// <summary>
    /// Returns a new Models.Image based on input width and height
    /// </summary>
    public Image createImage(){
        return new Image(getNewImageWidth(), getNewImageHeight());
    }

    /// <summary>
    /// Gets the user input and return the image's width
    /// </summary>
    public uint getNewImageWidth(){
        string? input;
        bool validInput;
        uint width;

        do {
            input = this.view.inputImageWidth();
            validInput = uint.TryParse(input, out width);

            if (!validInput){
                this.view.printInvalidInput();
            }
        } while (!validInput);

        return width;
    }

    /// <summary>
    /// Gets the user input and return the image's height
    /// </summary>
    public uint getNewImageHeight(){
        string? input;
        bool validInput;
        uint height;

        do {
            input = this.view.inputImageHeight();
            validInput = uint.TryParse(input, out height);

            if (!validInput){
                this.view.printInvalidInput();
            }
        } while (!validInput);

        return height;
    }

    /// <summary>
    /// Returns a new Models.Kernel based on input width and height
    /// </summary>
    public Kernel createKernel(Image img){
        try {
            return new Kernel(getNewKernelWidth(), getNewKernelHeight(), img);
        }
        catch (ArgumentOutOfRangeException){
            // while given width and height aren't valid 
            this.view.printSetError();
            return this.createKernel(img);
        }
    }

    /// <summary>
    /// Gets the user input and return the kernel's width 
    /// </summary>
    public uint getNewKernelWidth(){
        string? input;
        bool validInput;
        uint width;

        do {
            input = this.view.inputKernelWidth();
            validInput = uint.TryParse(input, out width);
            
            if (!validInput){
                this.view.printInvalidInput();
            }
        } while (!validInput);

        return width;
    }

    /// <summary>
    /// Gets the user input and return the kernel's height 
    /// </summary>
    public uint getNewKernelHeight(){
        string? input;
        bool validInput;
        uint height;

        do {
            input = this.view.inputKernelHeight();
            validInput = uint.TryParse(input, out height);
            
            if (!validInput){
                this.view.printInvalidInput();
            }
        } while (!validInput);

        return height;
    }

    /// <summary>
    /// Gets the user's main menu choice
    /// </summary>
    public uint getMainMenuChoice(){
        string? input;
        bool validInput;
        uint choice;

        this.view.printMenu();

        do {
            this.view.printPrompt();
            input = this.view.input();
            validInput = uint.TryParse(input, out choice);

            if (!validInput || choice < 1 || choice > 4){
                this.view.printInvalidInput();
            }
        } while (!validInput || choice < 1 || choice > 4);

        return choice;
    }

    /// <summary>
    /// Displays a set error 
    /// </summary>
    public void displaySetError(){
        this.view.printSetError();
    }
}
