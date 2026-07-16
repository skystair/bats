@echo off
md _code
cd _code
md sys
md lib
md bsp
md device
md func
echo.>main.c
echo #include "config.h" >> main.c
echo.>>main.c
echo.>>main.c
echo.>>main.c
echo.>>main.c
echo.>>main.c
echo int main(void){ >> main.c
echo.>>main.c
echo 	while(1){ >> main.c
echo.>>main.c
echo 	} >> main.c
echo } >> main.c
echo.>config.h
echo #ifndef __config_h__ > config.h
echo #define __config_h__ >> config.h
echo.>>config.h
echo.>>config.h
echo #endif >> config.h