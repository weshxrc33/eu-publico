// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAntiAddiction // TypeDefIndex: 6888
{

	// Methods

	// RVA: 0x3A88418 Offset: 0x3A88418 VA: 0x3A88418
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TotalTimeBanMode // TypeDefIndex: 6877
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
public enum HintType // TypeDefIndex: 6878
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.HintType HintType_NONE = 0;
	public const EAntiAddiction.HintType HintType_CONTINUOUS_TIME = 1;
	public const EAntiAddiction.HintType HintType_TOTAL_TIME = 2;
	public const EAntiAddiction.HintType HintType_ALL = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeState // TypeDefIndex: 6879
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeState AgeState_NONE = 0;
	public const EAntiAddiction.AgeState AgeState_CHILD = 1;
	public const EAntiAddiction.AgeState AgeState_TEENAGER = 2;
	public const EAntiAddiction.AgeState AgeState_ADULT = 3;
	public const EAntiAddiction.AgeState AgeState_ALL_PLAYERS = 4;
	public const EAntiAddiction.AgeState AgeState_BR_INDEX_5 = 5;
	public const EAntiAddiction.AgeState AgeState_BR_INDEX_6 = 6;
	public const EAntiAddiction.AgeState AgeState_BR_INDEX_7 = 7;
	public const EAntiAddiction.AgeState AgeState_BR_INDEX_8 = 8;
	public const EAntiAddiction.AgeState AgeState_BR_INDEX_9 = 9;
	public const EAntiAddiction.AgeState AgeState_TR_INDEX_10 = 10;
	public const EAntiAddiction.AgeState AgeState_TR_INDEX_11 = 11;
	public const EAntiAddiction.AgeState AgeState_TR_INDEX_12 = 12;
	public const EAntiAddiction.AgeState AgeState_TR_INDEX_13 = 13;
	public const EAntiAddiction.AgeState AgeState_TR_INDEX_14 = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AntiAddictionType // TypeDefIndex: 6880
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AntiAddictionType AAT_FFI_GENERAL = 0;
	public const EAntiAddiction.AntiAddictionType AAT_BR_PARENTAL_CONTROL = 1;
	public const EAntiAddiction.AntiAddictionType AAT_TR_PARENTAL_CONTROL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayTimeResetType // TypeDefIndex: 6881
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.PlayTimeResetType PTRT_DAILY = 0;
	public const EAntiAddiction.PlayTimeResetType PTRT_WEEKLY = 1;
	public const EAntiAddiction.PlayTimeResetType PTRT_MONTHLY = 2;
	public const EAntiAddiction.PlayTimeResetType PTRT_LOGIN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AuthState // TypeDefIndex: 6882
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AuthState AuthState_NONE = 0;
	public const EAntiAddiction.AuthState AuthState_SKIPPED = 1;
	public const EAntiAddiction.AuthState AuthState_ING = 2;
	public const EAntiAddiction.AuthState AuthState_FINISHED_FAILED = 3;
	public const EAntiAddiction.AuthState AuthState_FINISHED_SUCCESS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeCtrlStatus // TypeDefIndex: 6883
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeCtrlStatus AgeCtrlStatus_NONE = 0;
	public const EAntiAddiction.AgeCtrlStatus AgeCtrlStatus_ADULT = 1;
	public const EAntiAddiction.AgeCtrlStatus AgeCtrlStatus_MINOR = 2;
	public const EAntiAddiction.AgeCtrlStatus AgeCtrlStatus_UNLEGISLATED = 3;
	public const EAntiAddiction.AgeCtrlStatus AgeCtrlStatus_UNVERIFIED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeCtrlResult // TypeDefIndex: 6884
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_UNLEGISLATED = 0;
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_UNVERIFIED = 1;
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_ADULT = 2;
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_MINOR_APPROVED = 3;
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_MINOR_PENDING = 4;
	public const EAntiAddiction.AgeCtrlResult AgeCtrlResult_MINOR_DENIED = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeCtrlFeature // TypeDefIndex: 6885
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_NONE = 0;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_ANALYTICS = 1;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_APPSFLYER = 2;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_TRACK = 3;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_LOGIN = 4;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_COMMS_VOICE = 5;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_COMMS_CHAT = 6;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_BIND_EMAIL = 7;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_PLATFORM_NICKNAME = 8;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_PLATFORM_PORTRAIT = 9;
	public const EAntiAddiction.AgeCtrlFeature AgeCtrlFeature_PROFILE_SNS = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AgeCtrlPolicy // TypeDefIndex: 6886
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.AgeCtrlPolicy AgeCtrlPolicy_ALLOW = 0;
	public const EAntiAddiction.AgeCtrlPolicy AgeCtrlPolicy_VERIFY = 1;
	public const EAntiAddiction.AgeCtrlPolicy AgeCtrlPolicy_BAN = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DescType // TypeDefIndex: 6887
{

	// Fields
	public int value__; // 0x0
	public const EAntiAddiction.DescType DescTypeNone = 0;
	public const EAntiAddiction.DescType DescTypeLockRegionAndIpRegion = 1;
}
