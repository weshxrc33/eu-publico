// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditObjectBoundingBoxData : CSVBaseData, IGetId // TypeDefIndex: 11858
{

	// Fields
	public uint itemID; // 0x10
	public float[] item_boundingbox_center; // 0x18
	public float[] item_boundingbox_extend; // 0x20

	// Methods

	// RVA: 0x500C788 Offset: 0x500C788 VA: 0x500C788 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500C7E4 Offset: 0x500C7E4 VA: 0x500C7E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x500C83C Offset: 0x500C83C VA: 0x500C83C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x500C894 Offset: 0x500C894 VA: 0x500C894 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x500C8EC Offset: 0x500C8EC VA: 0x500C8EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x500C9A8 Offset: 0x500C9A8 VA: 0x500C9A8
	public void .ctor() { }

	// RVA: 0x500CA30 Offset: 0x500CA30 VA: 0x500CA30
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500CA7C Offset: 0x500CA7C VA: 0x500CA7C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x500CA84 Offset: 0x500CA84 VA: 0x500CA84
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x500CA8C Offset: 0x500CA8C VA: 0x500CA8C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
