// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EChannel // TypeDefIndex: 1628
{

	// Methods

	// RVA: 0x2200EAC Offset: 0x2200EAC VA: 0x2200EAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1623
{

	// Fields
	public int value__; // 0x0
	public const EChannel.Proto Proto_NONE = 0;
	public const EChannel.Proto Proto_TEXT_MSG = 1;
	public const EChannel.Proto Proto_TEXT_MSG_NTF = 2;
	public const EChannel.Proto Proto_JOIN_CHANNEL = 3;
	public const EChannel.Proto Proto_LEAVE_CHANNEL = 4;
	public const EChannel.Proto Proto_JOIN_WORLD_CHAN_NTF = 5;
	public const EChannel.Proto Proto_LEAVE_CHANNEL_NTF = 7;
	public const EChannel.Proto Proto_JOIN_FRESH_CHAN_NTF = 8;
	public const EChannel.Proto Proto_TOP_NEWBIE_RANKING_POINTS_DELTA = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1624
{

	// Fields
	public int value__; // 0x0
	public const EChannel.ErrCode ErrCode_SUSS = 0;
	public const EChannel.ErrCode ErrCode_INVALIDCHANNELTYPE = 1;
	public const EChannel.ErrCode ErrCode_ALREADYINCHANNEL = 2;
	public const EChannel.ErrCode ErrCode_CREATEPLAYERFAIL = 3;
	public const EChannel.ErrCode ErrCode_CREATECHANNELFAIL = 4;
	public const EChannel.ErrCode ErrCode_MAXMEMBERLIMIT = 5;
	public const EChannel.ErrCode ErrCode_NOCHANNEL = 6;
	public const EChannel.ErrCode ErrCode_NOTINCHANNEL = 7;
	public const EChannel.ErrCode ErrCode_REACHMSGLIMIT = 8;
	public const EChannel.ErrCode ErrCode_WORLDCHANNELDISABLED = 9;
	public const EChannel.ErrCode ErrCode_CUSTOMMSGDISABLED = 10;
	public const EChannel.ErrCode ErrCode_RESERVATIONREACHLIMIT = 11;
	public const EChannel.ErrCode ErrCode_INVALIDCHANNELSECRET = 12;
	public const EChannel.ErrCode ErrCode_ALLOCATEWORLDCHANNELFAIL = 13;
	public const EChannel.ErrCode ErrCode_ALLOCATEFRESHCHANNELFAIL = 15;
	public const EChannel.ErrCode ErrCode_FRESHCHANNELDISABLED = 16;
	public const EChannel.ErrCode ErrCode_NOTFRESHER = 17;
	public const EChannel.ErrCode ErrCode_FRESHREACHMSGLIMIT = 18;
	public const EChannel.ErrCode ErrCode_FRESHCUSTOMMSGDISABLED = 19;
	public const EChannel.ErrCode ErrCode_CROSS_REGION_FRIEND_WHISPER_DISABLED = 20;
	public const EChannel.ErrCode ErrCode_WHISPER_BLOCKED_BY_STREAMER_MODE = 21;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChannelType // TypeDefIndex: 1625
{

	// Fields
	public int value__; // 0x0
	public const EChannel.ChannelType ChannelType_GROUP = 0;
	public const EChannel.ChannelType ChannelType_CLAN = 1;
	public const EChannel.ChannelType ChannelType_WHISPER = 2;
	public const EChannel.ChannelType ChannelType_ROOM = 3;
	public const EChannel.ChannelType ChannelType_CHAMPIONSHIPTEAM = 4;
	public const EChannel.ChannelType ChannelType_WORLD = 5;
	public const EChannel.ChannelType ChannelType_GROUP_FAST = 6;
	public const EChannel.ChannelType ChannelType_CUP = 7;
	public const EChannel.ChannelType ChannelType_SERIES_TEAM = 8;
	public const EChannel.ChannelType ChannelType_SOCIAL_AREA = 10;
	public const EChannel.ChannelType ChannelType_FRESH = 11;
	public const EChannel.ChannelType ChannelType_MAX = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MsgType // TypeDefIndex: 1626
{

	// Fields
	public int value__; // 0x0
	public const EChannel.MsgType MsgType_DEFAULT = 0;
	public const EChannel.MsgType MsgType_FAST = 1;
	public const EChannel.MsgType MsgType_STICKY_SPEAKER = 2;
	public const EChannel.MsgType MsgType_RESERVATION = 3;
	public const EChannel.MsgType MsgType_INTERACTION = 4;
	public const EChannel.MsgType MsgType_FRIEND_CALLBACK = 5;
	public const EChannel.MsgType MsgType_USER_INPUT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MsgLimitType // TypeDefIndex: 1627
{

	// Fields
	public int value__; // 0x0
	public const EChannel.MsgLimitType MsgLimitType_DEFAULT = 0;
	public const EChannel.MsgLimitType MsgLimitType_FAST = 1;
}
