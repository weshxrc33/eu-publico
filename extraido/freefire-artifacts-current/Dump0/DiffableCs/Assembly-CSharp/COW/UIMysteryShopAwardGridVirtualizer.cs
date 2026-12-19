// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMysteryShopAwardGridVirtualizer // TypeDefIndex: 18065
{

	// Fields
	private const int BUFFER_ROWS = 1;
	private readonly Transform m_GridTrans; // 0x10
	private readonly UIPanel m_Panel; // 0x18
	private readonly int m_Columns; // 0x20
	private readonly float m_CellWidth; // 0x24
	private readonly float m_CellHeight; // 0x28
	private readonly float m_ShearSlope; // 0x2C
	private readonly Func<UIMysteryShopAwardItemController> m_CreateItem; // 0x30
	private readonly Dictionary<int, UIMysteryShopAwardItemController> m_ActiveItems; // 0x38
	private readonly Stack<UIMysteryShopAwardItemController> m_IdleItems; // 0x40
	private readonly List<int> m_RecycleIndexes; // 0x48
	private List<MysteryPoolStoreItemNew> m_DataList; // 0x50
	private int m_FirstRow; // 0x58
	private int m_LastRow; // 0x5C
	private bool m_ApplyShear; // 0x60
	private bool m_HasItemBounds; // 0x61
	private Bounds m_ItemBounds; // 0x64

	// Properties
	public int Count { get; }
	public Dictionary.ValueCollection<int, UIMysteryShopAwardItemController> ActiveItems { get; }

	// Methods

	// RVA: 0x260C294 Offset: 0x260C294 VA: 0x260C294
	public void .ctor(Transform gridTrans, UIPanel panel, int columns, float cellWidth, float cellHeight, float shearSlope, Func<UIMysteryShopAwardItemController> createItem) { }

	// RVA: 0x260C4FC Offset: 0x260C4FC VA: 0x260C4FC
	public int get_Count() { }

	// RVA: 0x260C584 Offset: 0x260C584 VA: 0x260C584
	public Dictionary.ValueCollection<int, UIMysteryShopAwardItemController> get_ActiveItems() { }

	// RVA: 0x260C614 Offset: 0x260C614 VA: 0x260C614
	public void SetData(List<MysteryPoolStoreItemNew> dataList) { }

	// RVA: 0x260D040 Offset: 0x260D040 VA: 0x260D040
	public void SetApplyShear(bool applyShear) { }

	// RVA: 0x260CB10 Offset: 0x260CB10 VA: 0x260CB10
	public void UpdateVisibleItems(bool force) { }

	// RVA: 0x260D8D4 Offset: 0x260D8D4 VA: 0x260D8D4
	public bool TryGetContentBounds(out Bounds bounds) { }

	// RVA: 0x260DDD4 Offset: 0x260DDD4 VA: 0x260DDD4
	public void Clear() { }

	// RVA: 0x260D2BC Offset: 0x260D2BC VA: 0x260D2BC
	private Vector3 GetCellPosition(int index) { }

	// RVA: 0x260DC9C Offset: 0x260DC9C VA: 0x260DC9C
	private Bounds GetItemBounds(int index) { }

	// RVA: 0x260D364 Offset: 0x260D364 VA: 0x260D364
	private void CalcVisibleRows(out int firstRow, out int lastRow) { }

	// RVA: 0x260C88C Offset: 0x260C88C VA: 0x260C88C
	private void EnsureItemBounds() { }

	// RVA: 0x260D70C Offset: 0x260D70C VA: 0x260D70C
	private UIMysteryShopAwardItemController SpawnItem() { }

	// RVA: 0x260D5D0 Offset: 0x260D5D0 VA: 0x260D5D0
	private void RecycleItem(UIMysteryShopAwardItemController ctrl) { }

	// RVA: 0x260E01C Offset: 0x260E01C VA: 0x260E01C
	private void CloseItem(UIMysteryShopAwardItemController ctrl) { }
}
