#include "image_calculations.h"

unsigned int get_index(unsigned int width, unsigned int height, unsigned int xCoords, unsigned int yCoords){
    return (yCoords * width + xCoords);
}
