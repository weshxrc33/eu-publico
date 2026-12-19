// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EChummy // TypeDefIndex: 1655
{

	// Methods

	// RVA: 0x220150C Offset: 0x220150C VA: 0x220150C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1653
{

	// Fields
	public int value__; // 0x0
	public const EChummy.Proto Proto_NONE = 0;
	public const EChummy.Proto Proto_REQUEST_NTF = 1;
	public const EChummy.Proto Proto_CONFIRM_ADDING_CHUMMY_NTF = 2;
	public const EChummy.Proto Proto_CHUMMY_STATE_CHANGE = 3;
	public const EChummy.Proto Proto_CHUMMY_DISMISSED = 4;
	public const EChummy.Proto Proto_INTIMACY_CHANGE_NTF = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1654
{

	// Fields
	public int value__; // 0x0
	public const EChummy.ErrCode ErrCode_SUSS = 0;
}
