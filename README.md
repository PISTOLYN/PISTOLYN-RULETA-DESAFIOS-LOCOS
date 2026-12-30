# Ruleta de Castigos - Desafíos Locos

Aplicación de escritorio para Windows 10 y Windows 11, desarrollada en C# con .NET Framework y sin conexión a internet durante su uso.

## Descargar
1. Abre la pestaña **Actions** del repositorio.
2. Entra a la ejecución más reciente del flujo **Build Ruleta Desafios Locos**.
3. En **Artifacts**, descarga **RuletaDesafiosLocos**.
4. Extrae el ZIP. Ejecuta **Instalar-RuletaDesafiosLocos.exe** para instalar, o usa directamente la versión portable de la carpeta **x86** o **x64**.

El instalador selecciona automáticamente la versión adecuada para Windows de 32 o 64 bits. También se incluye el paquete ZIP portable.

## Controles
- **Espacio**: girar (tecla configurable desde Ajustes).
- **M**: abrir el menú de ajustes.
- **F11**: activar o salir de pantalla completa.

## Funciones
- 50 castigos familiares precargados.
- Agregar, editar, borrar castigos (uno por línea).
- Voz local de Windows: activar/desactivar, seleccionar una voz instalada y ajustar velocidad.
- Sonido durante el giro y al terminar; permite seleccionar archivos y ajustar volumen.
- Guarda los cambios en el perfil local de Windows.
- La ruleta funciona sin internet una vez instalada.

## Compilar manualmente
En una computadora Windows con .NET Framework 4.x, ejecuta compilar.bat. Los ejecutables se generan en salida\\x86 y salida\\x64. Para generar el instalador manualmente, instala Inno Setup 6 y abre instalador.iss.

## Compatibilidad y pruebas
La compilación automatizada usa Windows Server 2022 y genera ejecutables x86/x64 más el instalador. Esto confirma la compilación en el entorno de GitHub Actions, pero no sustituye la prueba manual en equipos físicos con Windows 10 y Windows 11.

Lista de verificación recomendada:
- [ ] Instalar y abrir en Windows 10 de 32 bits.
- [ ] Instalar y abrir en Windows 10 de 64 bits.
- [ ] Instalar y abrir en Windows 11 de 64 bits.
- [ ] Girar varias veces y comprobar que el castigo anunciado coincide con el indicador.
- [ ] Probar voz instalada en español y el control de velocidad.
- [ ] Probar sonidos WAV/MP3 y sus volúmenes.
- [ ] Cambiar la tecla de giro y comprobar M y F11.
- [ ] Cerrar y volver a abrir para confirmar que los ajustes se conservaron.

## Datos y configuración
Los ajustes se guardan en %LOCALAPPDATA%\\DesafiosLocos\\ruleta.xml.
