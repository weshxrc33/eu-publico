// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWorkShopMapDetailPopupWindowController : UIPopupWindowController // TypeDefIndex: 23919
{

	// Fields
	private UIWorkShopMapDetailPopupWindowView m_View; // 0xF0
	private int m_CurItemIdx; // 0xF8
	private List<UISprite> m_LightDot; // 0x100
	private List<UIWorkshopMapItemController> m_WorkShopMapItems; // 0x108

	// Methods

	// RVA: 0x41D8FE4 Offset: 0x41D8FE4 VA: 0x41D8FE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x41D9090 Offset: 0x41D9090 VA: 0x41D9090 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41D9478 Offset: 0x41D9478 VA: 0x41D9478 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41D94DC Offset: 0x41D94DC VA: 0x41D94DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41D9540 Offset: 0x41D9540 VA: 0x41D9540 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x41D95A4 Offset: 0x41D95A4 VA: 0x41D95A4
	public void SetViewData(SceneEditSlotInfo info, string cdnUrl, string defaultUrl, Action itemClickCallBack) { }

	// RVA: 0x41DAA48 Offset: 0x41DAA48 VA: 0x41DAA48
	private void OnCenterChild(GameObject centerGo) { }

	// RVA: 0x41DABA8 Offset: 0x41DABA8 VA: 0x41DABA8
	private void OnLeftBtn() { }

	// RVA: 0x41DACBC Offset: 0x41DACBC VA: 0x41DACBC
	private void OnRightBtn() { }

	// RVA: 0x41DA824 Offset: 0x41DA824 VA: 0x41DA824
	private void RefreshDot() { }

	// RVA: 0x41DADD8 Offset: 0x41DADD8 VA: 0x41DADD8
	public void .ctor() { }

	// RVA: 0x41DAEB8 Offset: 0x41DAEB8 VA: 0x41DAEB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41DAEC0 Offset: 0x41DAEC0 VA: 0x41DAEC0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41DAEC8 Offset: 0x41DAEC8 VA: 0x41DAEC8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x41DAED0 Offset: 0x41DAED0 VA: 0x41DAED0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
