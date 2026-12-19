// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EReconnection // TypeDefIndex: 2258
{

	// Methods

	// RVA: 0x220E61C Offset: 0x220E61C VA: 0x220E61C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2257
{

	// Fields
	public int value__; // 0x0
	public const EReconnection.Proto Proto_NONE = 0;
	public const EReconnection.Proto Proto_CHECK = 1;
	public const EReconnection.Proto Proto_CLEAR = 2;
	public const EReconnection.Proto Proto_GAMEINFO = 3;
	public const EReconnection.Proto Proto_ROOMINFO = 4;
	public const EReconnection.Proto Proto_GROUPINFO = 5;
	public const EReconnection.Proto Proto_GAMEMASTERINFO = 6;
}
