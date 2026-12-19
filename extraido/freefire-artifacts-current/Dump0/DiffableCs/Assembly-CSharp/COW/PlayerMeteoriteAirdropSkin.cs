// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayerMeteoriteAirdropSkin : CSVBaseData, IGetId // TypeDefIndex: 11790
{

	// Fields
	public string WarningTipsKey; // 0x10
	public string LandedTipsKey; // 0x18
	public string Style; // 0x20
	public uint MarkQuickChatID; // 0x28
	public ResourceID WarningVfxResID; // 0x2C
	public ResourceID BurningLoopSoundResID; // 0x30
	public ResourceID LandingSoundResID; // 0x34
	public ResourceID FallingLoopSoundResID; // 0x38
	public ResourceID MarkerPrefabResID; // 0x3C
	public ResourceID MapIconPrefabResID; // 0x40
	public ResourceID ModelVfxResID; // 0x44
	public uint id; // 0x48
	public ResourceID TipsIconResID; // 0x4C
	public ResourceID MapIconBoomVfxResID; // 0x50
	public ResourceID FallingVfxResID; // 0x54
	public ResourceID LightPillarVfxResID; // 0x58
	public ResourceID MainPrefabResID; // 0x5C
	public ResourceID BoomVfxResID; // 0x60

	// Methods

	// RVA: 0x4F2AF74 Offset: 0x4F2AF74 VA: 0x4F2AF74 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2AFD0 Offset: 0x4F2AFD0 VA: 0x4F2AFD0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2B028 Offset: 0x4F2B028 VA: 0x4F2B028 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2B080 Offset: 0x4F2B080 VA: 0x4F2B080 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2B0D8 Offset: 0x4F2B0D8 VA: 0x4F2B0D8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2AE44 Offset: 0x4F2AE44 VA: 0x4F2AE44
	public void .ctor() { }

	// RVA: 0x4F2B3F8 Offset: 0x4F2B3F8 VA: 0x4F2B3F8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2B444 Offset: 0x4F2B444 VA: 0x4F2B444
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2B44C Offset: 0x4F2B44C VA: 0x4F2B44C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2B454 Offset: 0x4F2B454 VA: 0x4F2B454
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
