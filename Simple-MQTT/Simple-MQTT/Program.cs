using System;


namespace Simple_MQTT
{
	internal class Program
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("MQTT Client Example for .NET Framework 4.8.1");
			Console.WriteLine("============================================");

			var mqttExample = new MqttClientExample();
			mqttExample.Run();

			Console.WriteLine("Application ended. Press any key to close...");
			Console.ReadKey();
		}
	}
}
