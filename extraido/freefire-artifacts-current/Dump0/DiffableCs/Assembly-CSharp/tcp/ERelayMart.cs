// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ERelayMart // TypeDefIndex: 2077
{

	// Methods

	// RVA: 0x220BE78 Offset: 0x220BE78 VA: 0x220BE78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2075
{

	// Fields
	public int value__; // 0x0
	public const ERelayMart.Proto Proto_NONE = 0;
	public const ERelayMart.Proto Proto_DISCOUNT_CODE_USED_NTF = 1;
	public const ERelayMart.Proto Proto_FRIEND_DISCOUNT_CODE_SHARE_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2076
{

	// Fields
	public int value__; // 0x0
	public const ERelayMart.ErrCode ErrCode_SUSS = 0;
}
