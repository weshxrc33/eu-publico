// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearHeroicPointController : UIBaseController // TypeDefIndex: 19002
{

	// Fields
	protected UISeasonYearHeroicPointView m_View; // 0xB0
	protected SeasonState m_SeasonState; // 0xB8
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIModelSeasonYear m_ModelSeasonYear; // 0xD0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xD8
	private uint m_CurBRRankId; // 0xE0
	private uint m_CurCSRankId; // 0xE4
	private ResourceID m_LightUpIconRes; // 0xE8
	private ResourceID m_UnLightUpIconRes; // 0xEC
	protected ResourceID m_BeforeRankLightUpIconRes; // 0xF0
	protected ResourceID m_LightUpIconSoundRes; // 0xF4
	private bool m_IsReachMaster; // 0xF8
	protected bool m_IsCurSeasonId; // 0xF9
	private string m_TipsTitle; // 0x100
	private string m_TipsTime; // 0x108
	private string m_TipsKey; // 0x110
	private Animation m_LightUpAnim; // 0x118
	private float m_LightUpRankScale; // 0x120
	private float m_BeforeRankLightUpRankScale; // 0x124
	private Vector3 m_DefaultLightUpRankScale; // 0x128
	private Vector3 m_DefaultBeforeRankLightUpRankScale; // 0x134
	protected string m_UnLightUpBRIconName; // 0x140
	protected string m_UnLightUpCSIconName; // 0x148
	protected string m_InProgressBRIconName; // 0x150
	protected string m_InProgressCSIconName; // 0x158
	protected string m_UnOpenBRIconName; // 0x160
	protected string m_UnOpenCSIconName; // 0x168
	private uint m_LightUpAnimDelayCall; // 0x170
	public bool IsReachHeroic; // 0x174
	private UICSPeakTournamentRankIconController m_CSPeakTRankIconController; // 0x178
	protected SeasonYearRankType m_RankType; // 0x180
	protected uint m_SeasonId; // 0x184

	// Methods

	// RVA: 0x29C8974 Offset: 0x29C8974 VA: 0x29C8974
	public static ResourceID GetResourceID() { }

	// RVA: 0x29C8A20 Offset: 0x29C8A20 VA: 0x29C8A20 Slot: 56
	protected virtual uint GetSeasonYearId() { }

	// RVA: 0x29C8A80 Offset: 0x29C8A80 VA: 0x29C8A80 Slot: 57
	protected virtual bool NeedUnLightUpIconPixelPerfect() { }

	// RVA: 0x29C8AE0 Offset: 0x29C8AE0 VA: 0x29C8AE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29C8FF0 Offset: 0x29C8FF0 VA: 0x29C8FF0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29C90B8 Offset: 0x29C90B8 VA: 0x29C90B8 Slot: 58
	protected virtual void InitSeasonYearIconNames() { }

	// RVA: 0x29C92C4 Offset: 0x29C92C4 VA: 0x29C92C4 Slot: 59
	protected virtual PeakRankData GetHistoryPeakRankData(JAOINJHFCPM rankType = 2, PlayerHistorySeasonRankInfo rankInfo) { }

	// RVA: 0x29C939C Offset: 0x29C939C VA: 0x29C939C Slot: 60
	protected virtual void SetSeasonYearLabelStyle(uint seasonId) { }

	// RVA: 0x29C95A0 Offset: 0x29C95A0 VA: 0x29C95A0
	public void SetPointView(SeasonYearRankType rankType, uint seasonId, uint index) { }

	// RVA: 0x29CA0C8 Offset: 0x29CA0C8 VA: 0x29CA0C8 Slot: 61
	protected virtual void OnPointViewReady() { }

	// RVA: 0x29CA124 Offset: 0x29CA124 VA: 0x29CA124 Slot: 62
	protected virtual void OnRankRevealFinished() { }

	// RVA: 0x29CA180 Offset: 0x29CA180 VA: 0x29CA180 Slot: 63
	protected virtual Transform GetTipsTrans() { }

	// RVA: 0x29CA1E8 Offset: 0x29CA1E8 VA: 0x29CA1E8 Slot: 64
	protected virtual void SetSeasonStateBySeasonId(SeasonYearRankType rankType, uint seasonId, uint index) { }

	// RVA: 0x29CAC48 Offset: 0x29CAC48 VA: 0x29CAC48
	private void SetBeforeRankRes(SeasonYearRankType rankType, bool isReachMaster) { }

	// RVA: 0x29C976C Offset: 0x29C976C VA: 0x29C976C
	private void SetLightUpView() { }

	// RVA: 0x29C99E4 Offset: 0x29C99E4 VA: 0x29C99E4
	private void SetUnLightUpView(SeasonYearRankType rankType) { }

	// RVA: 0x29C9D88 Offset: 0x29C9D88 VA: 0x29C9D88
	private void SetInProgressView(SeasonYearRankType rankType) { }

	// RVA: 0x29CB464 Offset: 0x29CB464 VA: 0x29CB464
	private void SetLightUpIcon() { }

	// RVA: 0x29C9F28 Offset: 0x29C9F28 VA: 0x29C9F28
	private void SetUnOpenView(SeasonYearRankType rankType) { }

	// RVA: 0x29CB56C Offset: 0x29CB56C VA: 0x29CB56C
	private void OnShowMoreBtnClick() { }

	// RVA: 0x29CB7E4 Offset: 0x29CB7E4 VA: 0x29CB7E4
	private void DelayShowPointUIFX() { }

	// RVA: 0x29CBA6C Offset: 0x29CBA6C VA: 0x29CBA6C
	private void SetCSPeakView() { }

	// RVA: 0x29CBE34 Offset: 0x29CBE34 VA: 0x29CBE34
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29CC050 Offset: 0x29CC050 VA: 0x29CC050
	private void <DelayShowPointUIFX>b__53_0() { }

	// RVA: 0x29CC0F4 Offset: 0x29CC0F4 VA: 0x29CC0F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29CC0FC Offset: 0x29CC0FC VA: 0x29CC0FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
