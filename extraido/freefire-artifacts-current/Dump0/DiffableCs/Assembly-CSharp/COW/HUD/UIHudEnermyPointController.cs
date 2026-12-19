// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudEnermyPointController : UIHudNameBaseController // TypeDefIndex: 32188
{

	// Fields
	protected UIHudEnermyPointView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayer; // 0x110
	private bool m_BindToWorldPosition; // 0x128
	private Vector3 m_BindWorldPosition; // 0x12C
	private bool m_KeepSpecifiedTargetWaveInScreen; // 0x138
	private int m_EndServerTime; // 0x13C
	private MarkEnemyType m_EnemyType; // 0x140
	private ECCLLOPMKFF m_CommonMarkerType; // 0x144
	private bool m_bIsShowScannerMark; // 0x148
	private float m_NormalSizeDistance; // 0x14C
	private float m_ScalePerMeter; // 0x150
	private float m_SpecifiedTargetWaveMinScale; // 0x154
	public bool IsUsing; // 0x158
	private uint m_HideDelayCall; // 0x15C
	private CommonParticleEffect m_MarkEffect; // 0x160

	// Methods

	// RVA: 0x5570758 Offset: 0x5570758 VA: 0x5570758
	public static ResourceID GetResourceID() { }

	// RVA: 0x5570804 Offset: 0x5570804 VA: 0x5570804 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55709AC Offset: 0x55709AC VA: 0x55709AC
	public void BindEnermy(HMGPJFPFGNN pID, int endServerTime, MarkEnemyType markType, bool isScannerMark = false, ECCLLOPMKFF commonMarkerType = 0, float normalSizeDistance = 0, float scalePerMeter = 0) { }

	// RVA: 0x5570E50 Offset: 0x5570E50 VA: 0x5570E50
	public void BindWorldPosition(Vector3 position, int endServerTime, MarkEnemyType markType, float normalSizeDistance = 0, float scalePerMeter = 0, bool keepInScreen = false, float minScale = 0.5) { }

	// RVA: 0x5570B24 Offset: 0x5570B24 VA: 0x5570B24
	public void RefreshMark(HMGPJFPFGNN pID, int endServerTime, MarkEnemyType markType, bool isScannerMark = false, ECCLLOPMKFF commonMarkerType = 0) { }

	// RVA: 0x5570FF0 Offset: 0x5570FF0 VA: 0x5570FF0
	public void UnBindEnermy() { }

	// RVA: 0x55711C4 Offset: 0x55711C4 VA: 0x55711C4 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x5571224 Offset: 0x5571224 VA: 0x5571224 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x55712AC Offset: 0x55712AC VA: 0x55712AC Slot: 63
	protected override bool NeedShowOutScreenAllow() { }

	// RVA: 0x557132C Offset: 0x557132C VA: 0x557132C Slot: 68
	protected override float GetScaleFactorMin() { }

	// RVA: 0x55713E0 Offset: 0x55713E0 VA: 0x55713E0 Slot: 69
	protected override float GetScaleFactorDefault() { }

	// RVA: 0x5571474 Offset: 0x5571474 VA: 0x5571474 Slot: 70
	protected override float GetScaleFactorAtZeroDistance() { }

	// RVA: 0x5571508 Offset: 0x5571508 VA: 0x5571508 Slot: 71
	protected override float GetScaleFactorDeltaChangeByMetre() { }

	// RVA: 0x5571590 Offset: 0x5571590 VA: 0x5571590 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5572190 Offset: 0x5572190 VA: 0x5572190 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55723BC Offset: 0x55723BC VA: 0x55723BC
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x5572524 Offset: 0x5572524 VA: 0x5572524 Slot: 76
	protected override bool IsVisibleWithZoneType(int zonetype) { }

	// RVA: 0x5570D90 Offset: 0x5570D90 VA: 0x5570D90
	private void PlayAnim() { }

	// RVA: 0x557113C Offset: 0x557113C VA: 0x557113C
	private void StopAnim() { }

	// RVA: 0x5572590 Offset: 0x5572590 VA: 0x5572590
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5572658 Offset: 0x5572658 VA: 0x5572658
	private void <RefreshMark>b__19_0() { }

	// RVA: 0x557265C Offset: 0x557265C VA: 0x557265C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5572664 Offset: 0x5572664 VA: 0x5572664
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x557266C Offset: 0x557266C VA: 0x557266C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x5572674 Offset: 0x5572674 VA: 0x5572674
	public bool <>iFixBaseProxy_NeedShowOutScreenAllow() { }

	// RVA: 0x557267C Offset: 0x557267C VA: 0x557267C
	public float <>iFixBaseProxy_GetScaleFactorMin() { }

	// RVA: 0x5572684 Offset: 0x5572684 VA: 0x5572684
	public float <>iFixBaseProxy_GetScaleFactorDefault() { }

	// RVA: 0x557268C Offset: 0x557268C VA: 0x557268C
	public float <>iFixBaseProxy_GetScaleFactorAtZeroDistance() { }

	// RVA: 0x5572694 Offset: 0x5572694 VA: 0x5572694
	public float <>iFixBaseProxy_GetScaleFactorDeltaChangeByMetre() { }

	// RVA: 0x557269C Offset: 0x557269C VA: 0x557269C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x55726A4 Offset: 0x55726A4 VA: 0x55726A4
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x55726AC Offset: 0x55726AC VA: 0x55726AC
	public bool <>iFixBaseProxy_IsVisibleWithZoneType(int P0) { }
}
