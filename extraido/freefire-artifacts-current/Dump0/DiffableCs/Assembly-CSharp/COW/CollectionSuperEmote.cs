// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionSuperEmote : CSVBaseData, IGetId // TypeDefIndex: 11364
{

	// Fields
	public string Name; // 0x10
	public string UserTipsBG; // 0x18
	public string FloatingWords; // 0x20
	public string PreviewBG; // 0x28
	public string FloatWordBG; // 0x30
	public string Desc; // 0x38
	public string UseIcon; // 0x40
	public ResourceID UseIconUIFX; // 0x48
	public ResourceID Scene; // 0x4C
	public uint InteractiveAnim; // 0x50
	public float IngameCameraFinishLerpTime; // 0x54
	public ResourceID IngameCamera; // 0x58
	public float CutSceneTime; // 0x5C
	public float ChangeSceneTime; // 0x60
	public ResourceID SoundIngameChangeScene; // 0x64
	public ResourceID VFXIngameChangeScene; // 0x68
	public ResourceID PreviewVideo; // 0x6C
	public ResourceID SFXResourceId; // 0x70
	public ResourceID PreviewFemaleAnimVFX; // 0x74
	public ResourceID PreviewMaleAnimVFX; // 0x78
	public ResourceID PreviewFemaleAnim; // 0x7C
	public uint SortID; // 0x80
	public ResourceID PreviewMaleAnim; // 0x84
	public uint AnimationID; // 0x88
	public uint ItemID; // 0x8C
	public uint SourceType; // 0x90
	public bool NeedTeleport; // 0x94

	// Methods

	// RVA: 0x463804C Offset: 0x463804C VA: 0x463804C
	public CollectionPrivilegeTagType GetPrivilegeTagType() { }

	// RVA: 0x46380A4 Offset: 0x46380A4 VA: 0x46380A4
	public void GetAllResIds(ref List<ResourceID> resIdList) { }

	// RVA: 0x46386F4 Offset: 0x46386F4 VA: 0x46386F4
	public float GetAnimClipLength(bool isFemale) { }

	// RVA: 0x4638930 Offset: 0x4638930 VA: 0x4638930
	public ResourceID GetSuperEmoteAnimRes(bool isFemale) { }

	// RVA: 0x46389A4 Offset: 0x46389A4 VA: 0x46389A4
	public ResourceID GetSuperEmoteEffectAnimRes(bool isFemale) { }

	// RVA: 0x4638A18 Offset: 0x4638A18 VA: 0x4638A18 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4638A74 Offset: 0x4638A74 VA: 0x4638A74 Slot: 14
	public uint GetId() { }

	// RVA: 0x4638ACC Offset: 0x4638ACC VA: 0x4638ACC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4638B24 Offset: 0x4638B24 VA: 0x4638B24 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4638B7C Offset: 0x4638B7C VA: 0x4638B7C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4638FE8 Offset: 0x4638FE8 VA: 0x4638FE8
	public void .ctor() { }

	// RVA: 0x4639070 Offset: 0x4639070 VA: 0x4639070
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x46390BC Offset: 0x46390BC VA: 0x46390BC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x46390C4 Offset: 0x46390C4 VA: 0x46390C4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x46390CC Offset: 0x46390CC VA: 0x46390CC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
