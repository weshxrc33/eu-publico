// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISmallCommonTinyMsgBoxController : UIPopupWindowController // TypeDefIndex: 23488
{

	// Fields
	private UISmallCommonTinyMsgBoxView m_View; // 0xF0
	private Action m_OnOK; // 0xF8
	private Action m_OnCancel; // 0x100
	private Action m_OnClose; // 0x108

	// Methods

	// RVA: 0x3FE4CC4 Offset: 0x3FE4CC4 VA: 0x3FE4CC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FE4D70 Offset: 0x3FE4D70 VA: 0x3FE4D70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FE5004 Offset: 0x3FE5004 VA: 0x3FE5004 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FE50B4 Offset: 0x3FE50B4 VA: 0x3FE50B4
	public void SetUIData(UISmallCommonTinyMsgBoxController.Config config) { }

	// RVA: 0x3FE52B0 Offset: 0x3FE52B0 VA: 0x3FE52B0
	private void SetUIStyle(UISmallCommonTinyMsgBoxController.EUIStyle style) { }

	// RVA: 0x3FE5568 Offset: 0x3FE5568 VA: 0x3FE5568
	private void OnBtnOKClick() { }

	// RVA: 0x3FE55E4 Offset: 0x3FE55E4 VA: 0x3FE55E4
	private void OnBtnCancelClick() { }

	// RVA: 0x3FE5660 Offset: 0x3FE5660 VA: 0x3FE5660
	public void .ctor() { }

	// RVA: 0x3FE5668 Offset: 0x3FE5668 VA: 0x3FE5668
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FE5670 Offset: 0x3FE5670 VA: 0x3FE5670
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EUIStyle // TypeDefIndex: 23486
{

	// Fields
	public int value__; // 0x0
	public const UISmallCommonTinyMsgBoxController.EUIStyle EUIStyleNormal = 0;
	public const UISmallCommonTinyMsgBoxController.EUIStyle EUIStyleTips = 1;
	public const UISmallCommonTinyMsgBoxController.EUIStyle EUIStyleIcon = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Config // TypeDefIndex: 23487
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
	public UISmallCommonTinyMsgBoxController.EUIStyle Style; // 0x58

	// Methods

	// RVA: 0x3FE5678 Offset: 0x3FE5678 VA: 0x3FE5678
	public void .ctor() { }
}
