// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHGRoundTopTwoBossInfoController : UIBaseController // TypeDefIndex: 17035
{

	// Fields
	private UIHudHGRoundTopTwoBossInfoView m_View; // 0xB0
	private const float Const_finalCountDownTimeSec = 5;
	private DHBCHKFPFLF m_RoundType; // 0xB8
	private bool m_IsShowBoss; // 0xBC
	private bool m_IsShowProgress; // 0xBD
	private float m_EndTimeSec; // 0xC0
	private UITimeLabelHelper m_NormalTimeHelper; // 0xC8
	private bool m_IsBossHPUpdated; // 0xD0
	private ulong m_CurBossID; // 0xD8
	private int m_OneLayerMaxHP; // 0xE0
	private int m_CurBossRealHP; // 0xE4
	private bool m_IsShowedFinalCountDown; // 0xE8
	private bool m_IsNeedShowFinalCountDown; // 0xE9
	public float HPAnimDereaseSpeed; // 0xEC
	public int TriggerAnimHPDereaseNum; // 0xF0
	private int m_CurBossAnimHP; // 0xF4
	private int m_CurAnimHPLayerIndex; // 0xF8
	private int m_CurRealHPLayerIndex; // 0xFC
	private bool m_IsPlayingBossHPAnim; // 0x100
	private List<Color> m_HPColorList; // 0x108
	private int m_ColorListCount; // 0x110
	private Color m_OrgProgressColor; // 0x114

	// Properties
	private bool IsPlayingBossHPAnim { get; set; }

	// Methods

	// RVA: 0x205F040 Offset: 0x205F040 VA: 0x205F040
	private bool get_IsPlayingBossHPAnim() { }

	// RVA: 0x205F0A0 Offset: 0x205F0A0 VA: 0x205F0A0
	private void set_IsPlayingBossHPAnim(bool value) { }

	// RVA: 0x205F110 Offset: 0x205F110 VA: 0x205F110
	public static ResourceID GetResourceID() { }

	// RVA: 0x205F1BC Offset: 0x205F1BC VA: 0x205F1BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x205F95C Offset: 0x205F95C VA: 0x205F95C
	public void UpdateShowdata(HGRoundTopDataParam showParam) { }

	// RVA: 0x205FA28 Offset: 0x205FA28 VA: 0x205FA28
	private void SetNormalRoundStyle(HGRoundTopDataParam showParam) { }

	// RVA: 0x205FE64 Offset: 0x205FE64 VA: 0x205FE64 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x205FEC8 Offset: 0x205FEC8 VA: 0x205FEC8
	private void Update() { }

	// RVA: 0x205FF3C Offset: 0x205FF3C VA: 0x205FF3C
	private void UpdateNormalRound() { }

	// RVA: 0x205FFF8 Offset: 0x205FFF8 VA: 0x205FFF8
	private void UpdateShowFinalCountDown() { }

	// RVA: 0x206012C Offset: 0x206012C VA: 0x206012C
	private void UpdateProgress() { }

	// RVA: 0x206054C Offset: 0x206054C VA: 0x206054C
	private void OnBossDead(ulong bossUID) { }

	// RVA: 0x20605DC Offset: 0x20605DC VA: 0x20605DC
	private void OnBossOneLayerHPCome(int oneLayerHP) { }

	// RVA: 0x206089C Offset: 0x206089C VA: 0x206089C
	private void OnBossHPChange(UiPveBossHpChangedContext ctx) { }

	// RVA: 0x2060B9C Offset: 0x2060B9C VA: 0x2060B9C
	private void OnBossChange(UiPveTwobossHpChangedContext ctx) { }

	// RVA: 0x2060EC8 Offset: 0x2060EC8 VA: 0x2060EC8
	private void SetBossHPStaticShow() { }

	// RVA: 0x20601B0 Offset: 0x20601B0 VA: 0x20601B0
	private void UpdateBossHpProgress() { }

	// RVA: 0x2060AC4 Offset: 0x2060AC4 VA: 0x2060AC4
	private int CalcHpLayerIndex(int hp) { }

	// RVA: 0x2060FB8 Offset: 0x2060FB8 VA: 0x2060FB8
	private float GetHpProgressValue(int hp) { }

	// RVA: 0x20606B8 Offset: 0x20606B8 VA: 0x20606B8
	private void UpdateHpLayerCountAndColor(int curLayerIndex) { }

	// RVA: 0x2061040 Offset: 0x2061040 VA: 0x2061040
	private void OpenScoreBoard() { }

	// RVA: 0x2061130 Offset: 0x2061130 VA: 0x2061130
	private void OnDragonHeadDead(ulong playerID) { }

	// RVA: 0x2061208 Offset: 0x2061208 VA: 0x2061208
	private void OnDragonHeadRebornEnd(UiPveDragonheadRebornEndContext ctx) { }

	// RVA: 0x20612D4 Offset: 0x20612D4 VA: 0x20612D4
	public void .ctor() { }

	// RVA: 0x2061364 Offset: 0x2061364 VA: 0x2061364
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x206136C Offset: 0x206136C VA: 0x206136C
	public void <>iFixBaseProxy_OnDestroy() { }
}
