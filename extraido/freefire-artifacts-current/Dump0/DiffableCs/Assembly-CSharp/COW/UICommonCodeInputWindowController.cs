// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonCodeInputWindowController : UIPopupWindowController // TypeDefIndex: 20174
{

	// Fields
	private UIModelQRCode m_ModelQRCode; // 0xF0
	private UICommonCodeInputWindowView m_View; // 0xF8
	protected CodeInputPopupData m_Data; // 0x100
	protected List<string> m_CodeList; // 0x108
	private List<UILabel> m_CodeLabels; // 0x110
	private List<UIToggleButton> m_ToggleList; // 0x118
	private List<GameObject> m_Items; // 0x120
	private Color m_TextColor; // 0x128

	// Methods

	// RVA: 0x2F7CEDC Offset: 0x2F7CEDC VA: 0x2F7CEDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F7CF88 Offset: 0x2F7CF88 VA: 0x2F7CF88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F7D2AC Offset: 0x2F7D2AC VA: 0x2F7D2AC
	public void SetUIData(CodeInputPopupData data) { }

	// RVA: 0x2F7E318 Offset: 0x2F7E318 VA: 0x2F7E318
	public void OnToggleClick(object data) { }

	// RVA: 0x2F7DEE8 Offset: 0x2F7DEE8 VA: 0x2F7DEE8
	protected void SetToggleColor(int idx, bool colorHight = true) { }

	// RVA: 0x2F7E050 Offset: 0x2F7E050 VA: 0x2F7E050
	private void ShowCursorAtIndex(int idx) { }

	// RVA: 0x2F7EA30 Offset: 0x2F7EA30 VA: 0x2F7EA30
	protected void ShowTextAtIndex(int idx, string text) { }

	// RVA: 0x2F7E1E8 Offset: 0x2F7E1E8 VA: 0x2F7E1E8
	private void SetCodePasteBtnState() { }

	// RVA: 0x2F7ED28 Offset: 0x2F7ED28 VA: 0x2F7ED28 Slot: 78
	protected virtual void OnCodePasteBtnClick() { }

	// RVA: 0x2F7F2D0 Offset: 0x2F7F2D0 VA: 0x2F7F2D0
	private void OnQRCodeScanBtnClick() { }

	// RVA: 0x2F7F20C Offset: 0x2F7F20C VA: 0x2F7F20C
	protected bool IsNumber(string str) { }

	// RVA: 0x2F7F3F4 Offset: 0x2F7F3F4 VA: 0x2F7F3F4
	public void .ctor() { }

	// RVA: 0x2F7F57C Offset: 0x2F7F57C VA: 0x2F7F57C
	public void <>iFixBaseProxy_OnUIInit() { }
}
