// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIHudResourceShopListController : UIPopupWindowController, IEasyList // TypeDefIndex: 33516
{

	// Fields
	private UIHudResourceShopListView m_View; // 0xF0
	private ResourceShopRecommendationData m_Data; // 0xF8
	private readonly List<UGCResourceShopItem> m_Items; // 0x100

	// Methods

	// RVA: 0x59A95E4 Offset: 0x59A95E4 VA: 0x59A95E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x59A9698 Offset: 0x59A9698 VA: 0x59A9698 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59A9A94 Offset: 0x59A9A94 VA: 0x59A9A94 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x59A9D04 Offset: 0x59A9D04 VA: 0x59A9D04
	public void SetData(ResourceShopRecommendationData data) { }

	// RVA: 0x59A9DF8 Offset: 0x59A9DF8 VA: 0x59A9DF8
	private void RefreshItems(List<UGCResourceShopItem> sourceItems) { }

	// RVA: 0x59AA030 Offset: 0x59AA030 VA: 0x59AA030
	private void CheckExposure() { }

	// RVA: 0x59AA250 Offset: 0x59AA250 VA: 0x59AA250 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x59AA330 Offset: 0x59AA330 VA: 0x59AA330 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x59AA3A0 Offset: 0x59AA3A0 VA: 0x59AA3A0
	public void .ctor() { }

	// RVA: 0x59AA42C Offset: 0x59AA42C VA: 0x59AA42C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x59AA434 Offset: 0x59AA434 VA: 0x59AA434
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
