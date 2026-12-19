// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHGRoundTopInfoController : UIBaseController // TypeDefIndex: 17034
{

	// Fields
	private UIHudHGRoundTopInfoView m_View; // 0xB0
	private const float Const_finalCountDownTimeSec = 5;
	private const float Const_WarningLeftTimeSec = 30;
	private DHBCHKFPFLF m_RoundType; // 0xB8
	private bool m_IsShowBoss; // 0xBC
	private bool m_IsShowProgress; // 0xBD
	private int m_ZombieNum; // 0xC0
	private float m_EndTimeSec; // 0xC4
	private UITimeLabelHelper m_NormalTimeHelper; // 0xC8
	private UITimeLabelHelper m_SurviveTimeHelper; // 0xD0
	private bool m_IsKilledZombieCountUpdated; // 0xD8
	private int m_KilledZombieCount; // 0xDC
	private bool m_IsBossHPUpdated; // 0xE0
	private int m_OneLayerMaxHP; // 0xE4
	private int m_CurBossRealHP; // 0xE8
	private bool m_IsShowedFinalCountDown; // 0xEC
	private bool m_IsNeedShowFinalCountDown; // 0xED
	private bool m_IsShowedLeftTimeWarning; // 0xEE
	private bool m_IsNeedShowLeftTimeWarning; // 0xEF
	public float HPAnimDereaseSpeed; // 0xF0
	public int TriggerAnimHPDereaseNum; // 0xF4
	private int m_CurBossAnimHP; // 0xF8
	private int m_CurAnimHPLayerIndex; // 0xFC
	private int m_CurRealHPLayerIndex; // 0x100
	private bool m_IsPlayingBossHPAnim; // 0x104
	private List<Color> m_HPColorList; // 0x108
	private int m_ColorListCount; // 0x110
	private Color m_OrgProgressColor; // 0x114
	private uint m_FightBeginEffectDelaycallID; // 0x124

	// Properties
	private bool IsPlayingBossHPAnim { get; set; }

	// Methods

	// RVA: 0x205C4B0 Offset: 0x205C4B0 VA: 0x205C4B0
	private bool get_IsPlayingBossHPAnim() { }

	// RVA: 0x205C510 Offset: 0x205C510 VA: 0x205C510
	private void set_IsPlayingBossHPAnim(bool value) { }

	// RVA: 0x205C580 Offset: 0x205C580 VA: 0x205C580
	public static ResourceID GetResourceID() { }

	// RVA: 0x205C62C Offset: 0x205C62C VA: 0x205C62C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x205CD3C Offset: 0x205CD3C VA: 0x205CD3C
	private void OnKilledZombieCountChange(int value) { }

	// RVA: 0x205CDAC Offset: 0x205CDAC VA: 0x205CDAC
	public void UpdateShowdata(HGRoundTopDataParam showParam) { }

	// RVA: 0x205D4B8 Offset: 0x205D4B8 VA: 0x205D4B8
	private void SetSurviveRoundStyle() { }

	// RVA: 0x205CF10 Offset: 0x205CF10 VA: 0x205CF10
	private void SetNormalRoundStyle(HGRoundTopDataParam showParam) { }

	// RVA: 0x205D778 Offset: 0x205D778 VA: 0x205D778
	private void PlayFightBeginEffect() { }

	// RVA: 0x205D9D8 Offset: 0x205D9D8 VA: 0x205D9D8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x205D8E0 Offset: 0x205D8E0 VA: 0x205D8E0
	private void CancelDelayCall() { }

	// RVA: 0x205DB00 Offset: 0x205DB00 VA: 0x205DB00
	private void Update() { }

	// RVA: 0x205DC60 Offset: 0x205DC60 VA: 0x205DC60
	private void UpdateSurviveRound() { }

	// RVA: 0x205DB98 Offset: 0x205DB98 VA: 0x205DB98
	private void UpdateNormalRound() { }

	// RVA: 0x205DE38 Offset: 0x205DE38 VA: 0x205DE38
	private void UpdateShowFinalCountDown() { }

	// RVA: 0x205DFFC Offset: 0x205DFFC VA: 0x205DFFC
	private void UpdateProgress() { }

	// RVA: 0x205E514 Offset: 0x205E514 VA: 0x205E514
	private void OnBossOneLayerHPCome(int oneLayerHP) { }

	// RVA: 0x205E7BC Offset: 0x205E7BC VA: 0x205E7BC
	private void OnBossHPChange(UiPveBossHpChangedContext ctx) { }

	// RVA: 0x205EA40 Offset: 0x205EA40 VA: 0x205EA40
	private void OnWaveChange(byte value) { }

	// RVA: 0x205ECDC Offset: 0x205ECDC VA: 0x205ECDC
	private void SetBossHPStaticShow() { }

	// RVA: 0x205E08C Offset: 0x205E08C VA: 0x205E08C
	private void UpdateBossHpProgress() { }

	// RVA: 0x205E968 Offset: 0x205E968 VA: 0x205E968
	private int CalcHpLayerIndex(int hp) { }

	// RVA: 0x205EDD0 Offset: 0x205EDD0 VA: 0x205EDD0
	private float GetHpProgressValue(int hp) { }

	// RVA: 0x205E5D8 Offset: 0x205E5D8 VA: 0x205E5D8
	private void UpdateHpLayerCountAndColor(int curLayerIndex) { }

	// RVA: 0x205E430 Offset: 0x205E430 VA: 0x205E430
	private void UpdateKilledCountProgress() { }

	// RVA: 0x205EE60 Offset: 0x205EE60 VA: 0x205EE60
	private void OpenScoreBoard() { }

	// RVA: 0x205EF50 Offset: 0x205EF50 VA: 0x205EF50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x205F004 Offset: 0x205F004 VA: 0x205F004
	private void <PlayFightBeginEffect>b__38_0() { }

	// RVA: 0x205F030 Offset: 0x205F030 VA: 0x205F030
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x205F038 Offset: 0x205F038 VA: 0x205F038
	public void <>iFixBaseProxy_OnDestroy() { }
}
