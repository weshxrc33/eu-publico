// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EClan // TypeDefIndex: 1663
{

	// Methods

	// RVA: 0x220153C Offset: 0x220153C VA: 0x220153C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1661
{

	// Fields
	public int value__; // 0x0
	public const EClan.Proto Proto_NONE = 0;
	public const EClan.Proto Proto_REQUEST_JOIN_NTF = 1;
	public const EClan.Proto Proto_CONFIRM_ADD_NTF = 2;
	public const EClan.Proto Proto_REMOVE_MEMBER_NTF = 3;
	public const EClan.Proto Proto_INVITE_NTF = 4;
	public const EClan.Proto Proto_APPROVE_INVITATION_NTF = 5;
	public const EClan.Proto Proto_DISMISS_NTF = 6;
	public const EClan.Proto Proto_AUTO_JOIN_NTF = 7;
	public const EClan.Proto Proto_NEW_LUCKY_BAG_NTF = 8;
	public const EClan.Proto Proto_APPLY_FOR_DEPUTY_NTF = 9;
	public const EClan.Proto Proto_DEPUTY_CAPTAIN_NTF = 10;
	public const EClan.Proto Proto_CLAN_ADD_ACTIVENESS = 18;
	public const EClan.Proto Proto_CLAN_GUILD_WAR_TITILE_RECEIVE_NTF = 19;
	public const EClan.Proto Proto_CLAN_ADD_ACTIVENESS_NTF = 20;
	public const EClan.Proto Proto_CLAN_NEW_MSG_NTF = 21;
	public const EClan.Proto Proto_CLAN_REPLY_MSG_NTF = 22;
	public const EClan.Proto Proto_DECLINE_APPLICATION_NTF = 23;
	public const EClan.Proto Proto_PRIVILEGE_UPDATE = 24;
	public const EClan.Proto Proto_GUILD_WAR_HACKER_PUNISH = 25;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1662
{

	// Fields
	public int value__; // 0x0
	public const EClan.ErrCode ErrCode_SUSS = 0;
}
