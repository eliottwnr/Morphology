using Models;
using Controllers;

public class Program {
    public static void Main(){
        Image img = new Image(10, 10);

        Views.Console view = new Views.Console();

        ViewController controller = new ViewController(view);

        byte[] values = {255, 128, 0};
        img.setValues(2, 1, values);

        controller.displayImage(img);
    }
}
