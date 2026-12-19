// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiIapMessageBoxContext : IEventContext // TypeDefIndex: 12798
{

	// Fields
	public readonly string ShowText; // 0x10
	public readonly string TitleText; // 0x18
	public readonly bool HasTitleText; // 0x20
	public readonly string ConfirmText; // 0x28
	public readonly bool HasConfirmText; // 0x30
	public readonly Action OnConfirm; // 0x38
	public readonly bool HasOnConfirm; // 0x40
	public readonly Action OnCancel; // 0x48
	public readonly bool HasOnCancel; // 0x50
	public readonly bool UseSpecialDepthWnd; // 0x51
	public readonly bool HasUseSpecialDepthWnd; // 0x52

	// Methods

	// RVA: 0x54FEB74 Offset: 0x54FEB74 VA: 0x54FEB74
	public void .ctor(string showText) { }

	// RVA: 0x54FEC00 Offset: 0x54FEC00 VA: 0x54FEC00
	public void .ctor(string showText, string titleText, string confirmText, Action onConfirm, Action onCancel, bool useSpecialDepthWnd) { }
}
