// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EStats // TypeDefIndex: 2230
{

	// Methods

	// RVA: 0x220E488 Offset: 0x220E488 VA: 0x220E488
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2228
{

	// Fields
	public int value__; // 0x0
	public const EStats.Proto Proto_NONE = 0;
	public const EStats.Proto Proto_MATCHSTATS_NTF = 1;
	public const EStats.Proto Proto_UPDATEMMR_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2229
{

	// Fields
	public int value__; // 0x0
	public const EStats.ErrCode ErrCode_SUSS = 0;
}
