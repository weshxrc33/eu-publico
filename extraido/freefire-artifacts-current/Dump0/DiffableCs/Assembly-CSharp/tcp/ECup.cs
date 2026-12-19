// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ECup // TypeDefIndex: 1701
{

	// Methods

	// RVA: 0x2201CDC Offset: 0x2201CDC VA: 0x2201CDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1699
{

	// Fields
	public int value__; // 0x0
	public const ECup.Proto Proto_NONE = 0;
	public const ECup.Proto Proto_REQUEST_JOIN_NTF = 1;
	public const ECup.Proto Proto_CONFIRM_ADD_NTF = 2;
	public const ECup.Proto Proto_REMOVE_MEMBER_NTF = 3;
	public const ECup.Proto Proto_INVITE_NTF = 4;
	public const ECup.Proto Proto_APPROVE_INVITATION_NTF = 5;
	public const ECup.Proto Proto_DISMISS_NTF = 6;
	public const ECup.Proto Proto_TEAM_MATCH_END_NTF = 7;
	public const ECup.Proto Proto_LOCK_TEAM = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1700
{

	// Fields
	public int value__; // 0x0
	public const ECup.ErrCode ErrCode_SUSS = 0;
}
