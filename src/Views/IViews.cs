namespace Views;

using Models;

public interface IViews {
    public void printImage(Image img);

    public void printMenu();
    public void printPrompt();

    public void printPrintError();
    public void printInvalidInput();
    public void printSetError();
    public void printGetError();

    public string? input();
    public string? inputImageWidth();
    public string? inputImageHeight();
    public string? inputKernelWidth();
    public string? inputKernelHeight();
    public string? quitPreview();
}
