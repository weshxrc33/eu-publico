// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EMail // TypeDefIndex: 1960
{

	// Methods

	// RVA: 0x220A504 Offset: 0x220A504 VA: 0x220A504
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1958
{

	// Fields
	public int value__; // 0x0
	public const EMail.Proto Proto_NONE = 0;
	public const EMail.Proto Proto_PUSH_NTF = 1;
	public const EMail.Proto Proto_PUSH_REPORT_NTF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1959
{

	// Fields
	public int value__; // 0x0
	public const EMail.ErrCode ErrCode_SUSS = 0;
}
