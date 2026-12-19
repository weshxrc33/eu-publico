// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWorkShopMapInfoDetailController : UIBaseController // TypeDefIndex: 23922
{

	// Fields
	private UIWorkShopMapInfoDetailView m_View; // 0xB0
	private List<UIWorkshopMapItemController> m_WorkShopMapItems; // 0xB8
	private int m_LastSelectedIndex; // 0xC0
	private uint m_AutoScrollDelayCallID; // 0xC4
	private UIWorkshopMapItemController m_GameMapItemCache; // 0xC8
	private UIWorkshopMapItemController m_CdnMapItemCache; // 0xD0
	private int m_CurActiveItemCnt; // 0xD8
	private int m_RealItemCnt; // 0xDC
	private List<UISprite> m_LightDot; // 0xE0
	private bool m_CallBackInvokeAlways; // 0xE8
	private string gopos_value; // 0xF0
	private string sub_gopos; // 0xF8

	// Methods

	// RVA: 0x41DD3AC Offset: 0x41DD3AC VA: 0x41DD3AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x41DD458 Offset: 0x41DD458 VA: 0x41DD458 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41DD798 Offset: 0x41DD798 VA: 0x41DD798 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41DD864 Offset: 0x41DD864 VA: 0x41DD864
	public void InitData(SceneEditSlotInfo info, string cdnUrl, string defaultUrl, int width, int height, string shareCode, Action itemClickCallBack, byte[] customCover, bool clickCallBackAlways = true, bool requestGoPosInfo = true) { }

	// RVA: 0x41DECEC Offset: 0x41DECEC VA: 0x41DECEC
	private void RequestGoPosInfo(string shareCode) { }

	// RVA: 0x41DE744 Offset: 0x41DE744 VA: 0x41DE744
	private void Reset() { }

	// RVA: 0x41DEE40 Offset: 0x41DEE40 VA: 0x41DEE40
	private void OnAutoScrollAdItem() { }

	// RVA: 0x41DEF1C Offset: 0x41DEF1C VA: 0x41DEF1C
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x41DF07C Offset: 0x41DF07C VA: 0x41DF07C
	private void RefreshDot() { }

	// RVA: 0x41DF1BC Offset: 0x41DF1BC VA: 0x41DF1BC
	private void OnScrollViewDrag() { }

	// RVA: 0x41DF278 Offset: 0x41DF278 VA: 0x41DF278
	private void OnContentCick() { }

	// RVA: 0x41DF4C0 Offset: 0x41DF4C0 VA: 0x41DF4C0
	public int GetScrollViewPanelDepth() { }

	// RVA: 0x41DF530 Offset: 0x41DF530 VA: 0x41DF530
	public void SetScrollViewDepth(int depth) { }

	// RVA: 0x41DF5D0 Offset: 0x41DF5D0 VA: 0x41DF5D0
	public void SetScrollContentSize(int width, int height) { }

	// RVA: 0x41DF67C Offset: 0x41DF67C VA: 0x41DF67C
	public void SetDotInBottomRight(GameObject trans) { }

	// RVA: 0x41DF700 Offset: 0x41DF700 VA: 0x41DF700
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41DF820 Offset: 0x41DF820 VA: 0x41DF820
	private void <RequestGoPosInfo>b__16_0(WorkShopVideoInfo data) { }

	// RVA: 0x41DF9A0 Offset: 0x41DF9A0 VA: 0x41DF9A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41DF9A8 Offset: 0x41DF9A8 VA: 0x41DF9A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
