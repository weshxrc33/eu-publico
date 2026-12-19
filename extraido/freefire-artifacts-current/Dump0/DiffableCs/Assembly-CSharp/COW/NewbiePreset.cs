// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewbiePreset : CSVBaseData, IGetId // TypeDefIndex: 11702
{

	// Fields
	public string Text1; // 0x10
	public string Text2; // 0x18
	public string Text5; // 0x20
	public string Text4; // 0x28
	public string Text3; // 0x30
	public uint Type; // 0x38
	public uint AvatarId4; // 0x3C
	public uint AvatarId3; // 0x40
	public uint AvatarId2; // 0x44
	public uint AvatarId1; // 0x48
	public uint Level; // 0x4C
	public uint Stage; // 0x50
	public uint ID; // 0x54

	// Methods

	// RVA: 0x4DDD100 Offset: 0x4DDD100 VA: 0x4DDD100 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDD15C Offset: 0x4DDD15C VA: 0x4DDD15C Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDD1B4 Offset: 0x4DDD1B4 VA: 0x4DDD1B4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDD20C Offset: 0x4DDD20C VA: 0x4DDD20C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDD264 Offset: 0x4DDD264 VA: 0x4DDD264 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDD49C Offset: 0x4DDD49C VA: 0x4DDD49C
	public void .ctor() { }

	// RVA: 0x4DDD524 Offset: 0x4DDD524 VA: 0x4DDD524
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDD570 Offset: 0x4DDD570 VA: 0x4DDD570
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDD578 Offset: 0x4DDD578 VA: 0x4DDD578
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDD580 Offset: 0x4DDD580 VA: 0x4DDD580
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
