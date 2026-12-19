// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ERematch // TypeDefIndex: 2084
{

	// Methods

	// RVA: 0x220BF48 Offset: 0x220BF48 VA: 0x220BF48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2080
{

	// Fields
	public int value__; // 0x0
	public const ERematch.Proto Proto_NONE = 0;
	public const ERematch.Proto Proto_ACCEPT = 1;
	public const ERematch.Proto Proto_QUIT = 2;
	public const ERematch.Proto Proto_SET_TEAM_NTF = 3;
	public const ERematch.Proto Proto_ACCEPT_NTF = 4;
	public const ERematch.Proto Proto_QUIT_NTF = 5;
	public const ERematch.Proto Proto_QUIT_BY_SYSTEM = 6;
	public const ERematch.Proto Proto_REMATCH_FAIL_NTF = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2081
{

	// Fields
	public int value__; // 0x0
	public const ERematch.ErrCode ErrCode_SUSS = 0;
	public const ERematch.ErrCode ErrCode_SETTEAMFAILED = 1;
	public const ERematch.ErrCode ErrCode_NOTEAM = 2;
	public const ERematch.ErrCode ErrCode_NOTINTEAM = 3;
	public const ERematch.ErrCode ErrCode_TEAMEXPIRED = 4;
	public const ERematch.ErrCode ErrCode_PLAYERINVALIDSTATUS = 5;
	public const ERematch.ErrCode ErrCode_MERGEFAILED = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 2082
{

	// Fields
	public int value__; // 0x0
	public const ERematch.Status Status_NONE = 0;
	public const ERematch.Status Status_PENDING = 1;
	public const ERematch.Status Status_ACCEPTED = 2;
	public const ERematch.Status Status_QUIT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum QuitReason // TypeDefIndex: 2083
{

	// Fields
	public int value__; // 0x0
	public const ERematch.QuitReason QuitReason_NONE = 0;
	public const ERematch.QuitReason QuitReason_QUICKSTART = 1;
	public const ERematch.QuitReason QuitReason_VOLUNTARY = 2;
	public const ERematch.QuitReason QuitReason_KICKOUT = 3;
	public const ERematch.QuitReason QuitReason_JOIN = 4;
	public const ERematch.QuitReason QuitReason_LEAVE = 5;
	public const ERematch.QuitReason QuitReason_START = 6;
	public const ERematch.QuitReason QuitReason_CANCELREADY = 7;
	public const ERematch.QuitReason QuitReason_CHANGE = 8;
	public const ERematch.QuitReason QuitReason_CREATEROOM = 9;
	public const ERematch.QuitReason QuitReason_JOINROOM = 10;
	public const ERematch.QuitReason QuitReason_SPECTATEROOM = 11;
	public const ERematch.QuitReason QuitReason_TRANSFERLEADER = 12;
	public const ERematch.QuitReason QuitReason_RECRUIT = 13;
	public const ERematch.QuitReason QuitReason_RESERVATION = 14;
	public const ERematch.QuitReason QuitReason_OFFLINE = 15;
	public const ERematch.QuitReason QuitReason_MINORPROTECTION = 16;
	public const ERematch.QuitReason QuitReason_ACCOUNTBAN = 17;
	public const ERematch.QuitReason QuitReason_LOWCREDITSCORE = 18;
	public const ERematch.QuitReason QuitReason_RANKNOTMATCH = 19;
	public const ERematch.QuitReason QuitReason_REACHHEROICORMASTER = 20;
	public const ERematch.QuitReason QuitReason_NEGATIVEGAME = 21;
}
