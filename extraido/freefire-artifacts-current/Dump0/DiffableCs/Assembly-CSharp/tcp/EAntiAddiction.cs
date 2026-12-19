// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EAntiAddiction // TypeDefIndex: 1597
{

	// Methods

	// RVA: 0x2200B18 Offset: 0x2200B18 VA: 0x2200B18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1592
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.Proto Proto_NONE = 0;
	public const EAntiAddiction.Proto Proto_HINT_NTF = 1;
	public const EAntiAddiction.Proto Proto_ANTI_ADDICTION_INIT = 2;
	public const EAntiAddiction.Proto Proto_ANTI_CHILD_UNBIND = 3;
	public const EAntiAddiction.Proto Proto_ANTI_GUARDIAN_UNBIND = 4;
	public const EAntiAddiction.Proto Proto_ANTI_GUARDIAN_ACCEPT_APPLY = 5;
	public const EAntiAddiction.Proto Proto_ANTI_GUARDIAN_REFUSE_APPLY = 6;
	public const EAntiAddiction.Proto Proto_ANTI_ADDICTION_PARENTAL_CONTROL = 7;
	public const EAntiAddiction.Proto Proto_ANTI_CHILD_APPLY_BIND = 8;
	public const EAntiAddiction.Proto Proto_ANTI_CHILD_CANCEL_APPLY_BIND = 9;
	public const EAntiAddiction.Proto Proto_ANTI_ADDICTION_UPDATE_PLAYTIME = 10;
	public const EAntiAddiction.Proto Proto_ANTI_ADDICTION_UPDATE_PARENTAL_CONTROL = 11;
	public const EAntiAddiction.Proto Proto_ANTI_ADDICTION_UNBIND_RESET_NTF = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1593
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.ErrCode ErrCode_SUSS = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TotalTimeBanMode // TypeDefIndex: 1594
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.TotalTimeBanMode TotalTimeBanMode_NONE = 0;
	public const EAntiAddiction.TotalTimeBanMode TotalTimeBanMode_RANKING = 1;
	public const EAntiAddiction.TotalTimeBanMode TotalTimeBanMode_ALL = 2;
	public const EAntiAddiction.TotalTimeBanMode TotalTimeBanMode_WARN = 3;
	public const EAntiAddiction.TotalTimeBanMode TotalTimeBanMode_KICK = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeState // TypeDefIndex: 1595
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeState AgeState_NONE = 0;
	public const EAntiAddiction.AgeState AgeState_UNDER_AGE = 1;
	public const EAntiAddiction.AgeState AgeState_ADULT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayTimeResetType // TypeDefIndex: 1596
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.PlayTimeResetType PTRT_DAILY = 0;
	public const EAntiAddiction.PlayTimeResetType PTRT_WEEKLY = 1;
	public const EAntiAddiction.PlayTimeResetType PTRT_MONTHLY = 2;
}
