// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpentweentipsContext : IEventContext // TypeDefIndex: 12801
{

	// Fields
	public readonly string Message; // 0x10
	public string BroadcastKey; // 0x18
	public readonly float Duration; // 0x20
	public readonly bool HasDuration; // 0x24
	public readonly InGameEventTipsType TipsType; // 0x28
	public readonly bool HasTipsType; // 0x2C
	public readonly int Offset; // 0x30
	public readonly bool HasOffset; // 0x34

	// Methods

	// RVA: 0x54FF0AC Offset: 0x54FF0AC VA: 0x54FF0AC
	public void .ctor(string message) { }

	// RVA: 0x54FF0FC Offset: 0x54FF0FC VA: 0x54FF0FC
	public void .ctor(string message, float duration) { }

	// RVA: 0x54FF15C Offset: 0x54FF15C VA: 0x54FF15C
	public void .ctor(string message, float duration, InGameEventTipsType tipsType) { }

	// RVA: 0x54FF1C8 Offset: 0x54FF1C8 VA: 0x54FF1C8
	public void .ctor(string message, float duration, int tipsTypeValue) { }
}
