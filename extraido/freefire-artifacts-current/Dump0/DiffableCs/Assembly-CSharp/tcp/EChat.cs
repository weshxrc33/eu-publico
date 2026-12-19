// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EChat // TypeDefIndex: 1644
{

	// Methods

	// RVA: 0x22011E4 Offset: 0x22011E4 VA: 0x22011E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1642
{

	// Fields
	public int value__; // 0x0
	public const EChat.Proto Proto_NONE = 0;
	public const EChat.Proto Proto_REPORT_CHAT = 1;
	public const EChat.Proto Proto_LIKE_MSG = 2;
	public const EChat.Proto Proto_OFFLINE_MESSAGE = 3;
	public const EChat.Proto Proto_OFFLINE_MESSAGE_NTF = 4;
	public const EChat.Proto Proto_HISTORY_MESSAGE = 5;
	public const EChat.Proto Proto_HISTORY_MESSAGE_NTF = 6;
	public const EChat.Proto Proto_INITFAIL_NTF = 7;
	public const EChat.Proto Proto_GIN_CHECKED_NTF = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1643
{

	// Fields
	public int value__; // 0x0
	public const EChat.ErrCode ErrCode_NONE = 0;
	public const EChat.ErrCode ErrCode_ALREADY_MUTED = 1;
	public const EChat.ErrCode ErrCode_LIKEMSGLIMIT = 2;
	public const EChat.ErrCode ErrCode_ALREADY_MUTED_CREDIT_PUNISH_OTHER = 3;
}
