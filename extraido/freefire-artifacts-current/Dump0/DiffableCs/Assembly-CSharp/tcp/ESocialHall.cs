// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ESocialHall // TypeDefIndex: 2225
{

	// Methods

	// RVA: 0x220E3EC Offset: 0x220E3EC VA: 0x220E3EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2223
{

	// Fields
	public int value__; // 0x0
	public const ESocialHall.Proto Proto_NONE = 0;
	public const ESocialHall.Proto Proto_ARENA_WIN_NTF = 1;
	public const ESocialHall.Proto Proto_PRIVILEGE_ITEM_EXCHANGE_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2224
{

	// Fields
	public int value__; // 0x0
	public const ESocialHall.ErrCode ErrCode_SUSS = 0;
}
