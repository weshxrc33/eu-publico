// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCreatorLabelConfig : CSVBaseData, IGetId // TypeDefIndex: 11975
{

	// Fields
	public uint LabelID; // 0x10
	public string LabelIcon; // 0x18
	public string LabelDec; // 0x20
	public int priority; // 0x28

	// Methods

	// RVA: 0x50DB92C Offset: 0x50DB92C VA: 0x50DB92C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DB988 Offset: 0x50DB988 VA: 0x50DB988 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DB9E0 Offset: 0x50DB9E0 VA: 0x50DB9E0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50DBA38 Offset: 0x50DBA38 VA: 0x50DBA38 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50DBA90 Offset: 0x50DBA90 VA: 0x50DBA90 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DBB88 Offset: 0x50DBB88 VA: 0x50DBB88
	public void .ctor() { }

	// RVA: 0x50DBC10 Offset: 0x50DBC10 VA: 0x50DBC10
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DBC5C Offset: 0x50DBC5C VA: 0x50DBC5C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50DBC64 Offset: 0x50DBC64 VA: 0x50DBC64
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50DBC6C Offset: 0x50DBC6C VA: 0x50DBC6C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
