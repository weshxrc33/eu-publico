// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNoramlQualityBlockItemController : UIBaseController // TypeDefIndex: 17119
{

	// Fields
	private UIGachaIchisNoramlQualityBlockItemView m_View; // 0xB0
	private UIGachaIchisQualityBlockItemBaseView m_BaseView; // 0xB8
	public const int DEFAULT_BG_WIDTH = 514;
	private ESharedGacha.RareType m_Tier; // 0xC0
	private List<IchisSortableGoodsData> m_Items; // 0xC8
	private bool m_IsSingleSSpecial; // 0xD0
	private bool m_HideQualityBadge; // 0xD1
	private int m_BgWidth; // 0xD4
	private bool m_SuppressBg; // 0xD8
	private uint m_ChestId; // 0xDC
	private uint m_ChestSubId; // 0xE0
	private UIPanel m_Panel; // 0xE8
	private List<UIGachaIchisNoramlShowItemController> m_ShowItemCtrls; // 0xF0
	private Transform[] m_Slots; // 0xF8

	// Methods

	// RVA: 0x20B809C Offset: 0x20B809C VA: 0x20B809C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20B8150 Offset: 0x20B8150 VA: 0x20B8150 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20B8544 Offset: 0x20B8544 VA: 0x20B8544 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x20B85F4 Offset: 0x20B85F4 VA: 0x20B85F4
	public void SetBlockData(ESharedGacha.RareType tier, List<IchisSortableGoodsData> items, bool isSingleSSpecial, bool hideQualityBadge, int bgWidth) { }

	[IDTag(0)]
	// RVA: 0x20B86AC Offset: 0x20B86AC VA: 0x20B86AC
	public void SetBlockData(ESharedGacha.RareType tier, List<IchisSortableGoodsData> items, bool isSingleSSpecial, bool hideQualityBadge, int bgWidth, bool suppressBg) { }

	// RVA: 0x20B8888 Offset: 0x20B8888 VA: 0x20B8888
	public void ShowAsTierBackplate(int width, int height, int panelDepth) { }

	// RVA: 0x20B8E74 Offset: 0x20B8E74 VA: 0x20B8E74
	public void SetChestIds(uint chestId, uint chestSubId) { }

	// RVA: 0x20B90A0 Offset: 0x20B90A0 VA: 0x20B90A0
	public List<UIGachaIchisNoramlShowItemController> GetShowItemCtrls() { }

	// RVA: 0x20B8D80 Offset: 0x20B8D80 VA: 0x20B8D80
	public void SetPanelDepth(int depth) { }

	// RVA: 0x20B87A0 Offset: 0x20B87A0 VA: 0x20B87A0
	private void RefreshBlockDisplay() { }

	// RVA: 0x20B9100 Offset: 0x20B9100 VA: 0x20B9100
	private void RefreshBgWidth() { }

	// RVA: 0x20B925C Offset: 0x20B925C VA: 0x20B925C
	private void RefreshQualityBadge() { }

	// RVA: 0x20B9474 Offset: 0x20B9474 VA: 0x20B9474
	private void RefreshItemSlots() { }

	// RVA: 0x20B9DB4 Offset: 0x20B9DB4 VA: 0x20B9DB4
	private int GetCenterStartSlot(int count) { }

	// RVA: 0x20B8C0C Offset: 0x20B8C0C VA: 0x20B8C0C
	private void HideAllSlots() { }

	// RVA: 0x20B9BB4 Offset: 0x20B9BB4 VA: 0x20B9BB4
	private void EnsureShowItemCount(int count) { }

	// RVA: 0x20B9A98 Offset: 0x20B9A98 VA: 0x20B9A98
	private static string GetTierBadgeSprite(ESharedGacha.RareType tier) { }

	// RVA: 0x20BA0A8 Offset: 0x20BA0A8 VA: 0x20BA0A8
	public void .ctor() { }

	// RVA: 0x20BA168 Offset: 0x20BA168 VA: 0x20BA168
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20BA170 Offset: 0x20BA170 VA: 0x20BA170
	public void <>iFixBaseProxy_OnUIDestory() { }
}
