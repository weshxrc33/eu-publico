// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopTagType : CSVBaseData, IGetId // TypeDefIndex: 12132
{

	// Fields
	public string TagTypeKey; // 0x10
	public uint ExcludeTemplate; // 0x18
	public uint NumberLimit; // 0x1C
	public uint TagTypeID; // 0x20

	// Methods

	// RVA: 0x533EAFC Offset: 0x533EAFC VA: 0x533EAFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533EB58 Offset: 0x533EB58 VA: 0x533EB58 Slot: 14
	public uint GetId() { }

	// RVA: 0x533EBB0 Offset: 0x533EBB0 VA: 0x533EBB0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x533EC08 Offset: 0x533EC08 VA: 0x533EC08 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x533EC60 Offset: 0x533EC60 VA: 0x533EC60 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x533ED4C Offset: 0x533ED4C VA: 0x533ED4C
	public void .ctor() { }

	// RVA: 0x533EDD4 Offset: 0x533EDD4 VA: 0x533EDD4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533EE20 Offset: 0x533EE20 VA: 0x533EE20
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x533EE28 Offset: 0x533EE28 VA: 0x533EE28
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x533EE30 Offset: 0x533EE30 VA: 0x533EE30
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
