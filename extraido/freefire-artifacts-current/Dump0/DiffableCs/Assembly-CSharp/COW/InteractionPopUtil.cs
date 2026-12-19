// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class InteractionPopUtil // TypeDefIndex: 24417
{

	// Fields
	private static ulong m_LastInviteTs; // 0x0

	// Methods

	// RVA: 0x438C688 Offset: 0x438C688 VA: 0x438C688
	public static CommonPopMenuData CreateInviteClan(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438C860 Offset: 0x438C860 VA: 0x438C860
	public static void CheckAndLogInformation(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438CB7C Offset: 0x438CB7C VA: 0x438CB7C
	public static CommonPopMenuData CreateLookInformation(UINavigationUtil.UINavigationFrom from, ulong id, string iconName = "") { }

	// RVA: 0x438CECC Offset: 0x438CECC VA: 0x438CECC
	public static CommonPopMenuData CreateWishList(UINavigationUtil.UINavigationFrom from, ulong id, string iconName = "") { }

	// RVA: 0x438D18C Offset: 0x438D18C VA: 0x438D18C
	public static CommonPopMenuData CreateAddFriends(UINavigationUtil.UINavigationFrom from, ulong id, EFriendAddFrom add_from, string region) { }

	// RVA: 0x438D39C Offset: 0x438D39C VA: 0x438D39C
	public static CommonPopMenuData CreateInviteTakePhoto(UINavigationUtil.UINavigationFrom from, ulong accountId) { }

	// RVA: 0x438D578 Offset: 0x438D578 VA: 0x438D578
	public static CommonPopMenuData CreateMarkFavorFriend(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438D750 Offset: 0x438D750 VA: 0x438D750
	public static CommonPopMenuData CreateCancleFavorFriend(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438D928 Offset: 0x438D928 VA: 0x438D928
	public static CommonPopMenuData CreateMute(UINavigationUtil.UINavigationFrom from, ulong id, bool mute) { }

	// RVA: 0x438DB64 Offset: 0x438DB64 VA: 0x438DB64
	public static CommonPopMenuData CreateSetFriendAlias(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438DD3C Offset: 0x438DD3C VA: 0x438DD3C
	public static CommonPopMenuData CreateGiftFriend(UINavigationUtil.UINavigationFrom from, FriendInfo friendInfo, EGiftStore_BuddyType type) { }

	// RVA: 0x438DF60 Offset: 0x438DF60 VA: 0x438DF60
	public static CommonPopMenuData CreateTeamKickOut(UINavigationUtil.UINavigationFrom from, object id) { }

	// RVA: 0x438E15C Offset: 0x438E15C VA: 0x438E15C
	public static CommonPopMenuData CreateTransferLeader(UINavigationUtil.UINavigationFrom from, ulong memberAccountId) { }

	// RVA: 0x438E33C Offset: 0x438E33C VA: 0x438E33C
	public static CommonPopMenuData CreateGroupKickOut(UINavigationUtil.UINavigationFrom from, object id) { }

	// RVA: 0x438E64C Offset: 0x438E64C VA: 0x438E64C
	public static CommonPopMenuData CreateCupTeamKickOut(UINavigationUtil.UINavigationFrom from, object id, int key) { }

	// RVA: 0x438E818 Offset: 0x438E818 VA: 0x438E818
	public static CommonPopMenuData CreateWhisper(UINavigationUtil.UINavigationFrom from, ulong id) { }

	// RVA: 0x438E9F4 Offset: 0x438E9F4 VA: 0x438E9F4
	public static CommonPopMenuData CreateReportPlayer(UINavigationUtil.UINavigationFrom from, ulong id, string nickName) { }

	// RVA: 0x438EBCC Offset: 0x438EBCC VA: 0x438EBCC
	public static CommonPopMenuData CreateReportPlayerInUGCGame(UINavigationUtil.UINavigationFrom from, ulong id, string nickName) { }

	// RVA: 0x438EDBC Offset: 0x438EDBC VA: 0x438EDBC
	public static CommonPopMenuData CreateReportGroupMemberInLobby(UINavigationUtil.UINavigationFrom from, ulong id, string nickName) { }

	// RVA: 0x438EF94 Offset: 0x438EF94 VA: 0x438EF94
	public static CommonPopMenuData CreateChampionshipTeam(UINavigationUtil.UINavigationFrom from, ulong teamID, uint championshipType) { }

	// RVA: 0x438F154 Offset: 0x438F154 VA: 0x438F154
	public static CommonPopMenuData CreateInviteGroup(UINavigationUtil.UINavigationFrom from, MessageInfo msgInfo) { }

	// RVA: 0x438F390 Offset: 0x438F390 VA: 0x438F390
	public static CommonPopMenuData CreateApplyJoinGroup(UINavigationUtil.UINavigationFrom from, MessageInfo msgInfo) { }

	// RVA: 0x438F57C Offset: 0x438F57C VA: 0x438F57C
	public static CommonPopMenuData CreateDeleteFriendGroup(UINavigationUtil.UINavigationFrom from, ulong id, string nickName) { }

	// RVA: 0x438F9A8 Offset: 0x438F9A8 VA: 0x438F9A8
	public static CommonPopMenuData CreateAddToBlackList(UINavigationUtil.UINavigationFrom from, ulong id, string nickName) { }

	// RVA: 0x438FB98 Offset: 0x438FB98 VA: 0x438FB98
	public static CommonPopMenuData CreatePlayerKick(RoomPopMeanData roomPopMeanData) { }

	// RVA: 0x438FD94 Offset: 0x438FD94 VA: 0x438FD94
	public static CommonPopMenuData CreatePlayerMoveToObser(RoomPlayerInfo m_info) { }

	// RVA: 0x438FFC4 Offset: 0x438FFC4 VA: 0x438FFC4
	public static CommonPopMenuData CreatePlayerMoveToPlay(RoomPlayerInfo m_info) { }

	// RVA: 0x43901F4 Offset: 0x43901F4 VA: 0x43901F4
	private static bool SwitchValidCheck(int from, int to, UIModelCustomRoom m_Model) { }

	// RVA: 0x439032C Offset: 0x439032C VA: 0x439032C
	public static CommonPopMenuData CreateCreatorMoveTo(int team_index) { }

	// RVA: 0x4390560 Offset: 0x4390560 VA: 0x4390560
	public static CommonPopMenuData CreateCreatorMoveFrom(int team_index) { }

	// RVA: 0x4390790 Offset: 0x4390790 VA: 0x4390790
	public static CommonPopMenuData CreateInviteToSocialArea(ulong id) { }

	// RVA: 0x4390990 Offset: 0x4390990 VA: 0x4390990
	public static CommonPopMenuData CreateInviteToTrainingArea(ulong id) { }

	// RVA: 0x4390B90 Offset: 0x4390B90 VA: 0x4390B90
	public static void OpenBriefBox(UINavigationUtil.UINavigationFrom from, object data, InteractionPopUtil.UIInteractionPoptype PopType, ulong userprofileid, Vector3 checkWindowLeftOrRightPos, string region = "", Vector3 WindowPos, bool showSwitchButton = true, Action onCloseAction, EventLogger.BriefBoxClickData clickData, bool hideWishListBtn = false, string nickName = "") { }

	[IDTag(0)]
	// RVA: 0x4393314 Offset: 0x4393314 VA: 0x4393314
	public static void OpenCommonInteractionPanel(UINavigationUtil.UINavigationFrom from, object data, InteractionPopUtil.UIInteractionPoptype PopType, ulong userprofileid, Vector3 pos, string iconName = "", string region = "") { }

	[IDTag(1)]
	// RVA: 0x439353C Offset: 0x439353C VA: 0x439353C
	public static void OpenCommonInteractionPanel(UINavigationUtil.UINavigationFrom from, object data, InteractionPopUtil.UIInteractionPoptype PopType, ulong userprofileid = 0, string iconName = "", string region = "") { }

	// RVA: 0x439362C Offset: 0x439362C VA: 0x439362C
	public static bool CheckIsNotCrossPlayer(ulong accountID) { }

	// RVA: 0x4390E80 Offset: 0x4390E80 VA: 0x4390E80
	public static List<CommonPopMenuData> CreateCommonInteractionMenuList(UINavigationUtil.UINavigationFrom from, object data, InteractionPopUtil.UIInteractionPoptype PopType, ulong accountID, string iconName = "", string region = "", bool hideWishListBtn = false, string nickName = "") { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIInteractionPoptype // TypeDefIndex: 24385
{

	// Fields
	public long value__; // 0x0
	public const InteractionPopUtil.UIInteractionPoptype None = 0;
	public const InteractionPopUtil.UIInteractionPoptype LookInformation = 2;
	public const InteractionPopUtil.UIInteractionPoptype AddFriends = 4;
	public const InteractionPopUtil.UIInteractionPoptype InviteClan = 8;
	public const InteractionPopUtil.UIInteractionPoptype GiftFriend = 16;
	public const InteractionPopUtil.UIInteractionPoptype Whisper = 32;
	public const InteractionPopUtil.UIInteractionPoptype TeamKickOut = 64;
	public const InteractionPopUtil.UIInteractionPoptype ChampionshipTeam = 128;
	public const InteractionPopUtil.UIInteractionPoptype InviteGroup = 256;
	public const InteractionPopUtil.UIInteractionPoptype ApplyJoinGroup = 512;
	public const InteractionPopUtil.UIInteractionPoptype DeleteFriend = 1024;
	public const InteractionPopUtil.UIInteractionPoptype AddToBlackList = 2048;
	public const InteractionPopUtil.UIInteractionPoptype GroupKickOut = 4096;
	public const InteractionPopUtil.UIInteractionPoptype MarkFavorFriend = 8192;
	public const InteractionPopUtil.UIInteractionPoptype CancleFavorFriend = 16384;
	public const InteractionPopUtil.UIInteractionPoptype PlayerKick = 32768;
	public const InteractionPopUtil.UIInteractionPoptype CreatorMoveTo = 65536;
	public const InteractionPopUtil.UIInteractionPoptype CreatorMoveFrom = 131072;
	public const InteractionPopUtil.UIInteractionPoptype PlayerMoveToObser = 262144;
	public const InteractionPopUtil.UIInteractionPoptype PlayerMoveToPlay = 524288;
	public const InteractionPopUtil.UIInteractionPoptype RoomLookInfo = 1048576;
	public const InteractionPopUtil.UIInteractionPoptype RoomAddFriend = 2097152;
	public const InteractionPopUtil.UIInteractionPoptype ReportChat = 4194304;
	public const InteractionPopUtil.UIInteractionPoptype CupTeamKickOut = 8388608;
	public const InteractionPopUtil.UIInteractionPoptype ExcludeSetFriendAlias = 16777216;
	public const InteractionPopUtil.UIInteractionPoptype ReportGroupMemberInLobby = 33554432;
	public const InteractionPopUtil.UIInteractionPoptype Mute = 67108864;
	public const InteractionPopUtil.UIInteractionPoptype UnMute = 134217728;
	public const InteractionPopUtil.UIInteractionPoptype ReportPlayerInLobby = 536870912;
	public const InteractionPopUtil.UIInteractionPoptype TransferLeader = 1073741824;
	public const InteractionPopUtil.UIInteractionPoptype InviteToTrainingArea = -2147483648;
	public const InteractionPopUtil.UIInteractionPoptype InviteToSocialArea = 4294967296;
	public const InteractionPopUtil.UIInteractionPoptype InviteToTakePhoto = 8589934592;
	public const InteractionPopUtil.UIInteractionPoptype ReportPlayerInUGCGame = 17179869184;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24386
{

	// Fields
	public static readonly InteractionPopUtil.<>c <>9; // 0x0
	public static Action<object> <>9__3_1; // 0x8
	public static Action<object> <>9__4_0; // 0x10
	public static Action<object> <>9__12_0; // 0x18
	public static Action<object> <>9__26_0; // 0x20
	public static Action<object> <>9__27_0; // 0x28
	public static Action<object> <>9__30_0; // 0x30

	// Methods

	// RVA: 0x4393738 Offset: 0x4393738 VA: 0x4393738
	private static void .cctor() { }

	// RVA: 0x439379C Offset: 0x439379C VA: 0x439379C
	public void .ctor() { }

	// RVA: 0x43937A4 Offset: 0x43937A4 VA: 0x43937A4
	internal void <CreateLookInformation>b__3_1(object obj) { }

	// RVA: 0x4393A68 Offset: 0x4393A68 VA: 0x4393A68
	internal void <CreateWishList>b__4_0(object obj) { }

	// RVA: 0x4393D2C Offset: 0x4393D2C VA: 0x4393D2C
	internal void <CreateTeamKickOut>b__12_0(object e) { }

	// RVA: 0x4393FD0 Offset: 0x4393FD0 VA: 0x4393FD0
	internal void <CreatePlayerMoveToObser>b__26_0(object e) { }

	// RVA: 0x43940A8 Offset: 0x43940A8 VA: 0x43940A8
	internal void <CreatePlayerMoveToPlay>b__27_0(object e) { }

	// RVA: 0x43942E8 Offset: 0x43942E8 VA: 0x43942E8
	internal void <CreateCreatorMoveFrom>b__30_0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 24387
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x438DD34 Offset: 0x438DD34 VA: 0x438DD34
	public void .ctor() { }

	// RVA: 0x43943FC Offset: 0x43943FC VA: 0x43943FC
	internal void <CreateSetFriendAlias>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 24388
{

	// Fields
	public UINavigationUtil.UINavigationFrom from; // 0x10
	public FriendInfo friendInfo; // 0x18
	public EGiftStore_BuddyType type; // 0x20
	public EGiftSendSource giftSource; // 0x24

	// Methods

	// RVA: 0x438DF58 Offset: 0x438DF58 VA: 0x438DF58
	public void .ctor() { }

	// RVA: 0x43945B0 Offset: 0x43945B0 VA: 0x43945B0
	internal void <CreateGiftFriend>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 24389
{

	// Fields
	public object e; // 0x10

	// Methods

	// RVA: 0x4393FC8 Offset: 0x4393FC8 VA: 0x4393FC8
	public void .ctor() { }

	// RVA: 0x43948D8 Offset: 0x43948D8 VA: 0x43948D8
	internal void <CreateTeamKickOut>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 24390
{

	// Fields
	public ulong memberAccountId; // 0x10

	// Methods

	// RVA: 0x438E334 Offset: 0x438E334 VA: 0x438E334
	public void .ctor() { }

	// RVA: 0x43949A0 Offset: 0x43949A0 VA: 0x43949A0
	internal void <CreateTransferLeader>b__0(object id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 24391
{

	// Fields
	public object id; // 0x10
	public string memberName; // 0x18

	// Methods

	// RVA: 0x438E644 Offset: 0x438E644 VA: 0x438E644
	public void .ctor() { }

	// RVA: 0x4394B68 Offset: 0x4394B68 VA: 0x4394B68
	internal bool <CreateGroupKickOut>b__1(GroupMemberInfo temp) { }

	// RVA: 0x4394BF8 Offset: 0x4394BF8 VA: 0x4394BF8
	internal void <CreateGroupKickOut>b__0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_1 // TypeDefIndex: 24392
{

	// Fields
	public object e; // 0x10

	// Methods

	// RVA: 0x4394F04 Offset: 0x4394F04 VA: 0x4394F04
	public void .ctor() { }

	// RVA: 0x4394F0C Offset: 0x4394F0C VA: 0x4394F0C
	internal void <CreateGroupKickOut>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 24393
{

	// Fields
	public int key; // 0x10

	// Methods

	// RVA: 0x438E810 Offset: 0x438E810 VA: 0x438E810
	public void .ctor() { }

	// RVA: 0x4394FD4 Offset: 0x4394FD4 VA: 0x4394FD4
	internal void <CreateCupTeamKickOut>b__0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 24394
{

	// Fields
	public object e; // 0x10
	public InteractionPopUtil.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4395284 Offset: 0x4395284 VA: 0x4395284
	public void .ctor() { }

	// RVA: 0x439528C Offset: 0x439528C VA: 0x439528C
	internal void <CreateCupTeamKickOut>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 24395
{

	// Fields
	public ulong id; // 0x10
	public UINavigationUtil.UINavigationFrom from; // 0x18

	// Methods

	// RVA: 0x438E9EC Offset: 0x438E9EC VA: 0x438E9EC
	public void .ctor() { }

	// RVA: 0x4395364 Offset: 0x4395364 VA: 0x4395364
	internal void <CreateWhisper>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 24396
{

	// Fields
	public string nickName; // 0x10
	public ulong id; // 0x18
	public UINavigationUtil.UINavigationFrom from; // 0x20

	// Methods

	// RVA: 0x438EBC4 Offset: 0x438EBC4 VA: 0x438EBC4
	public void .ctor() { }

	// RVA: 0x4395460 Offset: 0x4395460 VA: 0x4395460
	internal void <CreateReportPlayer>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 24397
{

	// Fields
	public ulong id; // 0x10
	public string nickName; // 0x18

	// Methods

	// RVA: 0x438EDB4 Offset: 0x438EDB4 VA: 0x438EDB4
	public void .ctor() { }

	// RVA: 0x4395744 Offset: 0x4395744 VA: 0x4395744
	internal void <CreateReportPlayerInUGCGame>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 24398
{

	// Fields
	public string nickName; // 0x10
	public ulong id; // 0x18
	public UINavigationUtil.UINavigationFrom from; // 0x20

	// Methods

	// RVA: 0x438EF8C Offset: 0x438EF8C VA: 0x438EF8C
	public void .ctor() { }

	// RVA: 0x4395B00 Offset: 0x4395B00 VA: 0x4395B00
	internal void <CreateReportGroupMemberInLobby>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 24399
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x438C858 Offset: 0x438C858 VA: 0x438C858
	public void .ctor() { }

	// RVA: 0x4395DE4 Offset: 0x4395DE4 VA: 0x4395DE4
	internal void <CreateInviteClan>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 24400
{

	// Fields
	public UINavigationUtil.UINavigationFrom from; // 0x10
	public uint championshipType; // 0x14
	public ulong teamID; // 0x18

	// Methods

	// RVA: 0x438F14C Offset: 0x438F14C VA: 0x438F14C
	public void .ctor() { }

	// RVA: 0x4395EF8 Offset: 0x4395EF8 VA: 0x4395EF8
	internal void <CreateChampionshipTeam>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 24401
{

	// Fields
	public InviteGroupPopMenuData data; // 0x10
	public UINavigationUtil.UINavigationFrom from; // 0x18

	// Methods

	// RVA: 0x438F388 Offset: 0x438F388 VA: 0x438F388
	public void .ctor() { }

	// RVA: 0x4395FA8 Offset: 0x4395FA8 VA: 0x4395FA8
	internal void <CreateInviteGroup>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 24402
{

	// Fields
	public MessageInfo msgInfo; // 0x10
	public UINavigationUtil.UINavigationFrom from; // 0x18

	// Methods

	// RVA: 0x438F574 Offset: 0x438F574 VA: 0x438F574
	public void .ctor() { }

	// RVA: 0x43961F0 Offset: 0x43961F0 VA: 0x43961F0
	internal void <CreateApplyJoinGroup>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 24403
{

	// Fields
	public string info; // 0x10
	public ulong id; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x438F9A0 Offset: 0x438F9A0 VA: 0x438F9A0
	public void .ctor() { }

	// RVA: 0x4396364 Offset: 0x4396364 VA: 0x4396364
	internal void <CreateDeleteFriendGroup>b__0(object obj) { }

	// RVA: 0x4396670 Offset: 0x4396670 VA: 0x4396670
	internal void <CreateDeleteFriendGroup>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 24404
{

	// Fields
	public ulong id; // 0x10
	public string nickName; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x438FB90 Offset: 0x438FB90 VA: 0x438FB90
	public void .ctor() { }

	// RVA: 0x43967BC Offset: 0x43967BC VA: 0x43967BC
	internal void <CreateAddToBlackList>b__0(object obj) { }

	// RVA: 0x4396C48 Offset: 0x4396C48 VA: 0x4396C48
	internal void <CreateAddToBlackList>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 24405
{

	// Fields
	public RoomPopMeanData roomPopMeanData; // 0x10

	// Methods

	// RVA: 0x438FD8C Offset: 0x438FD8C VA: 0x438FD8C
	public void .ctor() { }

	// RVA: 0x4396CCC Offset: 0x4396CCC VA: 0x4396CCC
	internal void <CreatePlayerKick>b__0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_1 // TypeDefIndex: 24406
{

	// Fields
	public RoomPlayerInfo d; // 0x10

	// Methods

	// RVA: 0x4397298 Offset: 0x4397298 VA: 0x4397298
	public void .ctor() { }

	// RVA: 0x43972A0 Offset: 0x43972A0 VA: 0x43972A0
	internal void <CreatePlayerKick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 24407
{

	// Fields
	public UIModelCustomRoom m_Model; // 0x10

	// Methods

	// RVA: 0x4390558 Offset: 0x4390558 VA: 0x4390558
	public void .ctor() { }

	// RVA: 0x439732C Offset: 0x439732C VA: 0x439732C
	internal void <CreateCreatorMoveTo>b__0(object e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_1 // TypeDefIndex: 24408
{

	// Fields
	public int from; // 0x10
	public int to; // 0x14
	public InteractionPopUtil.<>c__DisplayClass29_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4397814 Offset: 0x4397814 VA: 0x4397814
	public void .ctor() { }

	// RVA: 0x439781C Offset: 0x439781C VA: 0x439781C
	internal void <CreateCreatorMoveTo>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 24409
{

	// Fields
	public ulong id; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x4390988 Offset: 0x4390988 VA: 0x4390988
	public void .ctor() { }

	// RVA: 0x43978F8 Offset: 0x43978F8 VA: 0x43978F8
	internal void <CreateInviteToSocialArea>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 24410
{

	// Fields
	public ulong id; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x4390B88 Offset: 0x4390B88 VA: 0x4390B88
	public void .ctor() { }

	// RVA: 0x4397BC4 Offset: 0x4397BC4 VA: 0x4397BC4
	internal void <CreateInviteToTrainingArea>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 24411
{

	// Fields
	public UINavigationUtil.UINavigationFrom from; // 0x10
	public ulong id; // 0x18

	// Methods

	// RVA: 0x438CEC4 Offset: 0x438CEC4 VA: 0x438CEC4
	public void .ctor() { }

	// RVA: 0x4397E90 Offset: 0x4397E90 VA: 0x4397E90
	internal void <CreateLookInformation>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 24412
{

	// Fields
	public ulong id; // 0x10
	public EFriendAddFrom add_from; // 0x18
	public string region; // 0x20
	public UINavigationUtil.UINavigationFrom from; // 0x28

	// Methods

	// RVA: 0x438D394 Offset: 0x438D394 VA: 0x438D394
	public void .ctor() { }

	// RVA: 0x4398188 Offset: 0x4398188 VA: 0x4398188
	internal void <CreateAddFriends>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 24413
{

	// Fields
	public ulong accountId; // 0x10
	public UINavigationUtil.UINavigationFrom from; // 0x18

	// Methods

	// RVA: 0x438D570 Offset: 0x438D570 VA: 0x438D570
	public void .ctor() { }

	// RVA: 0x4398400 Offset: 0x4398400 VA: 0x4398400
	internal void <CreateInviteTakePhoto>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 24414
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x438D748 Offset: 0x438D748 VA: 0x438D748
	public void .ctor() { }

	// RVA: 0x43987CC Offset: 0x43987CC VA: 0x43987CC
	internal void <CreateMarkFavorFriend>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 24415
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x438D920 Offset: 0x438D920 VA: 0x438D920
	public void .ctor() { }

	// RVA: 0x439893C Offset: 0x439893C VA: 0x439893C
	internal void <CreateCancleFavorFriend>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 24416
{

	// Fields
	public ulong id; // 0x10
	public bool mute; // 0x18

	// Methods

	// RVA: 0x438DB5C Offset: 0x438DB5C VA: 0x438DB5C
	public void .ctor() { }

	// RVA: 0x4398A00 Offset: 0x4398A00 VA: 0x4398A00
	internal void <CreateMute>b__0(object obj) { }
}
