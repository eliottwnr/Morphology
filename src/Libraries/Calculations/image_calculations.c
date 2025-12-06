#include <stdbool.h>

#include "image_calculations.h"

// Returns 1D coordinate of flattened 2D array
unsigned int get_index(unsigned int width, unsigned int height, unsigned int xCoords, unsigned int yCoords){
    return (yCoords * width + xCoords);
}

// Image averaging of source using kernel and placed in output
void averaging(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output){
    // output's dimensions (width and height) are the same as source's
    unsigned int x_source, y_source, x_kernel, y_kernel;
    
    unsigned int half_kernel_width = kernel_width / 2;
    unsigned int half_kernel_height = kernel_height / 2;

    unsigned long current_pixel_red, current_pixel_green, current_pixel_blue; // values will be bigger than 255
    unsigned int current_output_index, current_source_index, current_kernel_index;

    unsigned long kernel_size = kernel_width * kernel_height;

    for (y_source = half_kernel_height; y_source < (source_height - half_kernel_height); y_source++){
        for (x_source = half_kernel_width; x_source < (source_width - half_kernel_width); x_source++){
            current_pixel_red = 0;
            current_pixel_green = 0;
            current_pixel_blue = 0;

            for (y_kernel = 0; y_kernel < kernel_height; y_kernel++){
                for (x_kernel = 0; x_kernel < kernel_width; x_kernel++){
                    current_kernel_index = get_index(kernel_width, kernel_height, x_kernel, y_kernel);
                    // output and source have the same dimensions
                    current_source_index = get_index(source_width, source_height, (x_source - half_kernel_width) + x_kernel, (y_source - half_kernel_height) + y_kernel); 

                    current_pixel_red += kernel[current_kernel_index].red * source[current_source_index].red;
                    current_pixel_green += kernel[current_kernel_index].green * source[current_source_index].green;
                    current_pixel_blue += kernel[current_kernel_index].blue * source[current_source_index].blue;
                }
            }
            current_pixel_red /= kernel_size;
            current_pixel_green /= kernel_size;
            current_pixel_blue /= kernel_size;

            current_output_index = get_index(source_width, source_height, x_source, y_source);
            output[current_output_index].red = (unsigned char) current_pixel_red;
            output[current_output_index].green = (unsigned char) current_pixel_green;
            output[current_output_index].blue = (unsigned char) current_pixel_blue;
        }
    }
}

// Image dilation  of source using kernel and placed in output
void dilating(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output){
    // output's dimensions (width and height) are the same as source's
    unsigned int x_source, y_source, x_kernel, y_kernel;
    
    unsigned int half_kernel_width = kernel_width / 2;
    unsigned int half_kernel_height = kernel_height / 2;

    unsigned int current_output_index, current_source_index, current_kernel_index;

    unsigned long kernel_size = kernel_width * kernel_height;

    unsigned int maximum = 0;
    unsigned int maximum_index = 0; 
    unsigned int pixel_values_sum;

    for (y_source = half_kernel_height; y_source < (source_height - half_kernel_height); y_source++){
        for (x_source = half_kernel_width; x_source < (source_width - half_kernel_width); x_source++){
            maximum = 0;
            maximum_index = 0;

            for (y_kernel = 0; y_kernel < kernel_height; y_kernel++){
                for (x_kernel = 0; x_kernel < kernel_width; x_kernel++){
                    // output and source have the same dimensions
                    current_source_index = get_index(source_width, source_height, (x_source - half_kernel_width) + x_kernel, (y_source - half_kernel_height) + y_kernel); 

                    pixel_values_sum = source[current_source_index].red + source[current_source_index].green + source[current_source_index].blue;
                    if (pixel_values_sum > maximum){
                        maximum = pixel_values_sum;
                        maximum_index = current_source_index;
                    }
                }
            }
            current_output_index = get_index(source_width, source_height, x_source, y_source);
            output[current_output_index].red = source[maximum_index].red;
            output[current_output_index].green = source[maximum_index].green;
            output[current_output_index].blue = source[maximum_index].blue;
        }
    }
}

// Image erosion of source using kernel and placed in output
void eroding(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output){
    // output's dimensions (width and height) are the same as source's
    unsigned int x_source, y_source, x_kernel, y_kernel;
    
    unsigned int half_kernel_width = kernel_width / 2;
    unsigned int half_kernel_height = kernel_height / 2;

    unsigned int current_output_index, current_source_index, current_kernel_index;

    unsigned long kernel_size = kernel_width * kernel_height;

    unsigned int minimum = 0;
    unsigned int minimum_index = 0; 
    unsigned int pixel_values_sum;

    for (y_source = half_kernel_height; y_source < (source_height - half_kernel_height); y_source++){
        for (x_source = half_kernel_width; x_source < (source_width - half_kernel_width); x_source++){
            minimum = 0;
            minimum_index = 0;

            for (y_kernel = 0; y_kernel < kernel_height; y_kernel++){
                for (x_kernel = 0; x_kernel < kernel_width; x_kernel++){
                    // output and source have the same dimensions
                    current_source_index = get_index(source_width, source_height, (x_source - half_kernel_width) + x_kernel, (y_source - half_kernel_height) + y_kernel); 

                    pixel_values_sum = source[current_source_index].red + source[current_source_index].green + source[current_source_index].blue;
                    if (pixel_values_sum < minimum){
                        minimum = pixel_values_sum;
                        minimum_index = current_source_index;
                    }
                }
            }
            current_output_index = get_index(source_width, source_height, x_source, y_source);
            output[current_output_index].red = source[minimum_index].red;
            output[current_output_index].green = source[minimum_index].green;
            output[current_output_index].blue = source[minimum_index].blue;
        }
    }
}
