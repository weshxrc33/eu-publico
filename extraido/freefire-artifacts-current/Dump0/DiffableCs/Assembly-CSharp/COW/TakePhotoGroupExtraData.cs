// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TakePhotoGroupExtraData // TypeDefIndex: 23527
{

	// Fields
	public List<TakePhotoGroupFriendInfo> SpecialShowFriends; // 0x10
	public ResourceID SpecificBG; // 0x18
	public uint TemplateMemberMinCnt; // 0x1C
	public uint TemplateMemberMaxCnt; // 0x20
	public bool IsSeasonReplayBR; // 0x24
	public uint SeasonReplayTab; // 0x28
	public uint TemplateId; // 0x2C
	public List<ulong> SelectedFriendIds; // 0x30
	public Dictionary<ulong, List<SeasonReplayFriendData>> DicReplayFriendData; // 0x38
	public ECGroupPhotoGoposFrom GroupPhotoGoposFrom; // 0x40
	public JAOINJHFCPM LadderMatchMode; // 0x44
	public uint LocalAvatarTransformId; // 0x48
	public EAvatarModelIngameType LocalAvatarTransformLevel; // 0x4C

	// Methods

	// RVA: 0x4008434 Offset: 0x4008434 VA: 0x4008434
	public void .ctor() { }
}
