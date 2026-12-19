// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ESharedGacha // TypeDefIndex: 2218
{

	// Methods

	// RVA: 0x220E2EC Offset: 0x220E2EC VA: 0x220E2EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2216
{

	// Fields
	public int value__; // 0x0
	public const ESharedGacha.Proto Proto_NONE = 0;
	public const ESharedGacha.Proto Proto_ACCOUNT_JOIN_NTF = 1;
	public const ESharedGacha.Proto Proto_ACCOUNT_LEAVE_NTF = 2;
	public const ESharedGacha.Proto Proto_DRAWN_ITEM_NTF = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2217
{

	// Fields
	public int value__; // 0x0
	public const ESharedGacha.ErrCode ErrCode_SUSS = 0;
}
