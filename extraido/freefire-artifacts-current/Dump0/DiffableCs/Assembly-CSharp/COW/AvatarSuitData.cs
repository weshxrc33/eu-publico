// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarSuitData : CSVBaseData, IGetId // TypeDefIndex: 11259
{

	// Fields
	public uint SuitID; // 0x10
	public string SuitName; // 0x18
	public ResourceID SuitIcon; // 0x20
	public uint HeadSlotItemID; // 0x24
	public uint ChestSlotItemID; // 0x28
	public uint LegsSlotItemID; // 0x2C
	public uint FeetSlotItemID; // 0x30
	public uint HeadAdditiveItemID; // 0x34
	public uint AvatarID; // 0x38
	public bool IsDefault; // 0x3C
	public ResourceID SuitAnimation; // 0x40
	public uint SkillID; // 0x44
	public ResourceID SuitAnimationEffect; // 0x48

	// Methods

	// RVA: 0x43EDB88 Offset: 0x43EDB88 VA: 0x43EDB88
	public uint[] GetClothesIDs() { }

	// RVA: 0x43EDC68 Offset: 0x43EDC68 VA: 0x43EDC68 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43EE194 Offset: 0x43EE194 VA: 0x43EE194 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43EE1F0 Offset: 0x43EE1F0 VA: 0x43EE1F0 Slot: 14
	public uint GetId() { }

	// RVA: 0x43EE248 Offset: 0x43EE248 VA: 0x43EE248 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43EE49C Offset: 0x43EE49C VA: 0x43EE49C
	public void .ctor() { }

	// RVA: 0x43EE524 Offset: 0x43EE524 VA: 0x43EE524
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x43EE52C Offset: 0x43EE52C VA: 0x43EE52C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43EE578 Offset: 0x43EE578 VA: 0x43EE578
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
