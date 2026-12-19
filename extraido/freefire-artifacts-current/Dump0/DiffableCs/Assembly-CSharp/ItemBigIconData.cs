// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemBigIconData : CSVBaseData, IGetId // TypeDefIndex: 20
{

	// Fields
	public uint ItemId; // 0x10
	private ResourceID bigIconResId; // 0x14
	private ResourceID bigIconResIdNoBlood; // 0x18
	public string BigIconName; // 0x20
	private string BigIconNameNoBlood; // 0x28

	// Properties
	public ResourceID BigIconResId { get; }

	// Methods

	// RVA: 0x153A9D8 Offset: 0x153A9D8 VA: 0x153A9D8
	public ResourceID get_BigIconResId() { }

	// RVA: 0x153ACC0 Offset: 0x153ACC0 VA: 0x153ACC0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153ACCC Offset: 0x153ACCC VA: 0x153ACCC
	public void SetBigIconRes(ResourceID iconRes) { }

	// RVA: 0x153ACD4 Offset: 0x153ACD4 VA: 0x153ACD4 Slot: 14
	public uint GetId() { }

	// RVA: 0x153ACDC Offset: 0x153ACDC VA: 0x153ACDC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153ADF0 Offset: 0x153ADF0 VA: 0x153ADF0
	public void .ctor() { }
}
