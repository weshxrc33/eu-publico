// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCombatEggController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15063
{

	// Fields
	private UINB2RESYSCombatEggView m_View; // 0xF0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xF8
	private UINB2RESYSCombatWinController m_WinCtrl; // 0x100
	private GameObject m_PerformanceGO; // 0x108
	private uint m_PerformanceEndDelayCall; // 0x110
	private float m_PerformanceStartTime; // 0x114
	private GameObject m_FinalSpineGO; // 0x118
	private GameObject m_BoomGO; // 0x120
	private Animation m_SubtitleAnimation; // 0x128
	private int m_CharacterVoiceTicket; // 0x130
	private bool m_IsPlayingPerformanceSfx; // 0x134
	private bool m_IsReplay; // 0x135
	private UINB2RESYSCombatEggController.EState m_State; // 0x138
	private UIModelNB2RESYS.CombatResult m_HistoryResult; // 0x140
	public Action AfterEggClosed; // 0x148

	// Properties
	private bool ChallengeCompleted { get; }
	private UIModelNB2RESYS.CombatResult ResultData { get; }

	// Methods

	// RVA: 0x1839090 Offset: 0x1839090 VA: 0x1839090
	private bool get_ChallengeCompleted() { }

	// RVA: 0x1839108 Offset: 0x1839108 VA: 0x1839108
	private UIModelNB2RESYS.CombatResult get_ResultData() { }

	// RVA: 0x183917C Offset: 0x183917C VA: 0x183917C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1839228 Offset: 0x1839228 VA: 0x1839228 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1839280 Offset: 0x1839280 VA: 0x1839280 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x18392D4 Offset: 0x18392D4 VA: 0x18392D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18399C4 Offset: 0x18399C4 VA: 0x18399C4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1839CD0 Offset: 0x1839CD0 VA: 0x1839CD0
	public void PrepareFlyIdle() { }

	// RVA: 0x183A0BC Offset: 0x183A0BC VA: 0x183A0BC
	public void StartEggPerformance(bool isReplay = false) { }

	// RVA: 0x183A390 Offset: 0x183A390 VA: 0x183A390
	public void StartEggPerformanceAt(Vector3 boomWorldPos) { }

	// RVA: 0x183A168 Offset: 0x183A168 VA: 0x183A168
	private void BeginFlower(bool isReplay, bool playBoom, Vector3 boomWorldPos) { }

	// RVA: 0x183A7E8 Offset: 0x183A7E8 VA: 0x183A7E8
	private void PlayFlowerSpine() { }

	// RVA: 0x183B1A4 Offset: 0x183B1A4 VA: 0x183B1A4
	private static float GetSpineAnimDuration(GameObject root, string animName) { }

	// RVA: 0x183B4A8 Offset: 0x183B4A8 VA: 0x183B4A8
	private void OnAnimEvent(string eventName) { }

	// RVA: 0x183B5B8 Offset: 0x183B5B8 VA: 0x183B5B8
	private void OnPerformanceEnd() { }

	// RVA: 0x183B62C Offset: 0x183B62C VA: 0x183B62C
	private void OnSkipAnimClick() { }

	// RVA: 0x1839ACC Offset: 0x1839ACC VA: 0x1839ACC
	private void DestroyPerformance() { }

	// RVA: 0x183BA80 Offset: 0x183BA80 VA: 0x183BA80
	private void LogPerformanceViewTime() { }

	// RVA: 0x183AD30 Offset: 0x183AD30 VA: 0x183AD30
	private void ShowFinalFrame() { }

	// RVA: 0x183C158 Offset: 0x183C158 VA: 0x183C158
	public void ReviewHistoryResult(UIModelNB2RESYS.CombatResult result) { }

	// RVA: 0x183C1C8 Offset: 0x183C1C8 VA: 0x183C1C8
	private void ShowResult() { }

	// RVA: 0x183C84C Offset: 0x183C84C VA: 0x183C84C
	private void OnAcceptClick() { }

	// RVA: 0x183C9A0 Offset: 0x183C9A0 VA: 0x183C9A0
	private void OnCloseClick() { }

	// RVA: 0x183CA1C Offset: 0x183CA1C VA: 0x183CA1C
	private void OnReplayClick() { }

	// RVA: 0x183CB14 Offset: 0x183CB14 VA: 0x183CB14
	private void OnShareClick() { }

	// RVA: 0x183CCF0 Offset: 0x183CCF0 VA: 0x183CCF0
	private void OnRoleTalkClick() { }

	// RVA: 0x183CD48 Offset: 0x183CD48 VA: 0x183CD48 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x183CE84 Offset: 0x183CE84 VA: 0x183CE84 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x183CFC0 Offset: 0x183CFC0 VA: 0x183CFC0 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x183D12C Offset: 0x183D12C VA: 0x183D12C Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x183D1F0 Offset: 0x183D1F0 VA: 0x183D1F0 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x183D0A0 Offset: 0x183D0A0 VA: 0x183D0A0
	private void SendShareLog(uint platform, bool success) { }

	// RVA: 0x183B320 Offset: 0x183B320 VA: 0x183B320
	private void PlayPerformanceAudio() { }

	// RVA: 0x183B8D8 Offset: 0x183B8D8 VA: 0x183B8D8
	private void StopPerformanceSfx() { }

	// RVA: 0x183C73C Offset: 0x183C73C VA: 0x183C73C
	private void PlayRoleTalk() { }

	// RVA: 0x1839C28 Offset: 0x1839C28 VA: 0x1839C28
	private void StopCharacterVoice() { }

	// RVA: 0x183D2B4 Offset: 0x183D2B4 VA: 0x183D2B4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x183D3D4 Offset: 0x183D3D4 VA: 0x183D3D4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1839688 Offset: 0x1839688 VA: 0x1839688
	private void CacheSubtitleAnimation() { }

	// RVA: 0x1839EF8 Offset: 0x1839EF8 VA: 0x1839EF8
	private void HoldSubtitleAtStart() { }

	// RVA: 0x183B744 Offset: 0x183B744 VA: 0x183B744
	private void HoldSubtitleAtEnd() { }

	// RVA: 0x183A620 Offset: 0x183A620 VA: 0x183A620
	private void PlaySubtitleAnimation() { }

	// RVA: 0x1839D54 Offset: 0x1839D54 VA: 0x1839D54
	private void ShowIdleSpine(bool restartAnim) { }

	// RVA: 0x183BE88 Offset: 0x183BE88 VA: 0x183BE88
	private void EnsureIdleSpine() { }

	// RVA: 0x183BBC4 Offset: 0x183BBC4 VA: 0x183BBC4
	private static bool PlaySpineAnim(GameObject root, string animName, bool loop) { }

	// RVA: 0x183A42C Offset: 0x183A42C VA: 0x183A42C
	private void PlayBoom(Vector3 worldPos) { }

	// RVA: 0x183B980 Offset: 0x183B980 VA: 0x183B980
	private void DestroyBoom() { }

	// RVA: 0x1839854 Offset: 0x1839854 VA: 0x1839854
	private void ShowDefault() { }

	// RVA: 0x183D458 Offset: 0x183D458 VA: 0x183D458
	public void .ctor() { }

	// RVA: 0x183D468 Offset: 0x183D468 VA: 0x183D468
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x183D470 Offset: 0x183D470 VA: 0x183D470
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x183D478 Offset: 0x183D478 VA: 0x183D478
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x183D480 Offset: 0x183D480 VA: 0x183D480
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x183D488 Offset: 0x183D488 VA: 0x183D488
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x183D490 Offset: 0x183D490 VA: 0x183D490
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x183D498 Offset: 0x183D498 VA: 0x183D498
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x183D4A0 Offset: 0x183D4A0 VA: 0x183D4A0
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x183D4A8 Offset: 0x183D4A8 VA: 0x183D4A8
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 15062
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSCombatEggController.EState Hidden = 0;
	public const UINB2RESYSCombatEggController.EState FlyIdle = 1;
	public const UINB2RESYSCombatEggController.EState Performance = 2;
	public const UINB2RESYSCombatEggController.EState FinalFrame = 3;
	public const UINB2RESYSCombatEggController.EState WaitingResult = 4;
	public const UINB2RESYSCombatEggController.EState Result = 5;
}
