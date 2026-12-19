// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalWholeRowItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 17133
{

	// Fields
	private UIGachaIchisNormalWholeRowItemView m_View; // 0xB0
	private UIGachaIchisWholeRowItemBaseView m_BaseView; // 0xB8
	private IchisTableRowData m_RowData; // 0xC0
	private List<UIGachaIchisNoramlQualityBlockItemController> m_BlockCtrls; // 0xC8
	private Transform[] m_Slots; // 0xD0
	private const float FULL_ROW_BG_WIDTH = 514;
	private const float INTER_BLOCK_GAP = 5;
	private const float SINGLE_ITEM_BONUS = 4;

	// Methods

	// RVA: 0x20D6E10 Offset: 0x20D6E10 VA: 0x20D6E10
	public static ResourceID GetResourceID() { }

	// RVA: 0x20D6EC4 Offset: 0x20D6EC4 VA: 0x20D6EC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20D7234 Offset: 0x20D7234 VA: 0x20D7234 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20D72E4 Offset: 0x20D72E4 VA: 0x20D72E4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x20D7950 Offset: 0x20D7950 VA: 0x20D7950 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x20D79E8 Offset: 0x20D79E8 VA: 0x20D79E8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x20D7A98 Offset: 0x20D7A98 VA: 0x20D7A98
	public void SetBlockPanelDepth(int depth) { }

	// RVA: 0x20D7C04 Offset: 0x20D7C04 VA: 0x20D7C04
	public void PlayCountRefreshReveal() { }

	// RVA: 0x20D7480 Offset: 0x20D7480 VA: 0x20D7480
	private void RefreshRowDisplay() { }

	// RVA: 0x20D8594 Offset: 0x20D8594 VA: 0x20D8594
	private void ComputeBlockLayout(List<UIGachaIchisNormalWholeRowItemController.TierBlockGroup> blockGroups, out int[] blockWidths, out float totalLayoutWidth) { }

	// RVA: 0x20D7F80 Offset: 0x20D7F80 VA: 0x20D7F80
	private List<UIGachaIchisNormalWholeRowItemController.TierBlockGroup> GroupItemsByTier(List<IchisSortableGoodsData> items) { }

	// RVA: 0x20D7E0C Offset: 0x20D7E0C VA: 0x20D7E0C
	private void HideAllSlots() { }

	// RVA: 0x20D8394 Offset: 0x20D8394 VA: 0x20D8394
	private void EnsureBlockCount(int count) { }

	// RVA: 0x20D8E44 Offset: 0x20D8E44 VA: 0x20D8E44
	public void .ctor() { }

	// RVA: 0x20D8EFC Offset: 0x20D8EFC VA: 0x20D8EFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20D8F04 Offset: 0x20D8F04 VA: 0x20D8F04
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TierBlockGroup // TypeDefIndex: 17132
{

	// Fields
	public ESharedGacha.RareType tier; // 0x10
	public List<IchisSortableGoodsData> items; // 0x18

	// Methods

	// RVA: 0x20D8E3C Offset: 0x20D8E3C VA: 0x20D8E3C
	public void .ctor() { }
}
