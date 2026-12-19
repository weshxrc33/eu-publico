// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ECup // TypeDefIndex: 6854
{

	// Methods

	// RVA: 0x3A88208 Offset: 0x3A88208 VA: 0x3A88208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MemberType // TypeDefIndex: 6852
{

	// Fields
	public int value__; // 0x0
	public const ECup.MemberType MemberType_NONE = 0;
	public const ECup.MemberType MemberType_NORMAL_MEMBER = 1;
	public const ECup.MemberType MemberType_CAPTAIN = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TeamUserChangeType // TypeDefIndex: 6853
{

	// Fields
	public int value__; // 0x0
	public const ECup.TeamUserChangeType TeamUserChangeType_NONE = 0;
	public const ECup.TeamUserChangeType TeamUserChangeType_REQUEST = 1;
	public const ECup.TeamUserChangeType TeamUserChangeType_APPROVE_APPLICATION = 2;
	public const ECup.TeamUserChangeType TeamUserChangeType_INVITE = 3;
	public const ECup.TeamUserChangeType TeamUserChangeType_APPROVE_INVITATION = 4;
	public const ECup.TeamUserChangeType TeamUserChangeType_REMOVE = 5;
	public const ECup.TeamUserChangeType TeamUserChangeType_QUIT = 6;
	public const ECup.TeamUserChangeType TeamUserChangeType_WORLD_INVITATION = 7;
}
