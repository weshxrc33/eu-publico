// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class CreditBehaviorDisplayUtil // TypeDefIndex: 23100
{

	// Fields
	public const string ExcellentBehaviorIconName = "FF_UI_CreditScore_Icon_Excellent";
	public const string ExcellentBehaviorBadgeLocKey = "T_54_L_BEHAVIOR_EXCELLENT_BADGE";

	// Methods

	[IDTag(0)]
	// RVA: 0x3E026C4 Offset: 0x3E026C4 VA: 0x3E026C4
	public static bool IsExcellent(ECreditScore.SummaryLevel summaryLevel) { }

	[IDTag(1)]
	// RVA: 0x3E02720 Offset: 0x3E02720 VA: 0x3E02720
	public static bool IsExcellent(uint summaryLevel) { }

	// RVA: 0x3E02784 Offset: 0x3E02784 VA: 0x3E02784
	public static ResourceID GetExcellentBehaviorIconResourceID() { }
}
