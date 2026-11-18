using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem
{
	internal static class InputAnalytics
	{
		[Serializable]
		public struct StartupEventData
		{
			[Serializable]
			public struct DeviceInfo
			{
				public string layout;

				public string @interface;

				public string product;

				public bool native;

				public static DeviceInfo FromDescription(InputDeviceDescription description, bool native = false, string layout = null)
				{
					string text = ((!string.IsNullOrEmpty(description.product) && !string.IsNullOrEmpty(description.manufacturer)) ? (description.manufacturer + " " + description.product) : (string.IsNullOrEmpty(description.product) ? description.manufacturer : description.product));
					if (string.IsNullOrEmpty(layout))
					{
						layout = description.deviceClass;
					}
					return new DeviceInfo
					{
						layout = layout,
						@interface = description.interfaceName,
						product = text,
						native = native
					};
				}
			}

			public string version;

			public DeviceInfo[] devices;

			public DeviceInfo[] unrecognized_devices;
		}

		[Serializable]
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct FirstUserInteractionEventData
		{
		}

		[Serializable]
		public struct ShutdownEventData
		{
			public int max_num_devices;

			public int max_state_size_in_bytes;

			public int total_event_bytes;

			public int total_event_count;

			public int total_frame_count;

			public float total_event_processing_time;
		}

		public const string kEventStartup = "input_startup";

		public const string kEventShutdown = "input_shutdown";

		public static void Initialize(InputManager manager)
		{
		}

		public static void OnStartup(InputManager manager)
		{
			StartupEventData startupEventData = new StartupEventData
			{
				version = InputSystem.version.ToString()
			};
			ReadOnlyArray<InputDevice> devices = manager.devices;
			List<StartupEventData.DeviceInfo> list = new List<StartupEventData.DeviceInfo>();
			for (int i = 0; i < devices.Count; i++)
			{
				InputDevice inputDevice = devices[i];
				list.Add(StartupEventData.DeviceInfo.FromDescription(inputDevice.description, inputDevice.native, inputDevice.layout));
			}
			startupEventData.devices = list.ToArray();
			list.Clear();
			InputManager.AvailableDevice[] availableDevices = manager.m_AvailableDevices;
			int availableDeviceCount = manager.m_AvailableDeviceCount;
			for (int j = 0; j < availableDeviceCount; j++)
			{
				int deviceId = availableDevices[j].deviceId;
				if (manager.TryGetDeviceById(deviceId) == null)
				{
					list.Add(StartupEventData.DeviceInfo.FromDescription(availableDevices[j].description, availableDevices[j].isNative));
				}
			}
			startupEventData.unrecognized_devices = list.ToArray();
			manager.m_Runtime.RegisterAnalyticsEvent("input_startup", 10, 100);
			manager.m_Runtime.SendAnalyticsEvent("input_startup", startupEventData);
		}

		public static void OnShutdown(InputManager manager)
		{
			InputMetrics metrics = manager.metrics;
			ShutdownEventData shutdownEventData = new ShutdownEventData
			{
				max_num_devices = metrics.maxNumDevices,
				max_state_size_in_bytes = metrics.maxStateSizeInBytes,
				total_event_bytes = metrics.totalEventBytes,
				total_event_count = metrics.totalEventCount,
				total_frame_count = metrics.totalUpdateCount,
				total_event_processing_time = (float)metrics.totalEventProcessingTime
			};
			manager.m_Runtime.RegisterAnalyticsEvent("input_shutdown", 10, 100);
			manager.m_Runtime.SendAnalyticsEvent("input_shutdown", shutdownEventData);
		}
	}
}
