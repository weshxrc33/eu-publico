// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EPrime // TypeDefIndex: 2062
{

	// Methods

	// RVA: 0x220BDA4 Offset: 0x220BDA4 VA: 0x220BDA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2060
{

	// Fields
	public int value__; // 0x0
	public const EPrime.Proto Proto_NONE = 0;
	public const EPrime.Proto Proto_PRIME_POINTS_CHANGE_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2061
{

	// Fields
	public int value__; // 0x0
	public const EPrime.ErrCode ErrCode_SUSS = 0;
}
