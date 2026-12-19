// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ETopUpTeam // TypeDefIndex: 2447
{

	// Methods

	// RVA: 0x231750C Offset: 0x231750C VA: 0x231750C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2445
{

	// Fields
	public int value__; // 0x0
	public const ETopUpTeam.Proto Proto_NONE = 0;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_INVITE_NTF = 1;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_PROGRESS_NTF = 2;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_JOIN_NTF = 3;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_LEAVE_NTF = 4;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_ACCOUNT_TOP_UP_NTF = 5;
	public const ETopUpTeam.Proto Proto_TOP_UP_TEAM_UPDATE_TEAM_NTF = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2446
{

	// Fields
	public int value__; // 0x0
	public const ETopUpTeam.ErrCode ErrCode_SUSS = 0;
}
