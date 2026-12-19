// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarInvisbleData : CSVBaseData, IGetId // TypeDefIndex: 11252
{

	// Fields
	public uint AvatarID; // 0x10
	public uint RelatedID; // 0x14
	public uint ItemID; // 0x18

	// Methods

	// RVA: 0x43E8418 Offset: 0x43E8418 VA: 0x43E8418 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E8474 Offset: 0x43E8474 VA: 0x43E8474 Slot: 14
	public uint GetId() { }

	// RVA: 0x43E84CC Offset: 0x43E84CC VA: 0x43E84CC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E8620 Offset: 0x43E8620 VA: 0x43E8620
	public uint GetCurrentItemId() { }

	// RVA: 0x43E8678 Offset: 0x43E8678 VA: 0x43E8678
	public uint GetRelatedId() { }

	// RVA: 0x43E86D0 Offset: 0x43E86D0 VA: 0x43E86D0
	public void .ctor() { }

	// RVA: 0x43E8758 Offset: 0x43E8758 VA: 0x43E8758
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E87A4 Offset: 0x43E87A4 VA: 0x43E87A4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
