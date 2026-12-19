// Dll : Assembly-CSharp.dll
// Namespace: GCommon.DevicePerf
public static class DevicePerfHint // TypeDefIndex: 39465
{

	// Fields
	private static DevicePerfHint.IDevicePerfHint _DevicePerfHint; // 0x0

	// Properties
	public static DevicePerfHint.IDevicePerfHint Device { get; }

	// Methods

	// RVA: 0x7316710 Offset: 0x7316710 VA: 0x7316710
	private static void .cctor() { }

	// RVA: 0x7316798 Offset: 0x7316798 VA: 0x7316798
	public static DevicePerfHint.IDevicePerfHint get_Device() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class IDevicePerfHint // TypeDefIndex: 39463
{

	// Properties
	public virtual bool SupportPreferredUpdateRateRetrieving { get; }
	public virtual bool SupportHintSession { get; }
	public virtual bool SupportPreferPowerEfficiency { get; }
	public virtual bool SupportSetThreadsToHintSession { get; }

	// Methods

	// RVA: 0x7316814 Offset: 0x7316814 VA: 0x7316814 Slot: 4
	public virtual bool get_SupportPreferredUpdateRateRetrieving() { }

	// RVA: 0x731681C Offset: 0x731681C VA: 0x731681C Slot: 5
	public virtual long RetrievePreferredUpdateRateNanos() { }

	// RVA: 0x7316824 Offset: 0x7316824 VA: 0x7316824 Slot: 6
	public virtual bool get_SupportHintSession() { }

	// RVA: 0x731682C Offset: 0x731682C VA: 0x731682C Slot: 7
	public virtual int CreateHintSession(int[] threadIds, long initTargetWorkDurationNanos) { }

	// RVA: 0x7316834 Offset: 0x7316834 VA: 0x7316834 Slot: 8
	public virtual void UpdateTargetWorkDuration(int sessionId, long targetWorkDurationNanos) { }

	// RVA: 0x7316838 Offset: 0x7316838 VA: 0x7316838 Slot: 9
	public virtual void ReportActualWorkDuration(int sessionId, long actualWorkDurationNanos) { }

	// RVA: 0x731683C Offset: 0x731683C VA: 0x731683C Slot: 10
	public virtual bool get_SupportPreferPowerEfficiency() { }

	// RVA: 0x7316844 Offset: 0x7316844 VA: 0x7316844 Slot: 11
	public virtual int SetPreferPowerEfficiency(int sessionId, bool enabled) { }

	// RVA: 0x731684C Offset: 0x731684C VA: 0x731684C Slot: 12
	public virtual bool get_SupportSetThreadsToHintSession() { }

	// RVA: 0x7316854 Offset: 0x7316854 VA: 0x7316854 Slot: 13
	public virtual int SetThreadsToHintSession(int sessionId, int[] threadIds) { }

	// RVA: 0x731685C Offset: 0x731685C VA: 0x731685C Slot: 14
	public virtual void DestroyHintSession(int sessionId) { }

	// RVA: 0x7316860 Offset: 0x7316860 VA: 0x7316860
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DevicePerfHint_Default : DevicePerfHint.IDevicePerfHint // TypeDefIndex: 39464
{

	// Methods

	// RVA: 0x7316790 Offset: 0x7316790 VA: 0x7316790
	public void .ctor() { }
}
