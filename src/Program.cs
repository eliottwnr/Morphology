namespace Main;

using Controllers;

public class Program {
    public static void Main(){
        ViewController viewController = new ViewController(new Views.Console());
        MainController controller = new MainController(viewController);

        controller.mainLoop();
    }
}
