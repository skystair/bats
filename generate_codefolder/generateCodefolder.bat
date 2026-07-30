@echo off
if not exist _app md _app
cd _app
if not exist bsp md bsp
if not exist com md com
if not exist dev md dev
if not exist func md func
if not exist lib md lib
if not exist sys md sys
if exist main.c goto :skip_main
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
:skip_main
if exist config.h goto :skip_config
echo.>config.h
echo #ifndef __config_h__ > config.h
echo #define __config_h__ >> config.h
echo.>>config.h
echo.>>config.h
echo #endif >> config.h
:skip_config
