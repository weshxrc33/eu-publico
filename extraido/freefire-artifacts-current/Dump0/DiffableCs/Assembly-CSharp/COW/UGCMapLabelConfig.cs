// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMapLabelConfig : CSVBaseData, IGetId // TypeDefIndex: 11984
{

	// Fields
	public uint mapLabelID; // 0x10
	public string mapLabelIcon; // 0x18
	public string mapLabelDec; // 0x20
	public int priority; // 0x28

	// Methods

	// RVA: 0x50DDEFC Offset: 0x50DDEFC VA: 0x50DDEFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DDF58 Offset: 0x50DDF58 VA: 0x50DDF58 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DDFB0 Offset: 0x50DDFB0 VA: 0x50DDFB0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50DE008 Offset: 0x50DE008 VA: 0x50DE008 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50DE060 Offset: 0x50DE060 VA: 0x50DE060 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DE158 Offset: 0x50DE158 VA: 0x50DE158
	public void .ctor() { }

	// RVA: 0x50DE1E0 Offset: 0x50DE1E0 VA: 0x50DE1E0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DE22C Offset: 0x50DE22C VA: 0x50DE22C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50DE234 Offset: 0x50DE234 VA: 0x50DE234
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50DE23C Offset: 0x50DE23C VA: 0x50DE23C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
