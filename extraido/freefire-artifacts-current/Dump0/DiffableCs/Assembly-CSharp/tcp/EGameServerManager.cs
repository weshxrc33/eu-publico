// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EGameServerManager // TypeDefIndex: 1898
{

	// Methods

	// RVA: 0x2209A0C Offset: 0x2209A0C VA: 0x2209A0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1896
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.Proto Proto_NONE = 0;
	public const EGameServerManager.Proto Proto_UGC_DEBUG_START = 1;
	public const EGameServerManager.Proto Proto_UGC_DEBUG_SUSS_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1897
{

	// Fields
	public int value__; // 0x0
	public const EGameServerManager.ErrCode ErrCode_SUSS = 0;
	public const EGameServerManager.ErrCode ErrCode_GAMESERVER_DEBUG_ROOMS_LIMIT = 1;
}
