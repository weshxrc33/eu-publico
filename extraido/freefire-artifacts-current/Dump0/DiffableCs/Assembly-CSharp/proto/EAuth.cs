// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAuth // TypeDefIndex: 6915
{

	// Methods

	// RVA: 0x3A8973C Offset: 0x3A8973C VA: 0x3A8973C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClientUsingVersion // TypeDefIndex: 6912
{

	// Fields
	public int value__; // 0x0
	public const EAuth.ClientUsingVersion ClientUsingVersion_NONE = 0;
	public const EAuth.ClientUsingVersion ClientUsingVersion_NORMAL = 1;
	public const EAuth.ClientUsingVersion ClientUsingVersion_MAX = 2;
	public const EAuth.ClientUsingVersion ClientUsingVersion_FFI = 3;
	public const EAuth.ClientUsingVersion ClientUsingVersion_MAX_HPE = 4;
	public const EAuth.ClientUsingVersion ClientUsingVersion_FFVN = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TokenLoginType // TypeDefIndex: 6913
{

	// Fields
	public int value__; // 0x0
	public const EAuth.TokenLoginType TokenLoginType_NONE = 0;
	public const EAuth.TokenLoginType TokenLoginType_WEB = 1;
	public const EAuth.TokenLoginType TokenLoginType_MOBILE = 2;
	public const EAuth.TokenLoginType TokenLoginType_PC = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TokenAuthSource // TypeDefIndex: 6914
{

	// Fields
	public int value__; // 0x0
	public const EAuth.TokenAuthSource TokenAuthSource_NONE = 0;
	public const EAuth.TokenAuthSource TokenAuthSource_LOGIN = 1;
	public const EAuth.TokenAuthSource TokenAuthSource_SWAPBINDING = 2;
	public const EAuth.TokenAuthSource TokenAuthSource_REGISTER = 3;
	public const EAuth.TokenAuthSource TokenAuthSource_GUESTBIND = 4;
	public const EAuth.TokenAuthSource TokenAuthSource_SECONDARYACCOUNTBIND = 5;
	public const EAuth.TokenAuthSource TokenAuthSource_BINDDELETE = 6;
}
