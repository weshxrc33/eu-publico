// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EESports // TypeDefIndex: 7402
{

	// Methods

	// RVA: 0x3A92130 Offset: 0x3A92130 VA: 0x3A92130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TeamJoinType // TypeDefIndex: 7398
{

	// Fields
	public int value__; // 0x0
	public const EESports.TeamJoinType TeamJoinType_Free = 0;
	public const EESports.TeamJoinType TeamJoinType_Review = 1;
	public const EESports.TeamJoinType TeamJoinType_Manager = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum JoinTeamReqReplyType // TypeDefIndex: 7399
{

	// Fields
	public int value__; // 0x0
	public const EESports.JoinTeamReqReplyType JoinTeamReqReplyType_Decline = 0;
	public const EESports.JoinTeamReqReplyType JoinTeamReqReplyType_Approve = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum JoinRequestSource // TypeDefIndex: 7400
{

	// Fields
	public int value__; // 0x0
	public const EESports.JoinRequestSource JoinRequestSource_None = 0;
	public const EESports.JoinRequestSource JoinRequestSource_QRCode = 1;
	public const EESports.JoinRequestSource JoinRequestSource_Invite = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RequestRateLimit // TypeDefIndex: 7401
{

	// Fields
	public int value__; // 0x0
	public const EESports.RequestRateLimit RequestRateLimit_None = 0;
	public const EESports.RequestRateLimit RequestRateLimit_CreateEsportsTeam = 1;
	public const EESports.RequestRateLimit RequestRateLimit_GetEsportsTeamList = 2;
	public const EESports.RequestRateLimit RequestRateLimit_ModifyEsportsTeam = 3;
	public const EESports.RequestRateLimit RequestRateLimit_RequestJoinEsportsTeam = 4;
	public const EESports.RequestRateLimit RequestRateLimit_CancelEsports = 5;
	public const EESports.RequestRateLimit RequestRateLimit_MgrWeb = 6;
}
