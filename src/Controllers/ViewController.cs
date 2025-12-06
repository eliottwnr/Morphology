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
            this.view.quitPreview();
        }
        catch (ArgumentOutOfRangeException){
            this.view.printPrintError();
        }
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
    public uint[] getMainMenuChoice(){
        string? input;

        bool validInputMainMenu = false;
        bool validInputSubMenu = true;
        uint[] choice = new uint[2];

        string[] validMenu = {"1.1", "1.2", "2.1", "2.2", "3.1", "3.2", "3.3", "4"};
        bool menuExists = false;

        this.view.printMenu();

        do {
            this.view.printPrompt();
            input = this.view.input();

            if (input != null){
                menuExists = (validMenu.Contains(input));
                // parse 1st and 3rd elements of the input into main menu and submenu choice (choice[0] and choice[1])
                if (input.Length >= 1){
                    validInputMainMenu = uint.TryParse(input[0].ToString(), out choice[0]); 
                }
                if (input.Length == 3){
                    validInputSubMenu = uint.TryParse(input[2].ToString(), out choice[1]);
                }
            }

            if (input == null || !validInputMainMenu || !validInputSubMenu || !menuExists){
                this.view.printInvalidInput();
            }
        } while (input == null || !validInputMainMenu || !validInputSubMenu || !menuExists);

        return choice;
    }

    /// <summary>
    /// Displays a set error 
    /// </summary>
    public void displaySetError(){
        this.view.printSetError();
    }
}
