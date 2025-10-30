import csv 
import numpy as np 
from PIL import Image
import sys

def lireCsv(chemin): 
    donnees = []
    with open(chemin, newline="") as fichier:
        reader = csv.reader(fichier)
        for ligne in reader:
            if ligne: # si c'est pas EOF
                donnees.append([float(valeur) for valeur in ligne])

    tab = np.array(donnees, dtype=np.float32)
    tab = (tab * 255).astype(np.uint8)

    return tab

def afficherImage(chemin):
    image = Image.fromarray(lireCsv(chemin))
    image.show()

if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(f"Utilisation: {sys.argv[0]} <chemin_vers_csv>")
        sys.exit(1)
    
    cheminVersCsv = sys.argv[1]
    afficherImage(cheminVersCsv)
