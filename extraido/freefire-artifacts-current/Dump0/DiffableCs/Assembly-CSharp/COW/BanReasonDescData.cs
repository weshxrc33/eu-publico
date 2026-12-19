// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BanReasonDescData : CSVBaseData, IGetId // TypeDefIndex: 11281
{

	// Fields
	public string BanType; // 0x10
	public string Key; // 0x18
	public uint ID; // 0x20

	// Methods

	// RVA: 0x450FBB4 Offset: 0x450FBB4 VA: 0x450FBB4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x450FC10 Offset: 0x450FC10 VA: 0x450FC10 Slot: 14
	public uint GetId() { }

	// RVA: 0x450FC68 Offset: 0x450FC68 VA: 0x450FC68 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x450FCC0 Offset: 0x450FCC0 VA: 0x450FCC0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x450FD18 Offset: 0x450FD18 VA: 0x450FD18 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x450FDEC Offset: 0x450FDEC VA: 0x450FDEC
	public void .ctor() { }

	// RVA: 0x450FE74 Offset: 0x450FE74 VA: 0x450FE74
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x450FEC0 Offset: 0x450FEC0 VA: 0x450FEC0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x450FEC8 Offset: 0x450FEC8 VA: 0x450FEC8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x450FED0 Offset: 0x450FED0 VA: 0x450FED0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
