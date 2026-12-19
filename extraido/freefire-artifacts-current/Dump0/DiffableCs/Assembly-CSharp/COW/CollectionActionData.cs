// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionActionData : CSVBaseData, IGetId // TypeDefIndex: 11327
{

	// Fields
	public string AnimationMaleIngame; // 0x10
	public ResourceID[] AnimationIngameResId; // 0x18
	public string VFXReviveFemaleIngame; // 0x20
	public string VFXReviveMaleIngame; // 0x28
	public string AnimationFemaleIngame; // 0x30
	public uint SortID; // 0x38
	public ResourceID VFXActionFemale; // 0x3C
	public ResourceID AnimationFemaleLobby; // 0x40
	public ResourceID VFXActionMale; // 0x44
	public ResourceID AnimationMaleLobby; // 0x48
	public ResourceID AnimationSoundIngame; // 0x4C
	public uint ItemID; // 0x50

	// Methods

	// RVA: 0x451B288 Offset: 0x451B288 VA: 0x451B288 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451B2E4 Offset: 0x451B2E4 VA: 0x451B2E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x451B33C Offset: 0x451B33C VA: 0x451B33C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451B394 Offset: 0x451B394 VA: 0x451B394 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451B3EC Offset: 0x451B3EC VA: 0x451B3EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451B66C Offset: 0x451B66C VA: 0x451B66C
	public void .ctor() { }

	// RVA: 0x451B6F4 Offset: 0x451B6F4 VA: 0x451B6F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451B740 Offset: 0x451B740 VA: 0x451B740
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451B748 Offset: 0x451B748 VA: 0x451B748
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451B750 Offset: 0x451B750 VA: 0x451B750
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
