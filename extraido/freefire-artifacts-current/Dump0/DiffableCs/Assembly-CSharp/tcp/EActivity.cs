// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EActivity // TypeDefIndex: 1578
{

	// Methods

	// RVA: 0x2200810 Offset: 0x2200810 VA: 0x2200810
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1576
{

	// Fields
	public int value__; // 0x0
	public const EActivity.Proto Proto_NONE = 0;
	public const EActivity.Proto Proto_UPDATE_NTF = 1;
	public const EActivity.Proto Proto_TIPS_NTF = 2;
	public const EActivity.Proto Proto_REWARD_LIMIT_NTF = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1577
{

	// Fields
	public int value__; // 0x0
	public const EActivity.ErrCode ErrCode_SUSS = 0;
}
