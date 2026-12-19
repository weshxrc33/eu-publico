// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonTinyMsgBoxController : UIPopupWindowController // TypeDefIndex: 20264
{

	// Fields
	private UICommonTinyMsgBoxView m_View; // 0xF0
	private Action m_OnOK; // 0xF8
	private Action m_OnCancel; // 0x100
	private Action m_OnClose; // 0x108
	private List<BaseItemInfo> m_Items; // 0x110

	// Methods

	// RVA: 0x2FCAD80 Offset: 0x2FCAD80 VA: 0x2FCAD80
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FCAE2C Offset: 0x2FCAE2C VA: 0x2FCAE2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FCB1DC Offset: 0x2FCB1DC VA: 0x2FCB1DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2FCB348 Offset: 0x2FCB348 VA: 0x2FCB348
	public void SetUIData(UICommonTinyMsgBoxController.Config config) { }

	// RVA: 0x2FCBC34 Offset: 0x2FCBC34 VA: 0x2FCBC34
	public void SetContentPosition(Vector3 position) { }

	// RVA: 0x2FCBCEC Offset: 0x2FCBCEC VA: 0x2FCBCEC
	public void SetContentFontSize(int fontSize) { }

	// RVA: 0x2FCBD68 Offset: 0x2FCBD68 VA: 0x2FCBD68
	public void SetContentAlignment(NGUIText.Alignment alignment) { }

	// RVA: 0x2FCBDE4 Offset: 0x2FCBDE4 VA: 0x2FCBDE4
	public void SetContentOverflow(UILabel.Overflow overflow) { }

	// RVA: 0x2FCBE60 Offset: 0x2FCBE60 VA: 0x2FCBE60
	public void SetContentMaxLines(int maxLines) { }

	// RVA: 0x2FCBEDC Offset: 0x2FCBEDC VA: 0x2FCBEDC
	public void SetContentPivot(UIWidget.Pivot pivot) { }

	// RVA: 0x2FCBF58 Offset: 0x2FCBF58 VA: 0x2FCBF58
	public void SetContentMaxWidth(int maxWidth) { }

	// RVA: 0x2FCBFD4 Offset: 0x2FCBFD4 VA: 0x2FCBFD4
	public void ShowTipIcon() { }

	// RVA: 0x2FCB5E8 Offset: 0x2FCB5E8 VA: 0x2FCB5E8
	private void SetUIStyle(UICommonTinyMsgBoxController.EUIStyle style) { }

	// RVA: 0x2FCC0CC Offset: 0x2FCC0CC VA: 0x2FCC0CC
	public void SetOnCloseCallback(Action callback) { }

	// RVA: 0x2FCC13C Offset: 0x2FCC13C VA: 0x2FCC13C
	private void OnBtnOKClick() { }

	// RVA: 0x2FCC1B8 Offset: 0x2FCC1B8 VA: 0x2FCC1B8
	private void OnBtnCancelClick() { }

	// RVA: 0x2FCC234 Offset: 0x2FCC234 VA: 0x2FCC234
	public void OnPauseCheck(bool bClickOk) { }

	// RVA: 0x2FCC32C Offset: 0x2FCC32C VA: 0x2FCC32C
	public void .ctor() { }

	// RVA: 0x2FCC3B8 Offset: 0x2FCC3B8 VA: 0x2FCC3B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FCC3C0 Offset: 0x2FCC3C0 VA: 0x2FCC3C0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIStyle // TypeDefIndex: 20262
{

	// Fields
	public int value__; // 0x0
	public const UICommonTinyMsgBoxController.EUIStyle EUIStyleNormal = 0;
	public const UICommonTinyMsgBoxController.EUIStyle EUIStyleTips = 1;
	public const UICommonTinyMsgBoxController.EUIStyle EUIStyleIcon = 2;
	public const UICommonTinyMsgBoxController.EUIStyle EUIStyleItems = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Config // TypeDefIndex: 20263
{

	// Fields
	public string Title; // 0x10
	public string Content; // 0x18
	public string OKTxt; // 0x20
	public string CancelTxt; // 0x28
	public string TipsTxt; // 0x30
	public ResourceID iconRes; // 0x38
	public Action OnOk; // 0x40
	public Action OnCancel; // 0x48
	public Action OnClose; // 0x50
	public UICommonTinyMsgBoxController.EUIStyle Style; // 0x58
	public List<BaseItemInfo> Items; // 0x60
	public string ItemLabel; // 0x68

	// Methods

	// RVA: 0x2FCC3C8 Offset: 0x2FCC3C8 VA: 0x2FCC3C8
	public void .ctor() { }
}
