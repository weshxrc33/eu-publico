// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCombatController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15060
{

	// Fields
	private UINB2RESYSCombatView m_View; // 0xF0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xF8
	private UIModelBigEvent m_ModelBigEvent; // 0x100
	private UINB2RESYSSpine.RoleSpineHelper m_PrepareSpine; // 0x108
	private GameObject m_FullScreenAttackGO; // 0x110
	private GameObject m_FullScreenWinGO; // 0x118
	private GameObject m_FullScreenLoseGO; // 0x120
	private bool m_HasWin; // 0x128
	private bool m_IsReplaying; // 0x129
	private UIModelNB2RESYS.CombatResult m_Data; // 0x130
	public Action AfterCombatWinResult; // 0x138
	public Action AfterCombatLoseResult; // 0x140
	private int m_CharacterVoiceTicket; // 0x148
	private bool m_CounterStarted; // 0x14C
	private bool m_CounterReady; // 0x14D
	private float m_DelayTime_NotSampled; // 0x150
	private float m_DelayTime_DuringSample; // 0x154
	private uint m_DelayHideComeOn; // 0x158
	private int m_RandomVoiceIndex; // 0x15C
	private float m_FullScreenAttackStartTime; // 0x160
	private bool m_IsFirstWatch; // 0x164
	private UINB2RESYSCombatCounterController m_CounterController; // 0x168
	private UINB2RESYSCombatWinController m_WinController; // 0x170
	private UINB2RESYSCombatLoseController m_LoseController; // 0x178
	private int m_QTEAnimStep; // 0x180
	private bool m_CanStepSampleAnim; // 0x184
	private uint m_DelayPlayQTEAnimFromCurStep; // 0x188
	private uint m_DelayEndCinematic; // 0x18C

	// Methods

	// RVA: 0x18324BC Offset: 0x18324BC VA: 0x18324BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1832568 Offset: 0x1832568 VA: 0x1832568 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x18325C0 Offset: 0x18325C0 VA: 0x18325C0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1832614 Offset: 0x1832614 VA: 0x1832614 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1832C30 Offset: 0x1832C30 VA: 0x1832C30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1832FC4 Offset: 0x1832FC4 VA: 0x1832FC4
	private void CancelDelayCall(ref uint delayCall) { }

	// RVA: 0x183308C Offset: 0x183308C VA: 0x183308C
	private bool IsResultWin() { }

	// RVA: 0x18329F0 Offset: 0x18329F0 VA: 0x18329F0
	private void ShowDefault() { }

	// RVA: 0x18330F0 Offset: 0x18330F0 VA: 0x18330F0
	public void StartCutScene() { }

	// RVA: 0x18334EC Offset: 0x18334EC VA: 0x18334EC
	private void ShowCombatAgain() { }

	// RVA: 0x1833608 Offset: 0x1833608 VA: 0x1833608
	private void ReplayCombat() { }

	// RVA: 0x1833858 Offset: 0x1833858 VA: 0x1833858
	private void OnCloseBtn() { }

	// RVA: 0x18337F4 Offset: 0x18337F4 VA: 0x18337F4
	private void ResetCounterState() { }

	// RVA: 0x1833F40 Offset: 0x1833F40 VA: 0x1833F40
	private void FullScreenAttack() { }

	// RVA: 0x1834148 Offset: 0x1834148 VA: 0x1834148
	private void FullScreenWin() { }

	// RVA: 0x1834290 Offset: 0x1834290 VA: 0x1834290
	private void OnAnimEvt(string evtName) { }

	// RVA: 0x18349E8 Offset: 0x18349E8 VA: 0x18349E8
	private void OnSkipAnimBtn() { }

	// RVA: 0x1833AE0 Offset: 0x1833AE0 VA: 0x1833AE0
	private void LogAttackViewTime() { }

	// RVA: 0x18345CC Offset: 0x18345CC VA: 0x18345CC
	private void OnAttackEnd() { }

	// RVA: 0x1832D88 Offset: 0x1832D88 VA: 0x1832D88
	private void DestroyGO(ref GameObject go) { }

	// RVA: 0x1834CD8 Offset: 0x1834CD8 VA: 0x1834CD8
	private void OnCounterReady() { }

	// RVA: 0x183544C Offset: 0x183544C VA: 0x183544C
	private void OnQTEButton() { }

	// RVA: 0x18346E0 Offset: 0x18346E0 VA: 0x18346E0
	private void OnCounterEnd() { }

	// RVA: 0x1832E90 Offset: 0x1832E90 VA: 0x1832E90
	private void DestroySpine() { }

	// RVA: 0x18357C0 Offset: 0x18357C0 VA: 0x18357C0
	private void OnCombatAgainBtn() { }

	// RVA: 0x18358B4 Offset: 0x18358B4 VA: 0x18358B4
	private void OnLoseBgBtn() { }

	// RVA: 0x1833C70 Offset: 0x1833C70 VA: 0x1833C70
	private void ShowResult(bool win) { }

	// RVA: 0x183597C Offset: 0x183597C VA: 0x183597C
	private void RefreshWinView() { }

	// RVA: 0x1835D58 Offset: 0x1835D58 VA: 0x1835D58
	private void RefreshLoseView() { }

	// RVA: 0x1834888 Offset: 0x1834888 VA: 0x1834888
	private void PlayComeOnVoice() { }

	// RVA: 0x18374D8 Offset: 0x18374D8 VA: 0x18374D8
	private void HideComeOn() { }

	// RVA: 0x1837664 Offset: 0x1837664 VA: 0x1837664
	private void OnRoleTalkBtn() { }

	// RVA: 0x1836C54 Offset: 0x1836C54 VA: 0x1836C54
	private void PlayCharacterVoice(uint data) { }

	// RVA: 0x1832F1C Offset: 0x1832F1C VA: 0x1832F1C
	private void StopCharacterVoice() { }

	// RVA: 0x1837798 Offset: 0x1837798 VA: 0x1837798
	private void OnShareBtn() { }

	// RVA: 0x1837A0C Offset: 0x1837A0C VA: 0x1837A0C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1837C2C Offset: 0x1837C2C VA: 0x1837C2C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1837D30 Offset: 0x1837D30 VA: 0x1837D30 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x1837EB8 Offset: 0x1837EB8 VA: 0x1837EB8 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1837F30 Offset: 0x1837F30 VA: 0x1837F30 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x1837DC0 Offset: 0x1837DC0 VA: 0x1837DC0
	private void SendShareLog(uint platform, bool success) { }

	// RVA: 0x1837FA8 Offset: 0x1837FA8 VA: 0x1837FA8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18380E8 Offset: 0x18380E8 VA: 0x18380E8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x183816C Offset: 0x183816C VA: 0x183816C
	public void ReviewHistoryResult(UIModelNB2RESYS.CombatResult result) { }

	// RVA: 0x18354E4 Offset: 0x18354E4 VA: 0x18354E4
	private void StepSampleAnim() { }

	// RVA: 0x18384E0 Offset: 0x18384E0 VA: 0x18384E0
	private void PlayQTEAnimFromFrame(int frame) { }

	// RVA: 0x18386EC Offset: 0x18386EC VA: 0x18386EC
	private void DelayPlayQTEAnimFromCurStep() { }

	// RVA: 0x1833168 Offset: 0x1833168 VA: 0x1833168
	private void PlayCinematic() { }

	// RVA: 0x1838A28 Offset: 0x1838A28 VA: 0x1838A28
	private void EndCinematic() { }

	// RVA: 0x1834BF0 Offset: 0x1834BF0 VA: 0x1834BF0
	private void ShowHealthBar(bool show) { }

	// RVA: 0x1838A9C Offset: 0x1838A9C VA: 0x1838A9C
	private void RefreshMyInfoOnHealthBar() { }

	// RVA: 0x1838994 Offset: 0x1838994 VA: 0x1838994
	private void FadeInHealthBar() { }

	[ContextMenu("TestHealthBar")]
	// RVA: 0x1834554 Offset: 0x1834554 VA: 0x1834554
	private void PlayHealthBarAnim() { }

	// RVA: 0x18347F4 Offset: 0x18347F4 VA: 0x18347F4
	private void FadeOutHealthBar() { }

	// RVA: 0x1833DEC Offset: 0x1833DEC VA: 0x1833DEC
	private string GetHealthBarAnimClip() { }

	// RVA: 0x1835360 Offset: 0x1835360 VA: 0x1835360
	private void DoVibrate() { }

	// RVA: 0x1838BF4 Offset: 0x1838BF4 VA: 0x1838BF4
	public void .ctor() { }

	// RVA: 0x1838C14 Offset: 0x1838C14 VA: 0x1838C14
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1838C1C Offset: 0x1838C1C VA: 0x1838C1C
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x1838C24 Offset: 0x1838C24 VA: 0x1838C24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1838C2C Offset: 0x1838C2C VA: 0x1838C2C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1838C34 Offset: 0x1838C34 VA: 0x1838C34
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1838C3C Offset: 0x1838C3C VA: 0x1838C3C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1838C44 Offset: 0x1838C44 VA: 0x1838C44
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x1838C4C Offset: 0x1838C4C VA: 0x1838C4C
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x1838C54 Offset: 0x1838C54 VA: 0x1838C54
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }
}
