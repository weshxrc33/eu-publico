// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EGin // TypeDefIndex: 1762
{

	// Methods

	// RVA: 0x2202540 Offset: 0x2202540 VA: 0x2202540
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1760
{

	// Fields
	public int value__; // 0x0
	public const EGin.Proto Proto_NONE = 0;
	public const EGin.Proto Proto_GET_FEATURE_AND_FLAG_NTF = 1;
	public const EGin.Proto Proto_USER_LOGIN = 2;
	public const EGin.Proto Proto_USER_TICK = 3;
	public const EGin.Proto Proto_REPORT = 4;
	public const EGin.Proto Proto_CLIENT_DATA_FORWARD = 5;
	public const EGin.Proto Proto_CLIENT_DATA_FORWARD_NTF = 6;
	public const EGin.Proto Proto_GET_TOKEN = 7;
	public const EGin.Proto Proto_GET_TOKEN_NTF = 8;
	public const EGin.Proto Proto_CLIENT_VERIFY_APP_ATTEST = 9;
	public const EGin.Proto Proto_CLIENT_VERIFY_APP_ATTEST_NTF = 10;
	public const EGin.Proto Proto_DELIVERY_RUNE_SPLITS = 11;
	public const EGin.Proto Proto_DELIVERY_RUNE_SPLITS_NTF = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1761
{

	// Fields
	public int value__; // 0x0
	public const EGin.ErrCode ErrCode_SUSS = 0;
}
