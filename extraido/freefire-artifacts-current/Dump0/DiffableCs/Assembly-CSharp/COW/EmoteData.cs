// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EmoteData : CSVBaseData // TypeDefIndex: 11353
{

	// Fields
	public ResourceID LeadDancerVFX; // 0x10
	public EmoteDuoInfo DuoInfo; // 0x18
	public const uint PRIME_SETSHARE_LOBBY_ANIM_EMOTE_ID = 520094212;
	public List<CollectionPrivilegeTagData> Privileges; // 0x20
	public uint FollowDanceLeadID; // 0x28
	public uint DanceGroupLeadID; // 0x2C
	public EDanceGroupSide DanceGroupSide; // 0x30
	public ResourceID FreezeLoopSFXResID; // 0x34
	private static readonly ResourceID[] s_EmptyResourceIDs; // 0x0
	public Vector3 LobbyPreviewPositionParam; // 0x38
	public Vector3 LobbyPositionParam; // 0x44
	public ResourceID[] VFXMaleIngame; // 0x50
	public ResourceID[] VFXMaleSystem; // 0x58
	public ResourceID[] VFXFemaleIngame; // 0x60
	public ResourceID[] VFXFemaleSystem; // 0x68
	public int[] HideClothEffectSlots; // 0x70
	public ResourceID[] SFXResourceID; // 0x78
	public string SFXResourceidleId; // 0x80
	public float[] MaleFootStepPlayTiming; // 0x88
	public float[] FemaleFootStepPlayTiming; // 0x90
	public float[] DashMaleFootStepPlayTiming; // 0x98
	public float[] DashFemaleFootStepPlayTiming; // 0xA0
	public string DanceJoinIcon; // 0xA8
	public ESourceType sourceTypeKey; // 0xB0
	public ResourceID AnimationFemaleIdleID; // 0xB4
	public ResourceID animationResIDFemale; // 0xB8
	public ResourceID DashFootStepsResID; // 0xBC
	public ResourceID DashAnimationFemaleID; // 0xC0
	public ResourceID DashAnimationMaleID; // 0xC4
	public float DashEmoteSpeed; // 0xC8
	public float MoveEmoteSpeed; // 0xCC
	public float VolumeDecay; // 0xD0
	public uint DanceGroupRightID; // 0xD4
	public ResourceID FootStepsResID; // 0xD8
	public ResourceID animationResIDMale; // 0xDC
	public uint sortId; // 0xE0
	public ResourceID PreviewAnimationMaleCameraID; // 0xE4
	public uint DanceGroupLeftID; // 0xE8
	public ResourceID VFXFeMalePreview; // 0xEC
	public ResourceID VFXMalePreview; // 0xF0
	public ResourceID AnimationMaleIdleID; // 0xF4
	public uint DancePoolFollowerEmoteID; // 0xF8
	public ResourceID AnimationMaleCameraID; // 0xFC
	public ResourceID PreviewAnimationFemaleCameraID; // 0x100
	public uint iID; // 0x104
	public ResourceID inGameSceneIconResID; // 0x108
	public float DanceDistanceValue; // 0x10C
	public ResourceID propIDHead; // 0x110
	public uint PreviewDanceEmoteID; // 0x114
	public ResourceID propIDLeft; // 0x118
	public ResourceID propID; // 0x11C
	public ResourceID AnimationFemaleCameraID; // 0x120
	public uint FollowDanceID; // 0x124
	public ResourceID propIDRight; // 0x128
	public bool is_random; // 0x12C
	public bool IsDancePoolEmote; // 0x12D
	public bool IsSoundEmote; // 0x12E
	public bool IsMoveEmote; // 0x12F
	public bool IsLeadEmote; // 0x130
	public bool IsLeadEmoteIngame; // 0x131
	public bool IsFollowMoveEmote; // 0x132
	public bool StayPrivilegeTag; // 0x133
	public bool InfoPrivilegeTag; // 0x134
	public bool IsShowTextEmote; // 0x135
	public bool DynamicMoveSound; // 0x136

	// Properties
	public CooperateEmoteData CooperateInfo { get; }
	public bool HasFollowDanceEmote { get; }
	public bool HasFollowDanceLeadEmote { get; }
	public bool IsDanceGroupEmote { get; }
	public bool IsFollowDanceOrDanceGroupEmote { get; }
	public bool IsDanceGroupSideEmote { get; }

	// Methods

	// RVA: 0x462AAE8 Offset: 0x462AAE8 VA: 0x462AAE8
	public CooperateEmoteData get_CooperateInfo() { }

	// RVA: 0x462ABD0 Offset: 0x462ABD0 VA: 0x462ABD0 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x462AC4C Offset: 0x462AC4C VA: 0x462AC4C
	private ResourceID ParseFreezeLoopSFXResourceId(string input) { }

	// RVA: 0x462ADD4 Offset: 0x462ADD4 VA: 0x462ADD4
	public bool HasFreezeLoopSFX(EDuoEmoteStage duoEmoteStage = 0) { }

	// RVA: 0x462AE98 Offset: 0x462AE98 VA: 0x462AE98
	public ResourceID GetFreezeLoopSFXResourceID(EDuoEmoteStage duoEmoteStage = 0) { }

	// RVA: 0x462AF98 Offset: 0x462AF98 VA: 0x462AF98
	public bool IsFreezeLoopSameAsEntrySFX(EDuoEmoteStage duoEmoteStage = 0, int index = 0) { }

	// RVA: 0x462B208 Offset: 0x462B208 VA: 0x462B208 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x462AB40 Offset: 0x462AB40 VA: 0x462AB40
	public CooperateEmoteData GetCooperateInfo() { }

	// RVA: 0x462C0B4 Offset: 0x462C0B4 VA: 0x462C0B4
	public bool HasMoveEmoteDashAnimRes(bool isFemale) { }

	// RVA: 0x462C19C Offset: 0x462C19C VA: 0x462C19C
	public EmotionRandomEffInfo GetRandomEffRes(bool islobby, bool isFemale) { }

	// RVA: 0x462C3A4 Offset: 0x462C3A4 VA: 0x462C3A4
	public ResourceID GetRandomEffResByIdx(bool isLobby, bool isFemale, uint idx) { }

	// RVA: 0x462C4D0 Offset: 0x462C4D0 VA: 0x462C4D0
	public int GetRandomEffCnt(bool islobby, bool isFemale) { }

	// RVA: 0x462C578 Offset: 0x462C578 VA: 0x462C578
	public int GetIndexByEffRes(bool islobby, bool isFemale, ResourceID effRes) { }

	// RVA: 0x462C65C Offset: 0x462C65C VA: 0x462C65C
	public bool IsBattaleFlagEmote() { }

	// RVA: 0x462C6F8 Offset: 0x462C6F8 VA: 0x462C6F8
	public bool CanLoop(EDuoEmoteStage duoEmoteStage = 0) { }

	// RVA: 0x462C77C Offset: 0x462C77C VA: 0x462C77C
	public bool HasIdleEmotion(bool isFemale, EDuoEmoteStage duoEmoteStage = 0) { }

	// RVA: 0x462C850 Offset: 0x462C850 VA: 0x462C850
	public ResourceID GetIdleEmotionIdleResourceID(bool isFemale, EDuoEmoteStage duoEmoteStage, bool isPreview = false) { }

	// RVA: 0x462CA60 Offset: 0x462CA60 VA: 0x462CA60
	public uint GetFollowMoveEmoteLeaderID() { }

	// RVA: 0x462CAB8 Offset: 0x462CAB8 VA: 0x462CAB8
	public uint GetFollowMoveEmoteFollowerID() { }

	// RVA: 0x462CB2C Offset: 0x462CB2C VA: 0x462CB2C
	public ResourceID GetEmotionResourceID(bool isFemale, EDuoEmoteStage duoEmoteStage, bool isPreview = false) { }

	// RVA: 0x462B0C4 Offset: 0x462B0C4 VA: 0x462B0C4
	public ResourceID GetEmoteSoundResID(EDuoEmoteStage duoEmoteStage, int index = 0) { }

	// RVA: 0x462CD94 Offset: 0x462CD94 VA: 0x462CD94
	public int GetSoundResIDCount(EDuoEmoteStage duoEmoteStage = 0) { }

	// RVA: 0x462CE38 Offset: 0x462CE38 VA: 0x462CE38
	public ResourceID GetSoundResID(EDuoEmoteStage duoEmoteStage) { }

	// RVA: 0x462CFE0 Offset: 0x462CFE0 VA: 0x462CFE0
	public float[] GetFootStepTimeing(bool isFemale, bool isFastRun = false) { }

	// RVA: 0x462D094 Offset: 0x462D094 VA: 0x462D094
	private void AddPrivilege(CollectionPrivilegeTagType type) { }

	// RVA: 0x462D1DC Offset: 0x462D1DC VA: 0x462D1DC
	public void AddPrivileges() { }

	// RVA: 0x462DB64 Offset: 0x462DB64 VA: 0x462DB64
	public bool get_HasFollowDanceEmote() { }

	// RVA: 0x462DBDC Offset: 0x462DBDC VA: 0x462DBDC
	public bool get_HasFollowDanceLeadEmote() { }

	// RVA: 0x462DC54 Offset: 0x462DC54 VA: 0x462DC54
	public bool get_IsDanceGroupEmote() { }

	// RVA: 0x462DA74 Offset: 0x462DA74 VA: 0x462DA74
	public bool get_IsFollowDanceOrDanceGroupEmote() { }

	// RVA: 0x462DCCC Offset: 0x462DCCC VA: 0x462DCCC
	public bool get_IsDanceGroupSideEmote() { }

	// RVA: 0x462DD2C Offset: 0x462DD2C VA: 0x462DD2C
	public uint GetDanceGroupSideEmoteID(Vector3 leaderPos, Vector3 leaderForward, Vector3 memberPos) { }

	// RVA: 0x462DE98 Offset: 0x462DE98 VA: 0x462DE98
	private ResourceID[] GetVfxList(bool isInGame, bool isFemale) { }

	// RVA: 0x462DF54 Offset: 0x462DF54 VA: 0x462DF54
	public ResourceID GetEffectResIdByIdx(uint idx, bool isFemale, bool isInGame) { }

	// RVA: 0x462E0C8 Offset: 0x462E0C8 VA: 0x462E0C8
	public void GetAllResIds(ref List<ResourceID> resIdList) { }

	// RVA: 0x462FB58 Offset: 0x462FB58 VA: 0x462FB58
	public ResourceID GetPreviewVFXResource() { }

	// RVA: 0x462FC04 Offset: 0x462FC04 VA: 0x462FC04
	public ResourceID GetEmoteAnimRes(bool isFemale, EDuoEmoteStage duoEmoteStage = 0, bool isPreview = false) { }

	[IDTag(0)]
	// RVA: 0x462FC8C Offset: 0x462FC8C VA: 0x462FC8C
	public List<TeammateEmoteInfo> BuildRandEffectResIdx(ulong localAccountId, List<GroupMemberInfo> member, bool isInGame) { }

	[IDTag(0)]
	// RVA: 0x46300DC Offset: 0x46300DC VA: 0x46300DC
	public List<TeammateEmoteInfo> BuildCooperateEmoteInEmoteLeader(ulong accountId, bool isInGame, bool isFemale) { }

	[IDTag(1)]
	// RVA: 0x46302B4 Offset: 0x46302B4 VA: 0x46302B4
	public List<TeammateEmoteInfo> BuildCooperateEmoteInEmoteLeader(ulong localAccountId, List<GroupMemberInfo> members, bool isInGame, bool isFemale) { }

	[IDTag(0)]
	// RVA: 0x46306C8 Offset: 0x46306C8 VA: 0x46306C8
	public List<TeammateEmoteInfo> BuildFollowEmoteTeammateInfo(ulong accountId, bool isInGame, bool isFemale) { }

	[IDTag(1)]
	// RVA: 0x4630968 Offset: 0x4630968 VA: 0x4630968
	public List<TeammateEmoteInfo> BuildFollowEmoteTeammateInfo(ulong localAccountId, List<GroupMemberInfo> members, bool isInGame, bool isFemale) { }

	// RVA: 0x4630D48 Offset: 0x4630D48 VA: 0x4630D48
	public List<TeammateEmoteInfo> BuildRandEffectResIdxInDanceLeader(ulong localAccountId, List<GroupMemberInfo> member, bool isInGame) { }

	// RVA: 0x4631290 Offset: 0x4631290 VA: 0x4631290
	public List<TeammateEmoteInfo> BuildRandEffectResIdxInDanceFollow(ulong localAccountId, List<GroupMemberInfo> member, bool isInGame) { }

	[IDTag(1)]
	// RVA: 0x463189C Offset: 0x463189C VA: 0x463189C
	public List<TeammateEmoteInfo> BuildRandEffectResIdx(ulong accountId, bool isFemale, bool isInGame) { }

	[IDTag(0)]
	// RVA: 0x462BDB0 Offset: 0x462BDB0 VA: 0x462BDB0
	private ResourceID[] ReadResourceIdArray(string columnName, string[] headers, string[] values, char separator = ';') { }

	[IDTag(1)]
	// RVA: 0x4631AC4 Offset: 0x4631AC4 VA: 0x4631AC4
	private ResourceID[] ReadResourceIdArray(string input) { }

	// RVA: 0x4631D84 Offset: 0x4631D84 VA: 0x4631D84 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4631DE0 Offset: 0x4631DE0 VA: 0x4631DE0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x463265C Offset: 0x463265C VA: 0x463265C
	public void .ctor() { }

	// RVA: 0x463275C Offset: 0x463275C VA: 0x463275C
	private static void .cctor() { }

	// RVA: 0x46327D4 Offset: 0x46327D4 VA: 0x46327D4
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x46327DC Offset: 0x46327DC VA: 0x46327DC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x46327E4 Offset: 0x46327E4 VA: 0x46327E4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4632830 Offset: 0x4632830 VA: 0x4632830
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11352
{

	// Fields
	public static readonly EmoteData.<>c <>9; // 0x0
	public static Comparison<CollectionPrivilegeTagData> <>9__34_0; // 0x8

	// Methods

	// RVA: 0x4632838 Offset: 0x4632838 VA: 0x4632838
	private static void .cctor() { }

	// RVA: 0x463289C Offset: 0x463289C VA: 0x463289C
	public void .ctor() { }

	// RVA: 0x46328A4 Offset: 0x46328A4 VA: 0x46328A4
	internal int <AddPrivileges>b__34_0(CollectionPrivilegeTagData x, CollectionPrivilegeTagData y) { }
}
