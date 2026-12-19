// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisStoreItemData : IEventContext // TypeDefIndex: 26153
{

	// Fields
	public uint m_StoreId; // 0x10
	public uint m_SortId; // 0x14
	public uint m_ItemID; // 0x18
	public uint m_Weight; // 0x1C
	public uint m_HippoMoneyPrice; // 0x20
	public uint m_PurchaseCnt; // 0x24
	public List<HippoCrisisStoreItemData.HippoCrisisStoreCostHippoItemData> m_CostHippoItems; // 0x28
	public HippoStoreDesc m_StoreDesc; // 0x30
	public MLCCIBBAOAN m_Type; // 0x38
	private CHJDJHMPOJG m_ItemData; // 0x40

	// Methods

	// RVA: 0x4906670 Offset: 0x4906670 VA: 0x4906670
	public void .ctor(uint itemId) { }

	// RVA: 0x490672C Offset: 0x490672C VA: 0x490672C
	public void .ctor(HippoStoreDesc storeDesc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HippoCrisisStoreCostHippoItemData // TypeDefIndex: 26152
{

	// Fields
	public uint m_CostId; // 0x10
	public uint m_CostNum; // 0x14
	public int m_Level; // 0x18

	// Methods

	// RVA: 0x4906AC0 Offset: 0x4906AC0 VA: 0x4906AC0
	public void .ctor(uint costId, uint costNum, int level) { }
}
