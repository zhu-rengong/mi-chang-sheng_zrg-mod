@echo off
set nextProjectDir=D:\Program Files (x86)\Steam\steamapps\common\觅长生\本地Mod测试\zrgMod\plugins\Next
set target=.\NextProject
if exist "%target%" (
    rmdir /s /q "%target%"
)
xcopy /i /e /y "%nextProjectDir%" "%target%"