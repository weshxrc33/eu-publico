// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EFresh // TypeDefIndex: 1736
{

	// Methods

	// RVA: 0x2202174 Offset: 0x2202174 VA: 0x2202174
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1734
{

	// Fields
	public int value__; // 0x0
	public const EFresh.Proto Proto_NONE = 0;
	public const EFresh.Proto Proto_UPDATE_NTF = 1;
	public const EFresh.Proto Proto_EXPRORE_UPDATE_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1735
{

	// Fields
	public int value__; // 0x0
	public const EFresh.ErrCode ErrCode_SUSS = 0;
}
