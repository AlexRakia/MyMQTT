using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace Simple_MQTT
{
	internal class MqttSubscriber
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

					Console.Write("Provide a topic to consume: ");
					var topic = Console.ReadLine();
					SubscribeToTopics(topic);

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

		private void RunInteractively()
		{
			Thread.Sleep(3000);
			Console.Write("Provide a topic to consume: ");
			var topic = Console.ReadLine();
			SubscribeToTopics(topic);
		}

		private void SubscribeToTopics(string topic = "")
		{
			byte[] qosLevels = {    MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE,
									MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE,
									MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE      };

			string[] topics;
			topics = new string[] { "home/temperature", "home/humidity", "sensors/+/status" };
			if (!string.IsNullOrEmpty(topic))
			{
				topics = topics.Append<string>(topic).ToArray();
				qosLevels = qosLevels.Append<byte>(MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE).ToArray();
			}
			_mqttClient.Subscribe(topics, qosLevels);
			Console.WriteLine("Subscribed to topics");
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

			Console.WriteLine("Expecting more messages to arrive...\n");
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
