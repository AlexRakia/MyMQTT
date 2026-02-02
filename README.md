# MQTT Server Setup

## Prerequisites

First, run the MQTT Server Broker if you don't have it running already. Here is a Dockerized version of it.

## Installation Steps

Navigate to the Docker directory:
```bash
cd Docker
```

## Running the MQTT Broker

You have two options to start the MQTT broker:

### Option 1: Using Run-MQTT.bat

Run the batch file:
```bash
Run-MQTT.bat
```

This executes:
```bash
docker run -it -d --name mosquitto -p 1883:1883 -p 9001:9001 eclipse-mosquitto
```

### Option 2: Using Docker Compose

Run the compose batch file:
```bash
Compose.bat
```

This executes:
```bash
docker-compose up -d
pause
```

## Ports

- **1883**: MQTT protocol port
- **9001**: WebSocket port
