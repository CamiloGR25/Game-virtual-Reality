# Game-virtual-Reality — VR Room

Juego de realidad virtual hecho en **Unity 2022.3.52f1** (URP + XR Interaction Toolkit 2.6 + OpenXR) para visores Meta Quest / Android.

Escenas del build: `Castillo` → `Juego` → `GameOver`.

## Descargar y jugar
⬇️ **[Descargar VRRoom-v2.3.apk](https://github.com/CamiloGR25/Game-virtual-Reality/releases/latest)** desde la página de Releases (también está en [`Builds/`](Builds/VRRoom-v2.3.apk) vía Git LFS).

1. Activa el **modo desarrollador** en tu Quest.
2. Conéctalo al PC e instala el APK con [SideQuest](https://sidequestvr.com/) o con `adb install VRRoom-v2.3.apk`.
3. En el visor: *Biblioteca → Fuentes desconocidas → VR Room*.

## Abrir el proyecto
Este repositorio usa **Git LFS** para texturas, modelos, audio y el APK:

```bash
git lfs install
git clone https://github.com/CamiloGR25/Game-virtual-Reality.git
```

Ábrelo desde Unity Hub con la versión **2022.3.52f1** (con el módulo Android). La carpeta `Library/` no se sube: Unity la regenera al abrir el proyecto la primera vez.
