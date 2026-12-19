// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionHeadSignData : CSVBaseData, IGetId // TypeDefIndex: 11367
{

	// Fields
	public string ResID; // 0x10
	public string Desc; // 0x18
	public string EffectID; // 0x20
	public string Name; // 0x28
	public uint SortID; // 0x30
	public uint ItemID; // 0x34
	public bool IsHide; // 0x38

	// Methods

	// RVA: 0x4639694 Offset: 0x4639694 VA: 0x4639694 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x46396F0 Offset: 0x46396F0 VA: 0x46396F0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4639748 Offset: 0x4639748 VA: 0x4639748 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x46397A0 Offset: 0x46397A0 VA: 0x46397A0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x46397F8 Offset: 0x46397F8 VA: 0x46397F8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4639964 Offset: 0x4639964 VA: 0x4639964
	public void .ctor() { }

	// RVA: 0x46399EC Offset: 0x46399EC VA: 0x46399EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4639A38 Offset: 0x4639A38 VA: 0x4639A38
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4639A40 Offset: 0x4639A40 VA: 0x4639A40
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4639A48 Offset: 0x4639A48 VA: 0x4639A48
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
