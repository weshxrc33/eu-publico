// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DiscolorationCollectionData : CSVBaseData, IGetId // TypeDefIndex: 11436
{

	// Fields
	public ResourceID ResourceLow; // 0x10
	public ResourceID ResourceHighRed; // 0x14
	public ResourceID ResourceHighBlue; // 0x18
	public ResourceID ResourceHighRedTex; // 0x1C
	public uint resourcesizex; // 0x20
	public uint resourcesizey; // 0x24
	public uint IID; // 0x28
	public string ResourceLowName; // 0x30
	public string ResourceHighRedName; // 0x38
	public string ResourceHighRedTexture; // 0x40
	public string ResourceHighBlueName; // 0x48

	// Methods

	// RVA: 0x487EF7C Offset: 0x487EF7C VA: 0x487EF7C Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x487F01C Offset: 0x487F01C VA: 0x487F01C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x487F2C0 Offset: 0x487F2C0 VA: 0x487F2C0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x487F31C Offset: 0x487F31C VA: 0x487F31C Slot: 14
	public uint GetId() { }

	// RVA: 0x487F374 Offset: 0x487F374 VA: 0x487F374 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x487F3CC Offset: 0x487F3CC VA: 0x487F3CC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x487F424 Offset: 0x487F424 VA: 0x487F424 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x487F550 Offset: 0x487F550 VA: 0x487F550
	public void .ctor() { }

	// RVA: 0x487F5D8 Offset: 0x487F5D8 VA: 0x487F5D8
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x487F5E0 Offset: 0x487F5E0 VA: 0x487F5E0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x487F5E8 Offset: 0x487F5E8 VA: 0x487F5E8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x487F634 Offset: 0x487F634 VA: 0x487F634
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x487F63C Offset: 0x487F63C VA: 0x487F63C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x487F644 Offset: 0x487F644 VA: 0x487F644
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
