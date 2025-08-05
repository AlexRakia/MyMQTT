
using Newtonsoft.Json;
using System;
using System.Text;
using System.Threading;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace Simple_MQTT
{
	internal class MqttClientExample
	{
		private MqttClient _mqttClient;
		private string _clientId;

		public void Run()
		{
			// Generate unique client ID
			_clientId = "CSharpClient_" + Guid.NewGuid().ToString();

			try
			{
				// Create MQTT client
				_mqttClient = new MqttClient("broker.hivemq.com", 1883, false, null, null, MqttSslProtocols.None);
				//_mqttClient = new MqttClient("127.0.0.1", 1883, false, null, null, MqttSslProtocols.None);

				// Set up event handlers
				_mqttClient.MqttMsgPublishReceived += OnMessageReceived;
				_mqttClient.ConnectionClosed += OnConnectionClosed;

				// Connect to broker
				Console.WriteLine("Connecting to MQTT broker...");
				byte result = _mqttClient.Connect(_clientId);

				if (result == MqttMsgConnack.CONN_ACCEPTED)
				{
					Console.WriteLine("Connected to MQTT broker successfully!");

					// Subscribe to topics
					SubscribeToTopics();

					// Publish some messages
					PublishMessages();

					// Keep the application running
					Console.WriteLine("Press any key to exit...");
					Console.ReadKey();
				}
				else
				{
					Console.WriteLine($"Connection failed with code: {result}");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
			}
			finally
			{
				if (_mqttClient != null && _mqttClient.IsConnected)
				{
					_mqttClient.Disconnect();
				}
			}
		}

		private void SubscribeToTopics()
		{
			string[] topics = { "home/temperature", "home/humidity", "sensors/+/status" };
			byte[] qosLevels = { MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE,
							MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE,
							MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE };

			_mqttClient.Subscribe(topics, qosLevels);
			Console.WriteLine("Subscribed to topics");
		}

		private void PublishMessages()
		{
			// Publish temperature reading
			string tempTopic = "home/temperature";
			string tempPayload = "23.5";
			_mqttClient.Publish(tempTopic, Encoding.UTF8.GetBytes(tempPayload),
							   MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE, true);
			Console.WriteLine("Published temperature: 23.5°C");

			// Wait a bit between messages
			Thread.Sleep(1000);

			// Publish humidity reading
			string humidityTopic = "home/humidity";
			string humidityPayload = "65";
			_mqttClient.Publish(humidityTopic, Encoding.UTF8.GetBytes(humidityPayload),
							   MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE, false);
			Console.WriteLine("Published humidity: 65%");

			Thread.Sleep(1000);

			// Publish JSON payload
			var sensorData = new
			{
				deviceId = "sensor001",
				timestamp = DateTime.UtcNow,
				temperature = 24.1,
				humidity = 58,
				battery = 85
			};

			string jsonPayload = JsonConvert.SerializeObject(sensorData);
			string jsonTopic = "sensors/sensor001/data";
			_mqttClient.Publish(jsonTopic, Encoding.UTF8.GetBytes(jsonPayload),
							   MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
			Console.WriteLine($"Published JSON data: {jsonPayload}");

			Thread.Sleep(1000);

			// Publish with custom properties
			PublishSensorStatus("sensor001", "online");
			PublishSensorStatus("sensor002", "offline");
		}

		private void PublishSensorStatus(string sensorId, string status)
		{
			string topic = $"sensors/{sensorId}/status";
			string payload = status;

			_mqttClient.Publish(topic, Encoding.UTF8.GetBytes(payload),
							   MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE, true);
			Console.WriteLine($"Published {sensorId} status: {status}");
		}

		private void OnMessageReceived(object sender, MqttMsgPublishEventArgs e)
		{
			string topic = e.Topic;
			string payload = Encoding.UTF8.GetString(e.Message);

			Console.WriteLine($"Received message:");
			Console.WriteLine($"  Topic: {topic}");
			Console.WriteLine($"  Payload: {payload}");
			Console.WriteLine($"  QoS: {e.QosLevel}");
			Console.WriteLine($"  Retain: {e.Retain}");
			Console.WriteLine();

			// Handle specific topics
			HandleReceivedMessage(topic, payload);
		}

		private void HandleReceivedMessage(string topic, string payload)
		{
			try
			{
				switch (topic)
				{
					case "home/temperature":
						if (double.TryParse(payload, out double temperature))
						{
							Console.WriteLine($"Temperature reading: {temperature}°C");
							if (temperature > 30)
							{
								Console.WriteLine("⚠️ High temperature alert!");
							}
						}
						break;

					case "home/humidity":
						if (int.TryParse(payload, out int humidity))
						{
							Console.WriteLine($"Humidity reading: {humidity}%");
							if (humidity < 30)
							{
								Console.WriteLine("⚠️ Low humidity alert!");
							}
						}
						break;

					default:
						if (topic.StartsWith("sensors/") && topic.EndsWith("/data"))
						{
							// Try to parse JSON sensor data
							try
							{
								dynamic sensorData = JsonConvert.DeserializeObject(payload);
								Console.WriteLine($"Sensor {sensorData.deviceId} - Temp: {sensorData.temperature}°C, " +
												$"Humidity: {sensorData.humidity}%, Battery: {sensorData.battery}%");
							}
							catch
							{
								Console.WriteLine("Could not parse sensor JSON data");
							}
						}
						else if (topic.StartsWith("sensors/") && topic.EndsWith("/status"))
						{
							string sensorId = topic.Split('/')[1];
							Console.WriteLine($"Sensor {sensorId} is {payload}");
						}
						break;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error handling message: {ex.Message}");
			}
		}

		private void OnConnectionClosed(object sender, EventArgs e)
		{
			Console.WriteLine("Connection to MQTT broker closed");
		}
	}

}
