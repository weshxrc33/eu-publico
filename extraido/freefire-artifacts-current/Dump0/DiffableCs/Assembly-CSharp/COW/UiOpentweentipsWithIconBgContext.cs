// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpentweentipsWithIconBgContext : IEventContext // TypeDefIndex: 12802
{

	// Fields
	public readonly string Message; // 0x10
	public string BroadcastKey; // 0x18
	public readonly float Duration; // 0x20
	public readonly string IconRes; // 0x28
	public readonly string BgRes; // 0x30
	public readonly bool HasBgRes; // 0x38
	public readonly string BgAnchor; // 0x40
	public readonly bool HasBgAnchor; // 0x48
	public readonly Color TxtColor; // 0x4C
	public readonly bool HasTxtColor; // 0x5C
	public readonly bool UseShadow; // 0x5D
	public readonly bool HasUseShadow; // 0x5E
	public readonly Color IconColor; // 0x60
	public readonly bool HasIconColor; // 0x70
	public readonly bool DisableAnimation; // 0x71
	public readonly bool HasDisableAnimation; // 0x72

	// Methods

	// RVA: 0x54FF234 Offset: 0x54FF234 VA: 0x54FF234
	public void .ctor(string message, float duration, string iconRes) { }

	// RVA: 0x54FF2D4 Offset: 0x54FF2D4 VA: 0x54FF2D4
	public void .ctor(string message, float duration, string iconRes, string bgRes) { }

	// RVA: 0x54FF37C Offset: 0x54FF37C VA: 0x54FF37C
	public void .ctor(string message, float duration, string iconRes, string bgRes, string bgAnchor) { }

	// RVA: 0x54FF430 Offset: 0x54FF430 VA: 0x54FF430
	public void .ctor(string message, float duration, string iconRes, string bgRes, string bgAnchor, Color txtColor, bool useShadow) { }

	// RVA: 0x54FF510 Offset: 0x54FF510 VA: 0x54FF510
	public void .ctor(string message, float duration, string iconRes, string bgRes, string bgAnchor, Color txtColor, bool useShadow, Color iconColor, bool disableAnimation) { }
}
