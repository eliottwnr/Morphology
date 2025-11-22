namespace Views;

using Models;

public interface IViews {
    public void printImage(Image img);

    public void printPrintError();
    public void printInvalidInput();

    public string? inputImageWidth();
    public string? inputImageHeight();
}
