// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EAno // TypeDefIndex: 1586
{

	// Methods

	// RVA: 0x22009A4 Offset: 0x22009A4 VA: 0x22009A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1584
{

	// Fields
	public int value__; // 0x0
	public const EAno.Proto Proto_NONE = 0;
	public const EAno.Proto Proto_RECV_ANTI_DATA = 1;
	public const EAno.Proto Proto_SEND_DATA_TO_CLIENT_NTF = 2;
	public const EAno.Proto Proto_LIGHT_FEATURE_NTF = 3;
	public const EAno.Proto Proto_TICK_USER = 4;
	public const EAno.Proto Proto_SEC_REPORT_FLOW = 5;
	public const EAno.Proto Proto_SEC_PLAYER_LOGIN = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1585
{

	// Fields
	public int value__; // 0x0
	public const EAno.ErrCode ErrCode_SUSS = 0;
}
