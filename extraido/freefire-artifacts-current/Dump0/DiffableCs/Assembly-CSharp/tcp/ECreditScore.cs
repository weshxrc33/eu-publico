// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ECreditScore // TypeDefIndex: 1689
{

	// Methods

	// RVA: 0x2201B88 Offset: 0x2201B88 VA: 0x2201B88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1687
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.Proto Proto_NONE = 0;
	public const ECreditScore.Proto Proto_CREDIT_SCORE_CHANGE_NTF = 1;
	public const ECreditScore.Proto Proto_TEAMMATE_MUTED_NTF = 2;
	public const ECreditScore.Proto Proto_REPORT_FEEDBACK_NTF = 3;
	public const ECreditScore.Proto Proto_ROOM_PUNISH_NTF = 4;
	public const ECreditScore.Proto Proto_PUNISH_OTHERS_NTF = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1688
{

	// Fields
	public int value__; // 0x0
	public const ECreditScore.ErrCode ErrCode_SUSS = 0;
}
