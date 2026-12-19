// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPopupMessageBox2Controller : UIPopupWindowController // TypeDefIndex: 22995
{

	// Fields
	private UIPopupMessageBoxView m_View; // 0xF0
	protected UIPopupMessageBox2Controller.EButtonStyle m_ButtonStyle; // 0xF8
	protected bool m_NoCloseButton; // 0xFC
	protected Action m_OnOK; // 0x100
	protected Action m_OnCancel; // 0x108

	// Methods

	// RVA: 0x3D64BB4 Offset: 0x3D64BB4 VA: 0x3D64BB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D64C60 Offset: 0x3D64C60 VA: 0x3D64C60 Slot: 14
	protected override void Awake() { }

	// RVA: 0x3D64CD0 Offset: 0x3D64CD0 VA: 0x3D64CD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D64FA4 Offset: 0x3D64FA4 VA: 0x3D64FA4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D65028 Offset: 0x3D65028 VA: 0x3D65028
	public void ShowMessageBox(UIPopupMessageBox2Controller.MessageBoxInfo info) { }

	// RVA: 0x3D65548 Offset: 0x3D65548 VA: 0x3D65548
	private void OnBtnOKClick() { }

	// RVA: 0x3D655F0 Offset: 0x3D655F0 VA: 0x3D655F0
	protected void OnBtnCancelClick() { }

	// RVA: 0x3D652A0 Offset: 0x3D652A0 VA: 0x3D652A0
	protected void UpdateView() { }

	// RVA: 0x3D65698 Offset: 0x3D65698 VA: 0x3D65698 Slot: 39
	public override void Show() { }

	// RVA: 0x3D657C0 Offset: 0x3D657C0 VA: 0x3D657C0
	public void .ctor() { }

	// RVA: 0x3D657C8 Offset: 0x3D657C8 VA: 0x3D657C8
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x3D657D0 Offset: 0x3D657D0 VA: 0x3D657D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D657D8 Offset: 0x3D657D8 VA: 0x3D657D8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D657E0 Offset: 0x3D657E0 VA: 0x3D657E0
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EButtonStyle // TypeDefIndex: 22992
{

	// Fields
	public int value__; // 0x0
	public const UIPopupMessageBox2Controller.EButtonStyle None = 0;
	public const UIPopupMessageBox2Controller.EButtonStyle OKOnly = 1;
	public const UIPopupMessageBox2Controller.EButtonStyle OKCancel = 2;
	public const UIPopupMessageBox2Controller.EButtonStyle OKClose = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStandardMessageBoxType // TypeDefIndex: 22993
{

	// Fields
	public int value__; // 0x0
	public const UIPopupMessageBox2Controller.EStandardMessageBoxType Info = 0;
	public const UIPopupMessageBox2Controller.EStandardMessageBoxType Suggestion = 1;
	public const UIPopupMessageBox2Controller.EStandardMessageBoxType Warning = 2;
	public const UIPopupMessageBox2Controller.EStandardMessageBoxType Error = 3;
	public const UIPopupMessageBox2Controller.EStandardMessageBoxType Hint = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MessageBoxInfo // TypeDefIndex: 22994
{

	// Fields
	public string Title; // 0x10
	public string Info; // 0x18
	public string OKText; // 0x20
	public string CancelText; // 0x28
	public UIPopupMessageBox2Controller.EButtonStyle ButtonStyle; // 0x30
	public Action OnOK; // 0x38
	public Action OnCancel; // 0x40
	public bool NoCloseButton; // 0x48
	public string note; // 0x50

	// Methods

	// RVA: 0x3D657E8 Offset: 0x3D657E8 VA: 0x3D657E8
	public void .ctor() { }
}
