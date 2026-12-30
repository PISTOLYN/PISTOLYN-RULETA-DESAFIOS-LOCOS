@echo off
cd /d "%~dp0"
set F=%WINDIR%\Microsoft.NET\Framework\v4.0.30319
if not exist salida\x86 mkdir salida\x86
if not exist salida\x64 mkdir salida\x64
for %%P in (x86 x64) do (
  "%F%\csc.exe" /nologo /codepage:65001 /target:winexe /optimize /platform:%%P /out:salida\%%P\RuletaDesafiosLocos.exe /lib:"%F%\WPF" /r:System.Speech.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll src\Program.cs || goto error
)
echo LISTO. Los programas estan en la carpeta "salida".
if "%1"=="" pause
exit /b 0
:error
echo ERROR al compilar. Toma una foto de este mensaje.
if "%1"=="" pause
exit /b 1
