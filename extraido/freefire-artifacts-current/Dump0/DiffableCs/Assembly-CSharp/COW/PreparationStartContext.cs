// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class PreparationStartContext : IEventContext // TypeDefIndex: 12198
{

	// Fields
	public readonly EPreparationTimerType TimerType; // 0x10
	public readonly float Duration; // 0x14
	public readonly object UniqueID; // 0x18
	public readonly bool HasUniqueID; // 0x20
	public readonly object Param3; // 0x28
	public readonly bool HasParam3; // 0x30

	// Methods

	// RVA: 0x534A25C Offset: 0x534A25C VA: 0x534A25C
	public void .ctor(EPreparationTimerType timerType, float duration) { }

	// RVA: 0x534A2C0 Offset: 0x534A2C0 VA: 0x534A2C0
	public void .ctor(EPreparationTimerType timerType, float duration, object uniqueID) { }

	// RVA: 0x534A334 Offset: 0x534A334 VA: 0x534A334
	public void .ctor(EPreparationTimerType timerType, float duration, object uniqueID, object param3) { }
}
