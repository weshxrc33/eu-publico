// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EAccount // TypeDefIndex: 1559
{

	// Methods

	// RVA: 0x21FF9FC Offset: 0x21FF9FC VA: 0x21FF9FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1557
{

	// Fields
	public int value__; // 0x0
	public const EAccount.Proto Proto_NONE = 0;
	public const EAccount.Proto Proto_MULTILOGIN_NTF = 1;
	public const EAccount.Proto Proto_INVALID_CLIENT_VERSION_NTF = 2;
	public const EAccount.Proto Proto_ACCOUNT_IN_BLACKLIST_NTF = 3;
	public const EAccount.Proto Proto_ACCOUNT_LEVEL_UP_NTF = 4;
	public const EAccount.Proto Proto_ACCOUNT_ROLE_CHANGED_NTF = 5;
	public const EAccount.Proto Proto_ACCOUNT_DELETED_NTF = 6;
	public const EAccount.Proto Proto_ACCOUNT_BAN_BY_NEW_VERSION_NTF = 7;
	public const EAccount.Proto Proto_ACCOUNT_DISABLE_OTHER_REGION = 8;
	public const EAccount.Proto Proto_ACCOUNT_LIKED = 9;
	public const EAccount.Proto Proto_ACCOUNT_MIC_MUTE = 10;
	public const EAccount.Proto Proto_INITFAIL_NTF = 11;
	public const EAccount.Proto Proto_ACCOUNT_NEW_BADGE = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1558
{

	// Fields
	public int value__; // 0x0
	public const EAccount.ErrCode ErrCode_SUSS = 0;
}
