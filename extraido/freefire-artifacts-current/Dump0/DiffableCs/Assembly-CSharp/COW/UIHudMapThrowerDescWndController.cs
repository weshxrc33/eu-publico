// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapThrowerDescWndController : UIBaseController // TypeDefIndex: 17389
{

	// Fields
	private UIHudMapThrowerDescWndView m_View; // 0xB0
	private Action<uint> m_ItemClick; // 0xB8
	private VisualInstanceHolder m_UIFXHolder; // 0xC0

	// Methods

	// RVA: 0x22327A4 Offset: 0x22327A4 VA: 0x22327A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2232858 Offset: 0x2232858 VA: 0x2232858 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2232B40 Offset: 0x2232B40 VA: 0x2232B40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2232BD0 Offset: 0x2232BD0 VA: 0x2232BD0
	private void OnItemBtnClick(uint itemIndex) { }

	// RVA: 0x2232E78 Offset: 0x2232E78 VA: 0x2232E78
	public void RefreshView(Action<uint> itemClick) { }

	// RVA: 0x223315C Offset: 0x223315C VA: 0x223315C
	private void RefreshUIView(GHOFLEDLABE itemData, GameObject itemObj, UILabel itemTitle, UILabel itemDesc, UISprite itemIcon) { }

	// RVA: 0x2232CD0 Offset: 0x2232CD0 VA: 0x2232CD0
	public void RefreshUIFX(bool show) { }

	// RVA: 0x2233384 Offset: 0x2233384 VA: 0x2233384
	public UIWidget GetGuideWidget(TutorialEventEnum guideType) { }

	// RVA: 0x2233424 Offset: 0x2233424 VA: 0x2233424
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22334AC Offset: 0x22334AC VA: 0x22334AC
	private void <OnUIInit>b__4_0() { }

	[CompilerGenerated]
	// RVA: 0x22334B4 Offset: 0x22334B4 VA: 0x22334B4
	private void <OnUIInit>b__4_1() { }

	[CompilerGenerated]
	// RVA: 0x22334BC Offset: 0x22334BC VA: 0x22334BC
	private void <OnUIInit>b__4_2() { }

	// RVA: 0x22334C4 Offset: 0x22334C4 VA: 0x22334C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22334CC Offset: 0x22334CC VA: 0x22334CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
