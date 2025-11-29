namespace Controllers;

using Models;
using Services;

public class MainController {
    private Kernel kernel;

    private ViewController viewController;

    private const uint DEFAULT_KERNEL_WIDTH = 3;
    private const uint DEFAULT_KERNEL_HEIGHT = 3;
    private const uint DEFAULT_IMAGE_WIDTH = 10;
    private const uint DEFAULT_IMAGE_HEIGHT = 10;


    public MainController(ViewController vc){
        this.viewController = vc;

        // default image and kernel
        Image img = new Image(DEFAULT_IMAGE_WIDTH, DEFAULT_IMAGE_HEIGHT);
        this.kernel = new Kernel(DEFAULT_KERNEL_WIDTH, DEFAULT_KERNEL_HEIGHT, img);

        byte[] values = {255, 255, 255};
        this.kernel.img.setValues(2, 3, values);
        for (uint i = 0; i < this.kernel.height; i++){
            for (uint j = 0; j < this.kernel.width; j++){
                this.kernel.setValues(j, i, values);
            }
        }
    }

    /// <summary>
    /// Returns a new Models.Image based on input width and height
    /// </summary>
    public Image createImage(){
        uint newImageWidth, newImageHeight;
        try {
            newImageWidth = this.viewController.getNewImageWidth();
            newImageHeight = this.viewController.getNewImageHeight();
            Kernel.validateWidth(this.kernel.width, newImageWidth);
            Kernel.validateHeight(this.kernel.width, newImageHeight);
            return new Image(newImageWidth, newImageHeight);
        }
        catch (ArgumentOutOfRangeException){
            this.viewController.displaySetError();
            return this.createImage();
        }
    }

    /// <summary>
    /// Returns a new Models.Kernel based on input width and height
    /// </summary>
    public Kernel createKernel(Image img){
        try {
            return new Kernel(this.viewController.getNewKernelWidth(), this.viewController.getNewKernelHeight(), img);
        }
        catch (ArgumentOutOfRangeException){
            // while given width and height aren't valid 
            this.viewController.displaySetError();
            return this.createKernel(img);
        }
    }

    public void mainLoop(){
        bool quit = false;
        uint[] userChoice;

        while (!quit){
            userChoice = this.viewController.getMainMenuChoice();

            switch (userChoice[0]){ // main menu choice
                case 1:
                    this.imageMenu(userChoice[1]);
                    break;

                case 2:
                    this.kernelMenu(userChoice[1]);
                    break;

                case 3:
                    this.morphologyMenu(userChoice[1]);
                    break;

                case 4:
                    quit = true;
                    break;

                default: // already treated in this.viewController.getMainMenuChoice() method
                    break;
            }
        }
    }

    public void imageMenu(uint userChoice){
        switch (userChoice){
            case 1:
                this.kernel.img = this.createImage();
                break;

            case 2: 
                this.viewController.displayImage(this.kernel.img);
                break;

            default:
                break;
        }
    }

    public void kernelMenu(uint userChoice){
        switch (userChoice){
            case 1:
                this.kernel = this.createKernel(this.kernel.img);
                break;

            case 2: 
                this.viewController.displayImage(this.kernel);
                break;

            default:
                break;
        }
    }

    public void morphologyMenu(uint userChoice){
        switch (userChoice){
            case 1:
                this.viewController.displayImage(CalculationsService.average(this.kernel));
                break;

            default:
                break;
        }
    }
}
