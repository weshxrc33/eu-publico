// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ECustomEvent // TypeDefIndex: 1713
{

	// Methods

	// RVA: 0x2201EAC Offset: 0x2201EAC VA: 0x2201EAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1711
{

	// Fields
	public int value__; // 0x0
	public const ECustomEvent.Proto Proto_NONE = 0;
	public const ECustomEvent.Proto Proto_EVENT_ASSIST_INFO_NTF = 1;
	public const ECustomEvent.Proto Proto_CARD_RED_POINT_NTF = 2;
	public const ECustomEvent.Proto Proto_CARD_RECEIVE_NTF = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1712
{

	// Fields
	public int value__; // 0x0
	public const ECustomEvent.ErrCode ErrCode_SUSS = 0;
}
