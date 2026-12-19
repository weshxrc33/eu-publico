// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterRankItemController : UIBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18909
{

	// Fields
	private UIUGCCenterRankItemView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private WaterfallPoolData m_PoolData; // 0xC0
	private List<UIUGCUnifiedMapSlot1Controller> m_CachedMapItemList; // 0xC8
	private int m_ShownCount; // 0xD0
	private const int MaxPreviewCount = 4;

	// Methods

	// RVA: 0x294B520 Offset: 0x294B520 VA: 0x294B520
	public static ResourceID GetResourceID() { }

	// RVA: 0x294B5D4 Offset: 0x294B5D4 VA: 0x294B5D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x294B874 Offset: 0x294B874 VA: 0x294B874
	private void SetViewData(WaterfallPoolData poolData) { }

	// RVA: 0x294BCD4 Offset: 0x294BCD4 VA: 0x294BCD4
	private string GetWaterfallLogInfo(int index) { }

	// RVA: 0x294BE78 Offset: 0x294BE78 VA: 0x294BE78
	private void OnMoreBtnClick() { }

	// RVA: 0x294C1A4 Offset: 0x294C1A4 VA: 0x294C1A4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x294C2B0 Offset: 0x294C2B0 VA: 0x294C2B0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x294C348 Offset: 0x294C348 VA: 0x294C348 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x294C418 Offset: 0x294C418 VA: 0x294C418 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x294C5D4 Offset: 0x294C5D4 VA: 0x294C5D4 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x294C660 Offset: 0x294C660 VA: 0x294C660
	public void .ctor() { }

	// RVA: 0x294C718 Offset: 0x294C718 VA: 0x294C718
	public void <>iFixBaseProxy_OnUIInit() { }
}
