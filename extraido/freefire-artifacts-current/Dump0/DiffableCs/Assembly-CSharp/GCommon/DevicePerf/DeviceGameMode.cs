// Dll : Assembly-CSharp.dll
// Namespace: GCommon.DevicePerf
public static class DeviceGameMode // TypeDefIndex: 39462
{

	// Fields
	private static DeviceGameMode.IDeviceGameMode _DeviceGameMode; // 0x0

	// Properties
	public static DeviceGameMode.IDeviceGameMode Device { get; }

	// Methods

	// RVA: 0x73165E4 Offset: 0x73165E4 VA: 0x73165E4
	private static void .cctor() { }

	// RVA: 0x731666C Offset: 0x731666C VA: 0x731666C
	public static DeviceGameMode.IDeviceGameMode get_Device() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class GameMode // TypeDefIndex: 39458
{

	// Fields
	public const int Unsupported = 0;
	public const int Standard = 1;
	public const int Performance = 2;
	public const int Battery = 3;
	public const int Custom = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class GameState // TypeDefIndex: 39459
{

	// Fields
	public const int Unknown = 0;
	public const int None = 1;
	public const int GameplayInterruptible = 2;
	public const int GameplayUninterruptible = 3;
	public const int Content = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class IDeviceGameMode // TypeDefIndex: 39460
{

	// Properties
	public virtual bool SupportGameModeRetrieving { get; }
	public virtual bool SupportGameStateManeuvering { get; }

	// Methods

	// RVA: 0x73166E8 Offset: 0x73166E8 VA: 0x73166E8 Slot: 4
	public virtual bool get_SupportGameModeRetrieving() { }

	// RVA: 0x73166F0 Offset: 0x73166F0 VA: 0x73166F0 Slot: 5
	public virtual int RetrieveGameMode() { }

	// RVA: 0x73166F8 Offset: 0x73166F8 VA: 0x73166F8 Slot: 6
	public virtual bool get_SupportGameStateManeuvering() { }

	// RVA: 0x7316700 Offset: 0x7316700 VA: 0x7316700 Slot: 7
	public virtual void ManeuverGameState(bool isLoading, int state) { }

	// RVA: 0x7316704 Offset: 0x7316704 VA: 0x7316704 Slot: 8
	public virtual void ManeuverGameState(bool isLoading, int state, int label, int quality) { }

	// RVA: 0x7316708 Offset: 0x7316708 VA: 0x7316708
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DeviceGameMode_Default : DeviceGameMode.IDeviceGameMode // TypeDefIndex: 39461
{

	// Methods

	// RVA: 0x7316664 Offset: 0x7316664 VA: 0x7316664
	public void .ctor() { }
}
