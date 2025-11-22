namespace Controllers;

using Views;
using Models;

public class ImageController {
    private IViews view;
    private Image img;

    /// <summary>
    /// Creates a new ImageController 
    /// </summary>
    /// <param name="v">The Views.IViews to use</param>
    /// <param name="i">The Models.Image to use</param>
    public ImageController(IViews v, Image i){
        this.view = v;
        this.img = i;
    }

    /// <summary>
    /// Sets the used Views.IViews to use
    /// </summary>
    /// <param name="v">The Views.IViews to use</param>
    public void setView(IViews v){
        this.view = v;
    }

    /// <summary>
    /// Sets the used Models.Image to use
    /// </summary>
    /// <param name="i">The Models.Image to use</param>
    public void setImage(Image i){
        this.img = i;
    }

    /// <summary>
    /// Displays the full image, or an error message if not possible
    /// </summary>
    public void displayImage(){
        try {
            this.view.printImage(this.img);
        }
        catch (ArgumentOutOfRangeException){
            this.view.printPrintError();
        }
    }
}
