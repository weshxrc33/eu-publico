// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class WL26SYSBoardFlowPlanFactory // TypeDefIndex: 15522
{

	// Methods

	// RVA: 0x19F55E4 Offset: 0x19F55E4 VA: 0x19F55E4
	public static WL26SYSBoardFlowPlan Create(UIModelWL26SYS.WL26SYSBoardMap boardMap, WL26SYSBoardMovemenResult previousResult, WL26SYSBoardMovemenResult currentResult, ref uint luckyComboIndex) { }

	// RVA: 0x19F5D58 Offset: 0x19F5D58 VA: 0x19F5D58
	private static bool IsResultType(WL26SYSBoardMovemenResult result, IWL26SYSBoardResultData.EBoardResultType resultType) { }

	// RVA: 0x19F5AA0 Offset: 0x19F5AA0 VA: 0x19F5AA0
	private static EWL26SYSBoardDiceType GetDiceType(WL26SYSBoardMovemenResult previousResult, WL26SYSBoardMovemenResult currentResult, ref uint luckyComboIndex, out uint diceMultiplier, out int serialIndex) { }

	// RVA: 0x19F5E74 Offset: 0x19F5E74 VA: 0x19F5E74
	private static void AddMoveAndStay(WL26SYSBoardFlowPlan plan, UIModelWL26SYS.WL26SYSBoardMap boardMap, WL26SYSBoardMovemenResult result, bool isSnowOwl, bool isAurora, WL26SYSGuaranteeRewardCollapseFlowData guarantee) { }

	// RVA: 0x19F62F8 Offset: 0x19F62F8 VA: 0x19F62F8
	private static ELimitedEvent.WL26SysEventType ConvertEventType(IWL26SYSBoardResultData.EBoardResultType resultType) { }
}
