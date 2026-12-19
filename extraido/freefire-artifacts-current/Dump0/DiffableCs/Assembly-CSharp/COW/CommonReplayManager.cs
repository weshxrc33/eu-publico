// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class CommonReplayManager // TypeDefIndex: 13587
{

	// Fields
	private static readonly uint[] KnockDownEventTypes; // 0x0
	private static CSVAsyncDataMap<uint, HighlightEventPriorityData> s_HighlightEventPriorityDatas; // 0x8

	// Methods

	// RVA: 0x61A6E28 Offset: 0x61A6E28 VA: 0x61A6E28
	public static bool IsKnockDownEventType(uint eventType) { }

	// RVA: 0x61A6EE8 Offset: 0x61A6EE8 VA: 0x61A6EE8
	public static float GetHighlightTotalTime(BaseHighlightInfo info) { }

	// RVA: 0x61A7078 Offset: 0x61A7078 VA: 0x61A7078
	public static float GetEventsTotalTime(List<ReplayHighlightEvent> events) { }

	// RVA: 0x61A7220 Offset: 0x61A7220 VA: 0x61A7220
	public static bool HasHighlight(BaseHighlightInfo info, bool useMergeLogic = true) { }

	// RVA: 0x61A7328 Offset: 0x61A7328 VA: 0x61A7328
	public static void SelectEpicHighlightEvent(BaseHighlightInfo info) { }

	// RVA: 0x61A7714 Offset: 0x61A7714 VA: 0x61A7714
	public static void ProcessHeadShotHighlightEvents(BaseHighlightInfo info) { }

	// RVA: 0x61A7870 Offset: 0x61A7870 VA: 0x61A7870
	public static void ProcessCSAceHighlightEvents(BaseHighlightInfo info) { }

	// RVA: 0x61A7CD0 Offset: 0x61A7CD0 VA: 0x61A7CD0
	public static EHighLightPlayType SelectFinalHighlightType(BaseHighlightInfo info) { }

	// RVA: 0x61A7E2C Offset: 0x61A7E2C VA: 0x61A7E2C
	public static string GetHighlightShowLabel(BaseHighlightInfo info, EHighLightPlayType highLightPlayType, bool isSettingTab = false) { }

	// RVA: 0x61A8598 Offset: 0x61A8598 VA: 0x61A8598
	public static bool IsInSameRound(ReplayHighlightEvent evt, ReplayHighlightEvent newEvt, uint gameMode) { }

	// RVA: 0x61A863C Offset: 0x61A863C VA: 0x61A863C
	public static bool IsKnockDownInShortTime(ReplayHighlightEvent evt, ReplayHighlightEvent newEvt) { }

	// RVA: 0x61A8714 Offset: 0x61A8714 VA: 0x61A8714
	public static void TryMergeHighlightEvents(BaseHighlightInfo info) { }

	// RVA: 0x61A9140 Offset: 0x61A9140 VA: 0x61A9140
	public static void AdjustFinalMultiKillEvents(List<ReplayHighlightEvent> allKillEvents, BaseHighlightInfo info) { }

	// RVA: 0x61A8FD8 Offset: 0x61A8FD8 VA: 0x61A8FD8
	public static bool IsInShortDistance(ReplayHighlightEvent evt, ReplayHighlightEvent newEvt, uint gameMode) { }

	// RVA: 0x61A93F8 Offset: 0x61A93F8 VA: 0x61A93F8
	public static float CheckDeadHappenInEvent(BaseHighlightInfo info, float startTime, float endTime, uint curRound, float eventTriggerPoint) { }

	// RVA: 0x61A9648 Offset: 0x61A9648 VA: 0x61A9648
	public static void LogHighlightReplayEvent(BaseHighlightInfo highlightInfo, ReplayMatchEventData matchEvent, uint group, float point, int weaponDataID, uint serial, Vector3 pos, uint curRound, Vector3 beKilledPlayerPos, uint playerID = 0) { }

	// RVA: 0x61AA81C Offset: 0x61AA81C VA: 0x61AA81C
	public static void GenerateMultiKillReplayEvent(BaseHighlightInfo highlightInfo, ReplayMatchEventData matchEvent, uint group, float point, int weaponDataID, uint serial, Vector3 pos, uint curRound, Vector3 beKilledPlayerPos, uint playerID = 0) { }

	// RVA: 0x61AADC4 Offset: 0x61AADC4 VA: 0x61AADC4
	private static uint GetEventPriority(uint eventID) { }

	// RVA: 0x61AAFB0 Offset: 0x61AAFB0 VA: 0x61AAFB0
	public static int SortEpicEvent(ReplayHighlightEvent left, ReplayHighlightEvent right) { }

	// RVA: 0x61AB0E4 Offset: 0x61AB0E4 VA: 0x61AB0E4
	public static int SortShowEpicEvent(ReplayHighlightEvent left, ReplayHighlightEvent right) { }

	// RVA: 0x61AA50C Offset: 0x61AA50C VA: 0x61AA50C
	public static void CorrectHighlightEventID(ReplayHighlightEvent highLightEvent, ReplayMatchEventData matchEvent, int weaponDataID, float point, uint serial, bool isKnockdownOrKill, Vector3 pos, uint csRound, ReplayHighlightEventPeriod period, bool isMultiKillCorrect = false) { }

	// RVA: 0x61AB154 Offset: 0x61AB154 VA: 0x61AB154
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13586
{

	// Fields
	public static readonly CommonReplayManager.<>c <>9; // 0x0
	public static Comparison<ReplayHighlightEvent> <>9__13_0; // 0x8
	public static Comparison<ReplayHighlightEvent> <>9__13_1; // 0x10

	// Methods

	// RVA: 0x61AB1F0 Offset: 0x61AB1F0 VA: 0x61AB1F0
	private static void .cctor() { }

	// RVA: 0x61AB254 Offset: 0x61AB254 VA: 0x61AB254
	public void .ctor() { }

	// RVA: 0x61AB25C Offset: 0x61AB25C VA: 0x61AB25C
	internal int <AdjustFinalMultiKillEvents>b__13_0(ReplayHighlightEvent x, ReplayHighlightEvent y) { }

	// RVA: 0x61AB28C Offset: 0x61AB28C VA: 0x61AB28C
	internal int <AdjustFinalMultiKillEvents>b__13_1(ReplayHighlightEvent x, ReplayHighlightEvent y) { }
}
