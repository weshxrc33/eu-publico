// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EGameServer // TypeDefIndex: 6544
{

	// Methods

	// RVA: 0x3985AB4 Offset: 0x3985AB4 VA: 0x3985AB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 6540
{

	// Fields
	public int value__; // 0x0
	public const EGameServer.Proto Proto_NONE = 0;
	public const EGameServer.Proto Proto_START_GAMESERVER = 1;
	public const EGameServer.Proto Proto_UGC_DEBUG_START = 2;
	public const EGameServer.Proto Proto_JOIN_GAMESERVER = 3;
	public const EGameServer.Proto Proto_NOTI_DROP_MATCH = 8;
	public const EGameServer.Proto Proto_NOTI_PUNISH_PLAYER = 9;
	public const EGameServer.Proto Proto_NOTI_HIPPO_ABANDONMATCH = 10;
	public const EGameServer.Proto Proto_CROSS_MAP_MATCHMAKING_SUSS = 11;
	public const EGameServer.Proto Proto_CROSS_MAP_MATCHMAKING_FAILED = 12;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_CLOTHES = 13;
	public const EGameServer.Proto Proto_SOCIALHALL_SELECT_PROFILE = 14;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_GAME_BAG_SHOW = 15;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_EMOTE = 16;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_HEAD_PIC = 17;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_BANNER = 18;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_SLOTS = 19;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_SHOW = 20;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_COLLECTION_ACTIONS = 21;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_PIN = 22;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_SUPER_EMOTE = 23;
	public const EGameServer.Proto Proto_SOCIALHALL_CLAIMED_DANCE_TITLE = 24;
	public const EGameServer.Proto Proto_SOCIALHALL_CHOOSE_TITLE = 25;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_ARENA_INFO = 26;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_DANCE_INFO = 27;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_COLLECTION_CUSTOM_LIST = 28;
	public const EGameServer.Proto Proto_SOCIALHALL_MODIFY_NICKNAME = 29;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_SHARED_SET = 30;
	public const EGameServer.Proto Proto_SOCIALHALL_PRIVILEGE_ITEM_UPDATE = 31;
	public const EGameServer.Proto Proto_SOCIALHALL_CLAIMED_ARENA_TITLE = 32;
	public const EGameServer.Proto Proto_SOCIALHALL_UPDATE_TITLE_INFO = 33;
	public const EGameServer.Proto Proto_NOTI_DESIGNATED_ROOM_SOFT_CLOSE = 34;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ServerStatus // TypeDefIndex: 6541
{

	// Fields
	public int value__; // 0x0
	public const EGameServer.ServerStatus ServerStatus_NONE = 0;
	public const EGameServer.ServerStatus ServerStatus_RUNNING = 1;
	public const EGameServer.ServerStatus ServerStatus_SOFTCLOSED = 2;
	public const EGameServer.ServerStatus ServerStatus_DOWN = 3;
	public const EGameServer.ServerStatus ServerStatus_OVERLOADED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ServerType // TypeDefIndex: 6542
{

	// Fields
	public int value__; // 0x0
	public const EGameServer.ServerType ServerType_NONE = 0;
	public const EGameServer.ServerType ServerType_NORMAL = 1;
	public const EGameServer.ServerType ServerType_UGC = 2;
	public const EGameServer.ServerType ServerType_UGC_DEBUG = 3;
	public const EGameServer.ServerType ServerType_FE_DEBUG = 4;
	public const EGameServer.ServerType ServerType_SOCIAL_HALL = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AIType // TypeDefIndex: 6543
{

	// Fields
	public int value__; // 0x0
	public const EGameServer.AIType AIType_NONE = 0;
	public const EGameServer.AIType AIType_CCS = 1;
	public const EGameServer.AIType AIType_NOVA = 101;
}
