#!/bin/bash 

console=0
navigateur=0
cheminImage=""
commande="dotnet run"

if [ $# -lt 1 -o $# -gt 3 ]; then
    echo "Utilisation: $(basename $0) [-t, -c <chemin_vers_csv>]" 1>&2
    exit 1
fi

while [ $# -gt 0 ]; do
    if [ "$1" = "-t" ]; then
        console=1

    elif [ "$1" = "-c" ]; then 
        if [ $# -le 1 ]; then
            echo "Utilisation: -c <chemin_vers_csv>" 1>&2
            exit 1
        fi

        navigateur=1
        shift
        cheminImage=$1
    fi
    shift
done

if [ $console -eq 1 ]; then
    commande="$commande -term"
fi 

if [ $navigateur -eq 1 ]; then
    commande="$commande -csv $cheminImage"
    echo "" > $cheminImage # efface le contenu du fichier .csv (ou créée un fichier vide)
fi

eval $commande

if [ $navigateur -eq 1 ]; then 
    python Affichage/Fichier/afficheCsv.py $cheminImage
    read -p "Supprimer le fichier .csv ? [O/n] " supprimeCSV
fi

if [ "$supprimeCSV" = "O" -o "$supprimeCSV" = "o" -o "$supprimeCSV" = "Oui" -o "$supprimeCSV" = "oui" ]; then
    rm $cheminImage
fi
