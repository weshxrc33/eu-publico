// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIStandardGuideMaskController : UIPopupWindowController // TypeDefIndex: 19222
{

	// Fields
	private UIStandardGuideMaskView m_View; // 0xF0
	private Material m_MaskMat; // 0xF8
	private Transform m_MaskTrans; // 0x100
	private Action m_Action; // 0x108
	private Action m_SkipAction; // 0x110
	private UIRightReigonClickMask m_ClickMask; // 0x118
	private const int m_PanelDepth = 20;
	private const int m_ColliderHalfWidth = 1250;
	private const int m_ColliderHalfHeight = 750;

	// Methods

	// RVA: 0x2AF3CF0 Offset: 0x2AF3CF0 VA: 0x2AF3CF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AF3D9C Offset: 0x2AF3D9C VA: 0x2AF3D9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AF3FAC Offset: 0x2AF3FAC VA: 0x2AF3FAC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2AF4030 Offset: 0x2AF4030 VA: 0x2AF4030
	public void SetViewData(UIWidget widget, List<EventDelegate> guideEvent, Action guideAction, bool needClickClose = false, bool useClickRightRegion = false, bool enableSkip = false, Action skipAction) { }

	// RVA: 0x2AF4964 Offset: 0x2AF4964 VA: 0x2AF4964
	public void DisableMaskClickBtn() { }

	// RVA: 0x2AF4A48 Offset: 0x2AF4A48 VA: 0x2AF4A48
	public void SetMaskBgAlpha(float alpha) { }

	[IDTag(1)]
	// RVA: 0x2AF4678 Offset: 0x2AF4678 VA: 0x2AF4678
	private void UpdateClickMask(bool needClickClose, UIWidget widget) { }

	// RVA: 0x2AF4C70 Offset: 0x2AF4C70 VA: 0x2AF4C70
	public void AddActionToAreaBtn(UIWidget widget, Action action) { }

	// RVA: 0x2AF474C Offset: 0x2AF474C VA: 0x2AF474C
	private void UpdateClickBtn(bool needClickClose, UIWidget widget, Vector3 localPos) { }

	// RVA: 0x2AF4F34 Offset: 0x2AF4F34 VA: 0x2AF4F34
	public void UpdateDepth(int newDepth) { }

	// RVA: 0x2AF4FDC Offset: 0x2AF4FDC VA: 0x2AF4FDC
	private void OnGuideAreaClick() { }

	// RVA: 0x2AF5060 Offset: 0x2AF5060 VA: 0x2AF5060
	private void OnSkipButtonClick() { }

	[IDTag(0)]
	// RVA: 0x2AF4AD0 Offset: 0x2AF4AD0 VA: 0x2AF4AD0
	private void UpdateClickMask(UIWidget widget) { }

	// RVA: 0x2AF50E4 Offset: 0x2AF50E4 VA: 0x2AF50E4
	public void .ctor() { }

	// RVA: 0x2AF50EC Offset: 0x2AF50EC VA: 0x2AF50EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AF50F4 Offset: 0x2AF50F4 VA: 0x2AF50F4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 19220
{

	// Fields
	public List<EventDelegate> guideEvent; // 0x10

	// Methods

	// RVA: 0x2AF4670 Offset: 0x2AF4670 VA: 0x2AF4670
	public void .ctor() { }

	// RVA: 0x2AF50FC Offset: 0x2AF50FC VA: 0x2AF50FC
	internal void <SetViewData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 19221
{

	// Fields
	public Action action; // 0x10
	public UIStandardGuideMaskController <>4__this; // 0x18

	// Methods

	// RVA: 0x2AF4F2C Offset: 0x2AF4F2C VA: 0x2AF4F2C
	public void .ctor() { }

	// RVA: 0x2AF527C Offset: 0x2AF527C VA: 0x2AF527C
	internal void <AddActionToAreaBtn>b__0() { }
}
