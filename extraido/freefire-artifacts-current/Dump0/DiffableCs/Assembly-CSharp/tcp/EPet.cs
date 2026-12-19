// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EPet // TypeDefIndex: 2048
{

	// Methods

	// RVA: 0x220BA3C Offset: 0x220BA3C VA: 0x220BA3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2046
{

	// Fields
	public int value__; // 0x0
	public const EPet.Proto Proto_NONE = 0;
	public const EPet.Proto Proto_LEVEL_UP_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2047
{

	// Fields
	public int value__; // 0x0
	public const EPet.ErrCode ErrCode_SUSS = 0;
}
