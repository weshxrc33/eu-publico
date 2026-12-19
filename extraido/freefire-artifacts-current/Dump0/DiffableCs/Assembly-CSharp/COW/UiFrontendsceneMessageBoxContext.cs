// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiFrontendsceneMessageBoxContext : IEventContext // TypeDefIndex: 12257
{

	// Fields
	public readonly string Info; // 0x10
	public readonly bool HasInfo; // 0x18
	public readonly UIPopupMessageBoxController.EStandardMessageBoxType BoxType; // 0x1C
	public readonly bool HasBoxType; // 0x20
	public readonly Action OnOk; // 0x28
	public readonly bool HasOnOk; // 0x30
	public readonly Action OnCancel; // 0x38
	public readonly bool HasOnCancel; // 0x40
	public readonly UIPopupMessageBoxController.EButtonStyle ButtonStyle; // 0x44
	public readonly bool HasButtonStyle; // 0x48

	// Methods

	// RVA: 0x534CFB8 Offset: 0x534CFB8 VA: 0x534CFB8
	public void .ctor() { }

	// RVA: 0x534D028 Offset: 0x534D028 VA: 0x534D028
	public void .ctor(string info) { }

	// RVA: 0x534D0A0 Offset: 0x534D0A0 VA: 0x534D0A0
	public void .ctor(string info, UIPopupMessageBoxController.EStandardMessageBoxType boxType) { }

	// RVA: 0x534D124 Offset: 0x534D124 VA: 0x534D124
	public void .ctor(string info, UIPopupMessageBoxController.EStandardMessageBoxType boxType, Action onOk) { }

	// RVA: 0x534D1AC Offset: 0x534D1AC VA: 0x534D1AC
	public void .ctor(string info, UIPopupMessageBoxController.EStandardMessageBoxType boxType, Action onOk, Action onCancel) { }

	// RVA: 0x534D240 Offset: 0x534D240 VA: 0x534D240
	public void .ctor(string info, UIPopupMessageBoxController.EStandardMessageBoxType boxType, Action onOk, Action onCancel, UIPopupMessageBoxController.EButtonStyle buttonStyle) { }
}
