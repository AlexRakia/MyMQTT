
using Newtonsoft.Json;
using System;
using System.Text;
using System.Threading;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;


namespace Simple_MQTT
{
	internal class MqttPublisher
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

					// Publish some messages
					PublishMessages();

					RunInteractivly();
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

		private void RunInteractivly()
		{
			Console.Write("# Provide a Topic for a Producer: ");
			var topic = Console.ReadLine();
			while (true)
			{
				Console.Write("# Provide a Message to send: ");
				var message = Console.ReadLine();
				_mqttClient.Publish(topic, Encoding.UTF8.GetBytes(message), MqttMsgBase.QOS_LEVEL_AT_LEAST_ONCE, true);
				Console.WriteLine($"Published message: '{message}'");
			}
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
		}

		private void OnConnectionClosed(object sender, EventArgs e)
		{
			Console.WriteLine("Connection to MQTT broker closed");
		}
	}
}
