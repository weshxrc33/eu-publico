// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HeadPicData : CSVBaseData, IGetId // TypeDefIndex: 11332
{

	// Fields
	public ulong accountId; // 0x10
	public string external_icon; // 0x18
	public ResourceID iconRes; // 0x20
	public EAccount.ExternalIconStatus status; // 0x24
	public EAccount.ExternalIconShowType show_type; // 0x28
	public ESourceType sourceTypeKey; // 0x2C
	public uint sortId; // 0x30
	public uint avatarID; // 0x34
	public ResourceID effectRes; // 0x38
	public uint iID; // 0x3C
	public bool NotInCDN; // 0x40

	// Methods

	// RVA: 0x451C640 Offset: 0x451C640 VA: 0x451C640 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x451C6E4 Offset: 0x451C6E4 VA: 0x451C6E4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451C9CC Offset: 0x451C9CC VA: 0x451C9CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451CA28 Offset: 0x451CA28 VA: 0x451CA28 Slot: 14
	public uint GetId() { }

	// RVA: 0x451CA80 Offset: 0x451CA80 VA: 0x451CA80 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451CAD8 Offset: 0x451CAD8 VA: 0x451CAD8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451CB30 Offset: 0x451CB30 VA: 0x451CB30 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451CCA8 Offset: 0x451CCA8 VA: 0x451CCA8
	public void .ctor() { }

	// RVA: 0x451CD60 Offset: 0x451CD60 VA: 0x451CD60
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x451CD68 Offset: 0x451CD68 VA: 0x451CD68
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x451CD70 Offset: 0x451CD70 VA: 0x451CD70
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451CDBC Offset: 0x451CDBC VA: 0x451CDBC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451CDC4 Offset: 0x451CDC4 VA: 0x451CDC4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451CDCC Offset: 0x451CDCC VA: 0x451CDCC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
