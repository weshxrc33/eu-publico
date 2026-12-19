// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisInventoryData // TypeDefIndex: 26151
{

	// Fields
	public uint Totalcapacity; // 0x10
	public uint CurrentUsageCapacity; // 0x14
	private uint m_CurrentUIDataUsageCapacity; // 0x18
	public uint InventoryLevel; // 0x1C
	public List<HippoCrisisOutGameItemUIData> InventoryItems; // 0x20
	public List<HippoCrisisOutGameItemUIData> InventoryUIItems; // 0x28

	// Properties
	public uint CurrentInventoryItemsTotalValue { get; }
	public uint CurrentInventoryItemTotalBuyPrice { get; }
	public uint CurrentUIDataUsageCapacity { get; set; }
	public uint RemainCapacity { get; }

	// Methods

	// RVA: 0x490601C Offset: 0x490601C VA: 0x490601C
	public void .ctor() { }

	// RVA: 0x49060CC Offset: 0x49060CC VA: 0x49060CC
	public uint get_CurrentInventoryItemsTotalValue() { }

	// RVA: 0x490626C Offset: 0x490626C VA: 0x490626C
	public uint get_CurrentInventoryItemTotalBuyPrice() { }

	// RVA: 0x490640C Offset: 0x490640C VA: 0x490640C
	public uint get_CurrentUIDataUsageCapacity() { }

	// RVA: 0x49065A4 Offset: 0x49065A4 VA: 0x49065A4
	public void set_CurrentUIDataUsageCapacity(uint value) { }

	// RVA: 0x4906604 Offset: 0x4906604 VA: 0x4906604
	public uint get_RemainCapacity() { }
}
