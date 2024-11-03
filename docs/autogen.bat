@echo off
:loop
cls
echo Running DocFxTocGenerator and DocFX Build
DocFxTocGenerator -d .\manual -vs
docfx build --serve

echo.
echo Press Enter to run again or Ctrl + C to exit.
pause >nul

goto loop
