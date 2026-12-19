// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EModeStats // TypeDefIndex: 2039
{

	// Methods

	// RVA: 0x220B8E0 Offset: 0x220B8E0 VA: 0x220B8E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2036
{

	// Fields
	public int value__; // 0x0
	public const EModeStats.Proto Proto_NONE = 0;
	public const EModeStats.Proto Proto_SCORE_UPDATE_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2037
{

	// Fields
	public int value__; // 0x0
	public const EModeStats.ErrCode ErrCode_SUSS = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ScoreKey // TypeDefIndex: 2038
{

	// Fields
	public int value__; // 0x0
	public const EModeStats.ScoreKey ScoreKey_NONE = 0;
	public const EModeStats.ScoreKey ScoreKey_KILLS = 1;
	public const EModeStats.ScoreKey ScoreKey_MATCHES = 2;
	public const EModeStats.ScoreKey ScoreKey_WINS = 3;
}
