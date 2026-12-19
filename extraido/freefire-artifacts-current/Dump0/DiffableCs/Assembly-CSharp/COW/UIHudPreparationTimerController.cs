// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPreparationTimerController : UIBaseController // TypeDefIndex: 21830
{

	// Fields
	private UIHudPreparationTimerView m_View; // 0xB0
	private float m_StartTime; // 0xB8
	private float m_TotalTime; // 0xBC
	private EPreparationTimerType m_ContextType; // 0xC0
	private float m_Stage1Time; // 0xC4
	private AudioResource m_medKitLoopAudio; // 0xC8
	private AudioResource m_shieldRecoverLoopAduio; // 0xD0
	private AudioResource m_personalShopLoopAudio; // 0xD8
	private AudioResource m_teamBuffSupporterLoopAudio; // 0xE0
	private AudioResource m_reinforcedAnvilLoopAudio; // 0xE8
	private AudioResource m_rmdEatFoodLoopAudio; // 0xF0
	private AudioResource m_hippoCrisisOpenBoxLoopAudio; // 0xF8
	private uint m_UsingInteractableLvObjID; // 0x100
	private object m_ContextParam1; // 0x108
	private object m_ContextParam2; // 0x110
	private HMGPJFPFGNN m_CurrentObserverID; // 0x118
	private bool m_IsPrepareFinished; // 0x130
	private UInt128 m_PreUIGroup; // 0x138
	private uint m_UpgradeWeaponUID; // 0x148
	private int m_LastTimeLabelTenths; // 0x14C
	private float m_CurrentProgressSpeed; // 0x150
	private float m_CurrentProgressRate; // 0x154
	private uint m_PreparationSound2d; // 0x158
	private GameObject m_PreparationSound; // 0x160
	private GameObject m_EatSeafoodCookieSound; // 0x168
	private AudioResource m_OpenTreasureHuntSound; // 0x170
	private GameObject m_EatInfiniteCakeSound; // 0x178
	private bool m_EatNoodleStartOnCabinPhase; // 0x180

	// Properties
	public EPreparationTimerType ContextType { get; }

	// Methods

	// RVA: 0x37EF884 Offset: 0x37EF884 VA: 0x37EF884
	public EPreparationTimerType get_ContextType() { }

	// RVA: 0x37EF8DC Offset: 0x37EF8DC VA: 0x37EF8DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x37EF988 Offset: 0x37EF988 VA: 0x37EF988 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x37EF9E8 Offset: 0x37EF9E8 VA: 0x37EF9E8
	public static bool DontDestroy() { }

	// RVA: 0x37EFA34 Offset: 0x37EFA34 VA: 0x37EFA34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37EFC68 Offset: 0x37EFC68 VA: 0x37EFC68 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x37F0484 Offset: 0x37F0484 VA: 0x37F0484
	private void ResetTimeLabelCache() { }

	// RVA: 0x37F0858 Offset: 0x37F0858 VA: 0x37F0858
	private void RefreshTimeLabel(float remainingTime) { }

	// RVA: 0x37F0B08 Offset: 0x37F0B08 VA: 0x37F0B08
	private void Update() { }

	// RVA: 0x37F45F4 Offset: 0x37F45F4 VA: 0x37F45F4
	private void UpdateProgressType() { }

	// RVA: 0x37F74CC Offset: 0x37F74CC VA: 0x37F74CC
	private void OnProgressRateChanged(float value) { }

	// RVA: 0x37F75EC Offset: 0x37F75EC VA: 0x37F75EC
	private void OnProgressSpeedChanged(float value) { }

	// RVA: 0x37F7660 Offset: 0x37F7660 VA: 0x37F7660 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37F788C Offset: 0x37F788C VA: 0x37F788C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37F8008 Offset: 0x37F8008 VA: 0x37F8008 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x37F48D4 Offset: 0x37F48D4 VA: 0x37F48D4
	private bool IsPreparationBlockedByMount(Player player, EPreparationTimerType type) { }

	// RVA: 0x37F81F8 Offset: 0x37F81F8 VA: 0x37F81F8
	private void OnPreparationStart(PreparationStartContext ctx) { }

	// RVA: 0x37FC46C Offset: 0x37FC46C VA: 0x37FC46C
	private bool UseInhalerLikeItem() { }

	// RVA: 0x37FCEC0 Offset: 0x37FCEC0 VA: 0x37FCEC0
	private void OnPreparationNewCancel() { }

	// RVA: 0x37F6B84 Offset: 0x37F6B84 VA: 0x37F6B84
	private void OnPreparationCancel(GEvent param) { }

	// RVA: 0x37FD328 Offset: 0x37FD328 VA: 0x37FD328
	private void OnCancel(object[] param) { }

	// RVA: 0x37FD6A4 Offset: 0x37FD6A4 VA: 0x37FD6A4
	private void OnPreparationEnd() { }

	// RVA: 0x37F6A24 Offset: 0x37F6A24 VA: 0x37F6A24
	private void RefreshActionHudForCurrentTriggerAfterMedkit() { }

	// RVA: 0x37FDB24 Offset: 0x37FDB24 VA: 0x37FDB24
	private void OnPlayerCancelUseItem(uint pId, uint dataId) { }

	// RVA: 0x37FD2B4 Offset: 0x37FD2B4 VA: 0x37FD2B4
	private void OnPreparationRecordWeaponUID(uint uid) { }

	// RVA: 0x37FDDA8 Offset: 0x37FDDA8 VA: 0x37FDDA8
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x37FDEE8 Offset: 0x37FDEE8 VA: 0x37FDEE8
	private void OnLocalPlayerRevive() { }

	// RVA: 0x37FDF48 Offset: 0x37FDF48 VA: 0x37FDF48
	private void OnPlayerRemoveBomb(uint id, int value1) { }

	// RVA: 0x37F4A18 Offset: 0x37F4A18 VA: 0x37F4A18
	private void DoCancelUse(bool stopall = true, bool isCancelBtn = false) { }

	// RVA: 0x37F4240 Offset: 0x37F4240 VA: 0x37F4240
	private void ClearData() { }

	// RVA: 0x37F41D8 Offset: 0x37F41D8 VA: 0x37F41D8
	private bool HasValidData() { }

	// RVA: 0x37F7464 Offset: 0x37F7464 VA: 0x37F7464
	private bool IsCustomProgressType() { }

	// RVA: 0x37F4588 Offset: 0x37F4588 VA: 0x37F4588
	private bool IsProgressType() { }

	// RVA: 0x37FC380 Offset: 0x37FC380 VA: 0x37FC380
	private bool CannotInterrupted() { }

	// RVA: 0x37FC3E8 Offset: 0x37FC3E8 VA: 0x37FC3E8
	private bool CannotRetry() { }

	// RVA: 0x37F486C Offset: 0x37F486C VA: 0x37F486C
	private bool CanSimulationFinish() { }

	// RVA: 0x37FE060 Offset: 0x37FE060 VA: 0x37FE060
	private void OnDecreaseInPreparation(GEvent evt) { }

	// RVA: 0x37FE30C Offset: 0x37FE30C VA: 0x37FE30C
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x37FE49C Offset: 0x37FE49C VA: 0x37FE49C
	private void OnRoomOBIsCamTypeFree(bool isFree) { }

	// RVA: 0x37FC2A4 Offset: 0x37FC2A4 VA: 0x37FC2A4
	private bool TryClearInRoomOBFreeCam() { }

	// RVA: 0x37FE538 Offset: 0x37FE538 VA: 0x37FE538
	private void StopPreparationSounds() { }

	// RVA: 0x37FE8A8 Offset: 0x37FE8A8 VA: 0x37FE8A8
	private void OnDisable() { }

	// RVA: 0x37FC4DC Offset: 0x37FC4DC VA: 0x37FC4DC
	private bool IsUsingMedkitLikeItem() { }

	// RVA: 0x37FC758 Offset: 0x37FC758 VA: 0x37FC758
	private void TryStopPlayShieldRecoverLoopSound() { }

	// RVA: 0x37FCAC8 Offset: 0x37FCAC8 VA: 0x37FCAC8
	private void TryStopPlayRMDEatFoodLoopSound() { }

	// RVA: 0x37FC834 Offset: 0x37FC834 VA: 0x37FC834
	private void TryStopUsePersonalShopSound() { }

	// RVA: 0x37FC910 Offset: 0x37FC910 VA: 0x37FC910
	private void TryStopUseTeamBuffSupporterSound() { }

	// RVA: 0x37F7F2C Offset: 0x37F7F2C VA: 0x37F7F2C
	private void TryStopUseReinforcedAnvilSound() { }

	// RVA: 0x37FC9EC Offset: 0x37FC9EC VA: 0x37FC9EC
	private void TryStopHippCrisisOpenBoxSound() { }

	// RVA: 0x37FE9AC Offset: 0x37FE9AC VA: 0x37FE9AC
	private void OnLittleGirlStateChange(LevelSeafoodLittleGirl ctx) { }

	// RVA: 0x37FCD58 Offset: 0x37FCD58 VA: 0x37FCD58
	private void HandleLittleGirlStateChange(LevelSeafoodLittleGirl littleGirl) { }

	// RVA: 0x37FEB84 Offset: 0x37FEB84 VA: 0x37FEB84
	private void OnCancelBtnClick() { }

	// RVA: 0x37FCBA4 Offset: 0x37FCBA4 VA: 0x37FCBA4
	private void SetCancelBtnActive() { }

	// RVA: 0x37FC554 Offset: 0x37FC554 VA: 0x37FC554
	public void SendHoldLevelObjectMessage(uint uid, DJPPHMNBDGN lvType, bool isStart) { }

	// RVA: 0x37F70A0 Offset: 0x37F70A0 VA: 0x37F70A0
	private PNENKICOHND GetLocalPacemakerStatus() { }

	// RVA: 0x37F47BC Offset: 0x37F47BC VA: 0x37F47BC
	private float GetAssistedTimeForPacemaker() { }

	// RVA: 0x37F73C4 Offset: 0x37F73C4 VA: 0x37F73C4
	private float GetRemainingTimeForPacemaker() { }

	// RVA: 0x37F06F8 Offset: 0x37F06F8 VA: 0x37F06F8
	private void InitPacemakerAcceleratePanelDepth() { }

	// RVA: 0x37F7234 Offset: 0x37F7234 VA: 0x37F7234
	private void ShowPacemakerWithAssistEffect(bool show, float progress) { }

	// RVA: 0x37F04E8 Offset: 0x37F04E8 VA: 0x37F04E8
	private void ShowWL26DanceVfx(bool show) { }

	// RVA: 0x37FEC7C Offset: 0x37FEC7C VA: 0x37FEC7C
	public void .ctor() { }

	// RVA: 0x37FED40 Offset: 0x37FED40 VA: 0x37FED40
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x37FED48 Offset: 0x37FED48 VA: 0x37FED48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37FED50 Offset: 0x37FED50 VA: 0x37FED50
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x37FED58 Offset: 0x37FED58 VA: 0x37FED58
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x37FED60 Offset: 0x37FED60 VA: 0x37FED60
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37FED68 Offset: 0x37FED68 VA: 0x37FED68
	public void <>iFixBaseProxy_OnUIClose() { }
}
