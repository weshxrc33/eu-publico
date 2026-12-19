// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PrivilegeIconConfig : CSVBaseData, IGetId // TypeDefIndex: 11803
{

	// Fields
	public uint ID; // 0x10
	public string Name; // 0x18
	public uint Type; // 0x20
	public uint LevelID; // 0x24
	public ResourceID IconSprite; // 0x28
	public ResourceID IconSpriteIngame; // 0x2C
	public string IconSpriteCollection; // 0x30
	public ResourceID IconVFX; // 0x38
	public bool InGameShow; // 0x3C
	public ResourceID IconSpriteCollectionTex; // 0x40

	// Methods

	// RVA: 0x4F2DEF8 Offset: 0x4F2DEF8 VA: 0x4F2DEF8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2DF54 Offset: 0x4F2DF54 VA: 0x4F2DF54 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2DFAC Offset: 0x4F2DFAC VA: 0x4F2DFAC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2E004 Offset: 0x4F2E004 VA: 0x4F2E004 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2E05C Offset: 0x4F2E05C VA: 0x4F2E05C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2E250 Offset: 0x4F2E250 VA: 0x4F2E250
	internal PrivilegeIconConfig CopyForRole(uint role) { }

	// RVA: 0x4F2E324 Offset: 0x4F2E324 VA: 0x4F2E324
	public void .ctor() { }

	// RVA: 0x4F2E3AC Offset: 0x4F2E3AC VA: 0x4F2E3AC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2E3F8 Offset: 0x4F2E3F8 VA: 0x4F2E3F8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2E400 Offset: 0x4F2E400 VA: 0x4F2E400
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2E408 Offset: 0x4F2E408 VA: 0x4F2E408
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
