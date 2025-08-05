@echo off
setlocal
Set ContatinerName=Mosquito

docker run -it -d --name mosquitto -p 1883:1883 -p 9001:9001 eclipse-mosquitto

rem docker run -it -d --name mosquitto -p 1883:1883 -p 9001:9001 -v S:\\My-GitHub\\MyMQTT\\Docker\\config:/mosquitto/config -v S:\\My-GitHub\\MyMQTT\\Docker\\\data:/mosquitto/data -v S:\\My-GitHub\\MyMQTT\\Docker\\\log:/mosquitto/log eclipse-mosquitto

timeout 5