#ifndef __IMAGE_CALCULATIONS__
#define __IMAGE_CALCULATIONS__

typedef struct Pixel Pixel;
struct Pixel {
     unsigned char red;
     unsigned char green;
     unsigned char blue;
};

unsigned int get_index(unsigned int width, unsigned int height, unsigned int xCoords, unsigned int yCoords);

void averaging(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output);
void dilating(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output);
void eroding(Pixel* source, unsigned int source_width, unsigned int source_height, Pixel* kernel, unsigned int kernel_width, unsigned int kernel_height, Pixel* output);

#endif
