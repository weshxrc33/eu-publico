// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EFriend // TypeDefIndex: 1742
{

	// Methods

	// RVA: 0x22022C0 Offset: 0x22022C0 VA: 0x22022C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1740
{

	// Fields
	public int value__; // 0x0
	public const EFriend.Proto Proto_NONE = 0;
	public const EFriend.Proto Proto_REQUEST_NTF = 1;
	public const EFriend.Proto Proto_CONFIRM_NTF = 2;
	public const EFriend.Proto Proto_REMOVE_NTF = 3;
	public const EFriend.Proto Proto_RELATED_FRIEND_ONLINE = 4;
	public const EFriend.Proto Proto_RELATED_FRIEND_REQUEST_NTF = 5;
	public const EFriend.Proto Proto_RELATED_FRIEND_CONFIRM_NTF = 6;
	public const EFriend.Proto Proto_RELATED_FRIEND_DECLINE_NTF = 7;
	public const EFriend.Proto Proto_RELATED_FRIEND_REQUEST_EXPIRE_NTF = 8;
	public const EFriend.Proto Proto_INTIMACY_CHANGE_NTF = 9;
	public const EFriend.Proto Proto_VETERAN_FRIEND_ONLINE_NTF = 10;
	public const EFriend.Proto Proto_INTIMACY_VALUE_UPDATE_NTF = 11;
	public const EFriend.Proto Proto_CALLBACK_TASK_UPDATE_NTF = 12;
	public const EFriend.Proto Proto_RETURNER_CALLBACK_UPDATE_NTF = 13;
	public const EFriend.Proto Proto_FRIEND_ONLINE_NTF = 14;
	public const EFriend.Proto Proto_CALLBACK_INVITE_NTF = 15;
	public const EFriend.Proto Proto_CALLBACK_POINT_UPDATE_NTF = 16;
	public const EFriend.Proto Proto_CALLBACK_ACCEPT_INVITE_NTF = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1741
{

	// Fields
	public int value__; // 0x0
	public const EFriend.ErrCode ErrCode_SUSS = 0;
}
