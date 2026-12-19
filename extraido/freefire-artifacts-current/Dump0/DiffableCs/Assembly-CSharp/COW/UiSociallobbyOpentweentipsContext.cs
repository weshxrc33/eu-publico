// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiSociallobbyOpentweentipsContext : IEventContext // TypeDefIndex: 12314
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

	// RVA: 0x534FB7C Offset: 0x534FB7C VA: 0x534FB7C
	public void .ctor(string message, float duration, InGameEventTipsType tipsType) { }

	// RVA: 0x534FBE8 Offset: 0x534FBE8 VA: 0x534FBE8
	public void .ctor(string message, float duration, InGameEventTipsType tipsType, int offset) { }
}
