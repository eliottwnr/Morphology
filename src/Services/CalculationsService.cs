namespace Services;

using System.Runtime.InteropServices;
using Models;

public class CalculationsService {
    /// <summary>
    /// Calls lib_calculations.so averaging function that returns an array of Pixels 
    /// </summary>
    /// <param name="image">Image to average</param>
    /// <param name="image_width">The width of <paramref name="image"/></param>
    /// <param name="image_height">The height of <paramref name="image"/></param>
    /// <param name="kernel">The kernel to work with</param>
    /// <param name="kernel_width">The width of <paramref name="kernel"/></param>
    /// <param name="kernel_height">The height of <paramref name="kernel"/></param>
    /// <param name="output">The image averaged</param>
    [DllImport("Libraries/Calculations/lib_calculations.so", CallingConvention = CallingConvention.Cdecl)]
    private static extern void averaging([In] Image.Pixel[] image, uint image_width, uint image_height, [In] Image.Pixel[] kernel, uint kernel_width, uint kernel_height, [Out] Image.Pixel[] output);

    /// <summary>
    /// Applies averaging to <paramref name="kernel"/> image 
    /// and returns a new Image
    /// </summary>
    /// <param name="kernel">Kernel and image to work with</param>
    public static Image average(Kernel kernel){
        Image processed = new Image(kernel.img.width, kernel.img.height);

        averaging(kernel.img.getImg(), kernel.img.width, kernel.img.height, kernel.getImg(), kernel.width, kernel.height, processed.getImg());

        return processed;
    }

    /// <summary>
    /// Calls lib_calculations.so dilating function that returns an array of Pixels 
    /// </summary>
    /// <param name="image">Image to dilate</param>
    /// <param name="image_width">The width of <paramref name="image"/></param>
    /// <param name="image_height">The height of <paramref name="image"/></param>
    /// <param name="kernel">The kernel to work with</param>
    /// <param name="kernel_width">The width of <paramref name="kernel"/></param>
    /// <param name="kernel_height">The height of <paramref name="kernel"/></param>
    /// <param name="output">The image dilated</param>
    [DllImport("Libraries/Calculations/lib_calculations.so", CallingConvention = CallingConvention.Cdecl)]
    private static extern void dilating([In] Image.Pixel[] image, uint image_width, uint image_height, [In] Image.Pixel[] kernel, uint kernel_width, uint kernel_height, [Out] Image.Pixel[] output);

    /// <summary>
    /// Applies dilation to <paramref name="kernel"/> image 
    /// and returns a new Image
    /// </summary>
    /// <param name="kernel">Kernel and image to work with</param>
    public static Image dilate(Kernel kernel){
        Image processed = new Image(kernel.img.width, kernel.img.height);

        dilating(kernel.img.getImg(), kernel.img.width, kernel.img.height, kernel.getImg(), kernel.width, kernel.height, processed.getImg());

        return processed;
    }

    /// <summary>
    /// Calls lib_calculations.so eroding function that returns an array of Pixels 
    /// </summary>
    /// <param name="image">Image to erode</param>
    /// <param name="image_width">The width of <paramref name="image"/></param>
    /// <param name="image_height">The height of <paramref name="image"/></param>
    /// <param name="kernel">The kernel to work with</param>
    /// <param name="kernel_width">The width of <paramref name="kernel"/></param>
    /// <param name="kernel_height">The height of <paramref name="kernel"/></param>
    /// <param name="output">The image eroded</param>
    [DllImport("Libraries/Calculations/lib_calculations.so", CallingConvention = CallingConvention.Cdecl)]
    private static extern void eroding([In] Image.Pixel[] image, uint image_width, uint image_height, [In] Image.Pixel[] kernel, uint kernel_width, uint kernel_height, [Out] Image.Pixel[] output);

    /// <summary>
    /// Applies erosion to <paramref name="kernel"/> image 
    /// and returns a new Image
    /// </summary>
    /// <param name="kernel">Kernel and image to work with</param>
    public static Image erode(Kernel kernel){
        Image processed = new Image(kernel.img.width, kernel.img.height);

        eroding(kernel.img.getImg(), kernel.img.width, kernel.img.height, kernel.getImg(), kernel.width, kernel.height, processed.getImg());

        return processed;
    }
}
