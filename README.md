# Videojuego
Proyecto videojuego
Como pasar el proyecto a Unity:
 Al abrir Unity hay una opción para agregar un proyecto desde el disco, se encuentra al lado del boton para ctear un nuevo proyecto.
si es necesario te pedirá descargar la versión con la que se creo el proyecto.

----------------------------------
Revisar cambios
----------------------------------
Revisar el estado actual

1. Antes de descargar o subir cambios, revisa qué archivos tienes modificados o pendientes:
    > git status

2. . Revisar el estado actual
   Caso A: Antes de descargar o subir cambios, revisa qué archivos tienes modificados o pendientes:
    > git status
   Caso B: Tienes cambios locales y aún no quieres hacer commit Guarda tus cambios temporalmente, descarga lo nuevo y vuelve a aplicarlos:
    > git stash
    > git pull origin main
    > git stash pop
   Caso C: Tienes cambios locales y prefieres guardarlos antes en un commit
    > git add .
    > git commit -m "Descripción de tus cambios"
    > git pull origin main

3. Si ocurre un conflicto al hacer git pull o git stash pop
   Ejecuta git status para ver qué archivos dicen both modified.
   Abre esos archivos (o resuélvelos en Unity / VS Code), elige qué versión conservar y asegúrate de que no queden marcas como <<<<<<<, =======, >>>>>>>.
   Marca el conflicto como resuelto y termina el merge:
    > git add .
    > git commit -m "Resuelve conflictos con origin/main

4. Cuandoo termines de trabajar y ya hayas actualizado con git pull origin main:
    git status
    git add .
    git commit -m "Descripción clara de lo que agregaste o cambiaste"
    git push origin main


