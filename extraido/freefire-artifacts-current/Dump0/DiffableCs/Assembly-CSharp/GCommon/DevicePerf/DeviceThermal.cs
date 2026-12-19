// Dll : Assembly-CSharp.dll
// Namespace: GCommon.DevicePerf
public static class DeviceThermal // TypeDefIndex: 39470
{

	// Fields
	private static DeviceThermal.IDeviceThermal _DeviceThermal; // 0x0

	// Properties
	public static DeviceThermal.IDeviceThermal Device { get; }

	// Methods

	// RVA: 0x7316868 Offset: 0x7316868 VA: 0x7316868
	private static void .cctor() { }

	// RVA: 0x73168F0 Offset: 0x73168F0 VA: 0x73168F0
	public static DeviceThermal.IDeviceThermal get_Device() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class ThermalStatus // TypeDefIndex: 39466
{

	// Fields
	public const int Unsupported = -1;
	public const int None = 0;
	public const int Light = 1;
	public const int Moderate = 2;
	public const int Severe = 3;
	public const int Critical = 4;
	public const int Emergency = 5;
	public const int Shutdown = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IThermalMonitor // TypeDefIndex: 39467
{

	// Methods

	//  Slot: 0
	public abstract void OnThermalStatusChanged(int thermalStatus);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class IDeviceThermal // TypeDefIndex: 39468
{

	// Fields
	private GameObject _MessageHandler; // 0x10

	// Properties
	protected GameObject MessageHandler { get; set; }
	public virtual bool SupportThermalMonitoring { get; }
	public virtual bool SupportThermalHeadroomPrediction { get; }
	public virtual int ThermalHeadroomPredictionInterval_MS { get; }
	public virtual bool SupportThermalHeadroomThresholds { get; }

	// Methods

	// RVA: 0x731696C Offset: 0x731696C VA: 0x731696C
	public void .ctor() { }

	// RVA: 0x7316974 Offset: 0x7316974 VA: 0x7316974
	protected GameObject get_MessageHandler() { }

	// RVA: 0x731697C Offset: 0x731697C VA: 0x731697C
	protected void set_MessageHandler(GameObject value) { }

	// RVA: 0x7316984 Offset: 0x7316984 VA: 0x7316984 Slot: 4
	public virtual bool get_SupportThermalMonitoring() { }

	// RVA: 0x731698C Offset: 0x731698C VA: 0x731698C Slot: 5
	public virtual int GetCurrentThermalStatus() { }

	// RVA: 0x7316994 Offset: 0x7316994 VA: 0x7316994 Slot: 6
	public virtual void RegisterThermalMonitor(DeviceThermal.IThermalMonitor thermalMonitor) { }

	// RVA: 0x7316998 Offset: 0x7316998 VA: 0x7316998 Slot: 7
	public virtual void UnregisterThermalMonitor(DeviceThermal.IThermalMonitor thermalMonitor) { }

	// RVA: 0x731699C Offset: 0x731699C VA: 0x731699C Slot: 8
	public virtual bool get_SupportThermalHeadroomPrediction() { }

	// RVA: 0x73169A4 Offset: 0x73169A4 VA: 0x73169A4 Slot: 9
	public virtual int get_ThermalHeadroomPredictionInterval_MS() { }

	// RVA: 0x73169AC Offset: 0x73169AC VA: 0x73169AC Slot: 10
	public virtual float PredictThermalHeadroom(int forecastSeconds) { }

	// RVA: 0x73169B4 Offset: 0x73169B4 VA: 0x73169B4 Slot: 11
	public virtual bool get_SupportThermalHeadroomThresholds() { }

	// RVA: 0x73169BC Offset: 0x73169BC VA: 0x73169BC Slot: 12
	public virtual Dictionary<int, float> GetThermalHeadroomThresholds() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DeviceThermal_Default : DeviceThermal.IDeviceThermal // TypeDefIndex: 39469
{

	// Methods

	// RVA: 0x73168E8 Offset: 0x73168E8 VA: 0x73168E8
	public void .ctor() { }
}
