// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UiOpenBannertweentipsContext : IEventContext // TypeDefIndex: 12332
{

	// Fields
	public readonly string Message; // 0x10
	public string BroadcastKey; // 0x18
	public readonly BannerTweenTipPriority Priority; // 0x20
	public readonly bool HasPriority; // 0x24
	public readonly bool ShowCharacter; // 0x25
	public readonly bool HasShowCharacter; // 0x26
	public readonly float Duration; // 0x28
	public readonly bool HasDuration; // 0x2C
	public readonly bool Show; // 0x2D
	public readonly bool HasShow; // 0x2E
	public readonly ResourceID IconRes; // 0x30
	public readonly bool HasIconRes; // 0x34

	// Methods

	// RVA: 0x5404164 Offset: 0x5404164 VA: 0x5404164
	public void .ctor(string message, BannerTweenTipPriority priority, bool showCharacter) { }

	// RVA: 0x54041D0 Offset: 0x54041D0 VA: 0x54041D0
	public void .ctor(string message, BannerTweenTipPriority priority, bool showCharacter, float duration, bool show) { }

	// RVA: 0x540425C Offset: 0x540425C VA: 0x540425C
	public void .ctor(string message, BannerTweenTipPriority priority, bool showCharacter, float duration, bool show, ResourceID iconRes) { }
}
