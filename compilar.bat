@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo No se encontro el compilador de .NET Framework.
  goto error
)
if not exist salida\x86 mkdir salida\x86
if not exist salida\x64 mkdir salida\x64

for %%P in (x86 x64) do (
  echo.
  echo Compilando version %%P...
  "%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /platform:%%P /lib:"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\WPF" /out:salida\%%P\RuletaDesafiosLocos.exe /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Speech.dll /r:PresentationCore.dll /r:WindowsBase.dll src\Program.cs
  if errorlevel 1 goto error
)
echo.
echo COMPILACION TERMINADA.
echo Ejecutables: salida\x86 y salida\x64
if "%1"=="" pause
exit /b 0

:error
echo.
echo ERROR: No se pudo compilar. Revisa el mensaje anterior.
if "%1"=="" pause
exit /b 1
