// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCustomShareCodePopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 21311
{

	// Fields
	private UIHudCustomShareCodePopupWindowView m_View; // 0xF0
	private bool m_IsGenerateCodeWindow; // 0xF8
	private string m_ShareCodeUserName; // 0x100
	private UIHudCustomShareCodePopupWindowController.EBtnState m_BtnState; // 0x108
	private int m_PresetIndex; // 0x10C
	private UIHudCustomController m_HudCtrl; // 0x110
	private UIHudPreviewSettingController m_HudPreviewCtrl; // 0x118
	private UIKolHudPopWndController m_KolHudPopCtrl; // 0x120
	private int m_BackendGarenadeDir; // 0x128
	private int m_BackendGarenadeDir2; // 0x12C
	private Dictionary<string, HudConfigItem> m_BackendShareCodeConfigs; // 0x130
	private bool m_fromKolHudPopWnd; // 0x138
	private byte[] m_HudSettings; // 0x140
	private ulong m_ShareCodeAccountId; // 0x148

	// Methods

	// RVA: 0x34C73E0 Offset: 0x34C73E0 VA: 0x34C73E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x34C748C Offset: 0x34C748C VA: 0x34C748C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34C7874 Offset: 0x34C7874 VA: 0x34C7874
	public void SetData(UIBaseController baseCtrl, int presetIndex, bool isGenerateCodeWindow, string generatedSharedCode) { }

	// RVA: 0x34C813C Offset: 0x34C813C VA: 0x34C813C
	public void SetDataWithError(UIBaseController baseCtrl, string errorkey, string inputText) { }

	// RVA: 0x34C83A8 Offset: 0x34C83A8 VA: 0x34C83A8
	private void OnTxtChanged() { }

	// RVA: 0x34C861C Offset: 0x34C861C VA: 0x34C861C
	private void OnBtnClick() { }

	// RVA: 0x34C7DB8 Offset: 0x34C7DB8 VA: 0x34C7DB8
	private void ShowDesc(bool isErrDesc, string key, string keyParam) { }

	// RVA: 0x34C7CE0 Offset: 0x34C7CE0 VA: 0x34C7CE0
	private void SetCanInput(bool value) { }

	// RVA: 0x34C8048 Offset: 0x34C8048 VA: 0x34C8048
	private void SetBtnState(UIHudCustomShareCodePopupWindowController.EBtnState state) { }

	// RVA: 0x34C8C94 Offset: 0x34C8C94 VA: 0x34C8C94 Slot: 78
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34C95B4 Offset: 0x34C95B4 VA: 0x34C95B4 Slot: 79
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x34C8E10 Offset: 0x34C8E10 VA: 0x34C8E10
	private void HandleUseHudSettingRes(CSUseHudSettingsShareCodeRes data) { }

	// RVA: 0x34C9640 Offset: 0x34C9640 VA: 0x34C9640
	private void OnSensitivityBtnClick() { }

	// RVA: 0x34C9874 Offset: 0x34C9874 VA: 0x34C9874
	public void .ctor() { }

	// RVA: 0x34C987C Offset: 0x34C987C VA: 0x34C987C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EBtnState // TypeDefIndex: 21310
{

	// Fields
	public int value__; // 0x0
	public const UIHudCustomShareCodePopupWindowController.EBtnState Disable = 0;
	public const UIHudCustomShareCodePopupWindowController.EBtnState Enable = 1;
	public const UIHudCustomShareCodePopupWindowController.EBtnState Loading = 2;
}
