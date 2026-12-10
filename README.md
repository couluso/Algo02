# EXERCICE STRUCTURE DE DONNÉES
## Consignes :
- Utiliser toutes les structures de données qu'on a vu jusqu'à maintenant
	- Tableau
	- Liste
	- File
	- Pile
	- Dictionnaire


- Made by Théo & Lucas

## Ideas :

Jeu coopératif local de gestin d'un IKEA :
Les clients arrivent au guichet et demandent un meuble, le(s) joueur(s) doit(vent) aller chercher les matériaux associés et les poser sur la table de construction puis maintenir un touche pour BUILD le meuble. Une fois fait le client et satisfait, s'en va, et laisse la place au suivant.

- Tableau :
    - Tableau des difficultés des clients (25,50,75,100)
        - Le spawn des clients se fait dans cette ordre là

- Liste :
    - Liste de matériaux :
        - Bois, Acier, Plastique
    - Liste de meubles possibles
        - Chaise, Commode, Table, Armoire

- File :
    - File de clients aléatoires qui s'accumulent

- Pile :
    - Objets portés par le joueur (3 max)
        - Utilise l'objet tout en haut en priorité

- Dictionnaire :
    - Chaise = bois, bois, acier
    - Table = bois, bois, acier, acier
    - Armoire = bois, bois, bois, plastique, acier
    - Commode = bois, bois, plastique, acier
