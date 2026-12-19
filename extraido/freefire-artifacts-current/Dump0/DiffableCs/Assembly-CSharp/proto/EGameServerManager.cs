// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EGameServerManager // TypeDefIndex: 6550
{

	// Methods

	// RVA: 0x3985ABC Offset: 0x3985ABC VA: 0x3985ABC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 6545
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.Proto Proto_NONE = 0;
	public const EGameServerManager.Proto Proto_REPORT = 1;
	public const EGameServerManager.Proto Proto_PLAYERLOGIN = 2;
	public const EGameServerManager.Proto Proto_PLAYERLOGOUT = 3;
	public const EGameServerManager.Proto Proto_ENDMATCH = 4;
	public const EGameServerManager.Proto Proto_CUSTOMROOM_MATCHSTATS = 5;
	public const EGameServerManager.Proto Proto_UPDATE_INGAMEITEMS = 6;
	public const EGameServerManager.Proto Proto_GS_READY = 7;
	public const EGameServerManager.Proto Proto_UGC_DEBUG_GS_READY = 8;
	public const EGameServerManager.Proto Proto_GS_START_GAME_READY = 9;
	public const EGameServerManager.Proto Proto_GS_JOIN_READY = 10;
	public const EGameServerManager.Proto Proto_GS_CLOSE_GAME = 15;
	public const EGameServerManager.Proto Proto_ROOM_MATCHSTATS = 16;
	public const EGameServerManager.Proto Proto_START_CROSS_MAP_MATCHMAKING = 17;
	public const EGameServerManager.Proto Proto_CANCEL_CROSS_MAP_MATCHMAKING = 18;
	public const EGameServerManager.Proto Proto_CROSS_MAP_SETTLEMENT_COMPLETE = 19;
	public const EGameServerManager.Proto Proto_SET_REMATCH_TEAM = 20;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 6546
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.ErrCode ErrCode_SUSS = 0;
	public const EGameServerManager.ErrCode ErrCode_ROOMFULL = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HandleGSLoad // TypeDefIndex: 6547
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.HandleGSLoad HandleGSLoad_NONE = 0;
	public const EGameServerManager.HandleGSLoad HandleGSLoad_UPDATE = 1;
	public const EGameServerManager.HandleGSLoad HandleGSLoad_DELETE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NotifyGameServerType // TypeDefIndex: 6548
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.NotifyGameServerType NotifyGameServerType_NONE = 0;
	public const EGameServerManager.NotifyGameServerType NotifyGameServerType_DROP_MATCH = 1;
	public const EGameServerManager.NotifyGameServerType NotifyGameServerType_PUNISH_PLAYER = 2;
	public const EGameServerManager.NotifyGameServerType NotifyGameServerType_HIPPOABANDONMATCH = 3;
	public const EGameServerManager.NotifyGameServerType NotifyGameServerType_SOCIALHALL_UPDATE_PROFILE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LoadBalanceStrategy // TypeDefIndex: 6549
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.LoadBalanceStrategy LoadBalanceStrategy_ROOM = 0;
	public const EGameServerManager.LoadBalanceStrategy LoadBalanceStrategy_PLAYERS = 1;
}
