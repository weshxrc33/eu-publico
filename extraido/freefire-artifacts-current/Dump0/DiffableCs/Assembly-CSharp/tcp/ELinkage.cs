// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ELinkage // TypeDefIndex: 1955
{

	// Methods

	// RVA: 0x220A4EC Offset: 0x220A4EC VA: 0x220A4EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1953
{

	// Fields
	public int value__; // 0x0
	public const ELinkage.Proto Proto_NONE = 0;
	public const ELinkage.Proto Proto_UPDATE_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1954
{

	// Fields
	public int value__; // 0x0
	public const ELinkage.ErrCode ErrCode_SUSS = 0;
}
