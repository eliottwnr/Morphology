#ifndef __IMAGE_CALCULATIONS__
#define __IMAGE_CALCULATIONS__

typedef struct Pixel Pixel;
struct Pixel {
     unsigned char red;
     unsigned char green;
     unsigned char blue;
};

unsigned int get_index(unsigned int width, unsigned int height, unsigned int xCoords, unsigned int yCoords);

#endif
