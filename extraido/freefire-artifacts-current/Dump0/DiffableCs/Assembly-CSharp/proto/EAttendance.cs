// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAttendance // TypeDefIndex: 6590
{

	// Methods

	// RVA: 0x3985B50 Offset: 0x3985B50 VA: 0x3985B50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranRewardStatus // TypeDefIndex: 6572
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranRewardStatus VeteranRewardStatus_NOT_SIGNED = 0;
	public const EAttendance.VeteranRewardStatus VeteranRewardStatus_SIGNED = 1;
	public const EAttendance.VeteranRewardStatus VeteranRewardStatus_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranClass // TypeDefIndex: 6573
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranClass VeteranClass_NONE = 0;
	public const EAttendance.VeteranClass VeteranClass_NOMAL = 1;
	public const EAttendance.VeteranClass VeteranClass_SENIOR = 2;
	public const EAttendance.VeteranClass VeteranClass_RICH = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranTaskBigPrize // TypeDefIndex: 6574
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranTaskBigPrize VeteranTaskBigPrize_NOT_AVALIBLE = 0;
	public const EAttendance.VeteranTaskBigPrize VeteranTaskBigPrize_CAN_GET = 1;
	public const EAttendance.VeteranTaskBigPrize VeteranTaskBigPrize_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AttendanceType // TypeDefIndex: 6575
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.AttendanceType AttendanceType_NORMAL = 0;
	public const EAttendance.AttendanceType AttendanceType_TURNTABLE = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FestivalAttendanceState // TypeDefIndex: 6576
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.FestivalAttendanceState FestivalAttendanceState_NOT_SIGNED = 0;
	public const EAttendance.FestivalAttendanceState FestivalAttendanceState_SIGNED = 1;
	public const EAttendance.FestivalAttendanceState FestivalAttendanceState_CLAIMED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranAwardType // TypeDefIndex: 6577
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranAwardType VeteranAwardType_NONE = 0;
	public const EAttendance.VeteranAwardType VeteranAwardType_RETURN = 1;
	public const EAttendance.VeteranAwardType VeteranAwardType_BUNDLE = 2;
	public const EAttendance.VeteranAwardType VeteranAwardType_STAGE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranReturnAwardType // TypeDefIndex: 6578
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranReturnAwardType VeteranReturnAwardType_NONE = 0;
	public const EAttendance.VeteranReturnAwardType VeteranReturnAwardType_RETURN_LOGIN = 1;
	public const EAttendance.VeteranReturnAwardType VeteranReturnAwardType_FIRST_GAME = 2;
	public const EAttendance.VeteranReturnAwardType VeteranReturnAwardType_SIGN_IN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranTaskClass // TypeDefIndex: 6579
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranTaskClass VeteranTaskClass_NONE = 0;
	public const EAttendance.VeteranTaskClass VeteranTaskClass_SIMPLE = 1;
	public const EAttendance.VeteranTaskClass VeteranTaskClass_NORMAL = 2;
	public const EAttendance.VeteranTaskClass VeteranTaskClass_HARD = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranTaskType // TypeDefIndex: 6580
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranTaskType VeteranTaskType_NONE = 0;
	public const EAttendance.VeteranTaskType VeteranTaskType_NORMAL = 1;
	public const EAttendance.VeteranTaskType VeteranTaskType_COOPERATION = 2;
	public const EAttendance.VeteranTaskType VeteranTaskType_DAILY = 3;
	public const EAttendance.VeteranTaskType VeteranTaskType_PREVETERAN = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranTag // TypeDefIndex: 6581
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranTag VeteranTag_NONE = 0;
	public const EAttendance.VeteranTag VeteranTag_LEAVEDAYS = 1;
	public const EAttendance.VeteranTag VeteranTag_ACCOUNTLEVEL = 2;
	public const EAttendance.VeteranTag VeteranTag_LIFETIME = 3;
	public const EAttendance.VeteranTag VeteranTag_BRMAXRANKSORT = 4;
	public const EAttendance.VeteranTag VeteranTag_CSMAXRANKSORT = 5;
	public const EAttendance.VeteranTag VeteranTag_PREFERMODE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranLeaveDays // TypeDefIndex: 6582
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranLeaveDays VeteranLeaveDays_NONE = 0;
	public const EAttendance.VeteranLeaveDays VeteranLeaveDays_SHORT = 1;
	public const EAttendance.VeteranLeaveDays VeteranLeaveDays_NORMAL = 2;
	public const EAttendance.VeteranLeaveDays VeteranLeaveDays_LONG = 3;
	public const EAttendance.VeteranLeaveDays VeteranLeaveDays_VERYLONG = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranPaidLevel // TypeDefIndex: 6583
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_NONE = 0;
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_NOTR = 1;
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_SMALLR = 2;
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_MEDIUMR = 3;
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_BIGR = 4;
	public const EAttendance.VeteranPaidLevel VeteranPaidLevel_LONGTERMUNPAID = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranReturnLevel // TypeDefIndex: 6584
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranReturnLevel VeteranReturnLevel_NONE = 0;
	public const EAttendance.VeteranReturnLevel VeteranReturnLevel_JUNIOR = 1;
	public const EAttendance.VeteranReturnLevel VeteranReturnLevel_INTERMEDIATE = 2;
	public const EAttendance.VeteranReturnLevel VeteranReturnLevel_SENIOR = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PreVeteranActionType // TypeDefIndex: 6585
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.PreVeteranActionType PreVeteranActionType_NONE = 0;
	public const EAttendance.PreVeteranActionType PreVeteranActionType_ACTIVITY = 1;
	public const EAttendance.PreVeteranActionType PreVeteranActionType_BUFF = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranTermType // TypeDefIndex: 6586
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranTermType VeteranTermType_NONE = 0;
	public const EAttendance.VeteranTermType VeteranTermType_SHORT = 1;
	public const EAttendance.VeteranTermType VeteranTermType_LONG = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranAwardOutputType // TypeDefIndex: 6587
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranAwardOutputType VeteranAwardOutputType_NONE = 0;
	public const EAttendance.VeteranAwardOutputType VeteranAwardOutputType_WEIGHT = 1;
	public const EAttendance.VeteranAwardOutputType VeteranAwardOutputType_WEIGHT_FILTER = 2;
	public const EAttendance.VeteranAwardOutputType VeteranAwardOutputType_WEAPON = 3;
	public const EAttendance.VeteranAwardOutputType VeteranAwardOutputType_WEAPON_FILTER = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranFeatureType // TypeDefIndex: 6588
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NONE = 0;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NO_THRESHOLD_REWARD = 1;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_FIRST_GAME_REWARD = 2;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_SHORT_TASK_REWARD = 3;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_SIGN_IN = 4;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_BP_FREE = 5;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_BP_CHARGE = 6;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_BP_PRICE = 7;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_NORMAL_LONG_TASK_REWARD = 8;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_PREVET_TASK_REWARD = 9;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_DISCOUNT_STORE = 10;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_DISCOUNT_STORE_DISCOUNT = 11;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_RECOMMEND_PUSH = 12;
	public const EAttendance.VeteranFeatureType VeteranFeatureType_PREVET_TRIGGER = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VeteranBarrageType // TypeDefIndex: 6589
{

	// Fields
	public int value__; // 0x0
	public const EAttendance.VeteranBarrageType VeteranBarrageType_NONE = 0;
	public const EAttendance.VeteranBarrageType VeteranBarrageType_ONLINE_FRIEND = 1;
	public const EAttendance.VeteranBarrageType VeteranBarrageType_LB_RANK = 2;
	public const EAttendance.VeteranBarrageType VeteranBarrageType_LB_WP = 3;
	public const EAttendance.VeteranBarrageType VeteranBarrageType_WINING_STREAKS = 4;
	public const EAttendance.VeteranBarrageType VeteranBarrageType_RANK_CHANGE = 5;
}
