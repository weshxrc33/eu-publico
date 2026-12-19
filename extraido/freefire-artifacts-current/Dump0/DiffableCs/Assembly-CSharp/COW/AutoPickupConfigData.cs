// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoPickupConfigData : CSVBaseData, IComparable // TypeDefIndex: 11243
{

	// Fields
	public int Id; // 0x10
	public uint[] ItemTypes; // 0x18
	public uint[] SubTypes; // 0x20
	public int[] MenuType; // 0x28
	public uint ItemId; // 0x30
	public string LocKey; // 0x38
	public bool IsDefaultOpen; // 0x40
	public int InitialOrder; // 0x44
	public int InitialNum; // 0x48
	public int PickupMin; // 0x4C
	public int PickupMax; // 0x50
	public int PickupUnit; // 0x54
	[CompilerGenerated]
	private int <ParentID>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <ParentOrder>k__BackingField; // 0x5C
	private string primaryKey; // 0x60
	private string m_NewKey; // 0x68
	private string m_PlayerPrefOrderKey; // 0x70
	private string m_PlayerPrefPickupNumKey; // 0x78
	[CompilerGenerated]
	private int <StateValue>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <Order>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <PickupNum>k__BackingField; // 0x88

	// Properties
	public int ParentID { get; set; }
	public int ParentOrder { get; set; }
	public int StateValue { get; set; }
	public int Order { get; set; }
	public int PickupNum { get; set; }
	public bool HasNoParent { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x43E4D3C Offset: 0x43E4D3C VA: 0x43E4D3C
	public int get_ParentID() { }

	[CompilerGenerated]
	// RVA: 0x43E4D44 Offset: 0x43E4D44 VA: 0x43E4D44
	private void set_ParentID(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E4D4C Offset: 0x43E4D4C VA: 0x43E4D4C
	public int get_ParentOrder() { }

	[CompilerGenerated]
	// RVA: 0x43E4D54 Offset: 0x43E4D54 VA: 0x43E4D54
	private void set_ParentOrder(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E4D5C Offset: 0x43E4D5C VA: 0x43E4D5C
	public int get_StateValue() { }

	[CompilerGenerated]
	// RVA: 0x43E4D64 Offset: 0x43E4D64 VA: 0x43E4D64
	private void set_StateValue(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E4D6C Offset: 0x43E4D6C VA: 0x43E4D6C
	public int get_Order() { }

	[CompilerGenerated]
	// RVA: 0x43E4D74 Offset: 0x43E4D74 VA: 0x43E4D74
	private void set_Order(int value) { }

	[CompilerGenerated]
	// RVA: 0x43E4D7C Offset: 0x43E4D7C VA: 0x43E4D7C
	public int get_PickupNum() { }

	[CompilerGenerated]
	// RVA: 0x43E4D84 Offset: 0x43E4D84 VA: 0x43E4D84
	private void set_PickupNum(int value) { }

	// RVA: 0x43E4D8C Offset: 0x43E4D8C VA: 0x43E4D8C
	public bool get_HasNoParent() { }

	// RVA: 0x43E4DEC Offset: 0x43E4DEC VA: 0x43E4DEC Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x43E5154 Offset: 0x43E5154 VA: 0x43E5154 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E56B8 Offset: 0x43E56B8 VA: 0x43E56B8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E5740 Offset: 0x43E5740 VA: 0x43E5740
	public string GetNewKey() { }

	// RVA: 0x43E4F7C Offset: 0x43E4F7C VA: 0x43E4F7C
	public void RefreshKeyState() { }

	// RVA: 0x43E5798 Offset: 0x43E5798 VA: 0x43E5798
	public void SetParent(AutoPickupConfigData parent) { }

	// RVA: 0x43E5804 Offset: 0x43E5804 VA: 0x43E5804
	public void SetPickupItemState(EAutoPickup open) { }

	// RVA: 0x43E5AAC Offset: 0x43E5AAC VA: 0x43E5AAC
	public void SetPickupSpeedState(EAutoPickupSpeed speed) { }

	// RVA: 0x43E5B60 Offset: 0x43E5B60 VA: 0x43E5B60
	public void SetPickupStateValue(int value) { }

	// RVA: 0x43E5C14 Offset: 0x43E5C14 VA: 0x43E5C14
	public void SetPickupItemPriority(int priority) { }

	// RVA: 0x43E5EC8 Offset: 0x43E5EC8 VA: 0x43E5EC8
	public void SetPickupItemNum(int pickupNum) { }

	// RVA: 0x43E603C Offset: 0x43E603C VA: 0x43E603C
	public void ResetPickupItemPreference() { }

	// RVA: 0x43E6104 Offset: 0x43E6104 VA: 0x43E6104
	public bool CanAutoPickUp() { }

	// RVA: 0x43E5E00 Offset: 0x43E5E00 VA: 0x43E5E00
	public bool IsPickupSpeedConfig() { }

	// RVA: 0x43E5A28 Offset: 0x43E5A28 VA: 0x43E5A28
	public bool ContainMenuItems() { }

	// RVA: 0x43E5FDC Offset: 0x43E5FDC VA: 0x43E5FDC
	public bool IsPickupNumAvailable() { }

	// RVA: 0x43E6164 Offset: 0x43E6164 VA: 0x43E6164 Slot: 14
	public int CompareTo(object obj) { }

	// RVA: 0x43E6390 Offset: 0x43E6390 VA: 0x43E6390
	public void .ctor() { }

	// RVA: 0x43E6418 Offset: 0x43E6418 VA: 0x43E6418
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x43E6420 Offset: 0x43E6420 VA: 0x43E6420
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x43E6428 Offset: 0x43E6428 VA: 0x43E6428
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
