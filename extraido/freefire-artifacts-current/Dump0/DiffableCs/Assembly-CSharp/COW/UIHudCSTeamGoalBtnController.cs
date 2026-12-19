// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSTeamGoalBtnController : UIBaseController // TypeDefIndex: 16287
{

	// Fields
	private UIHudCSTeamGoalBtnView m_View; // 0xB0
	private CEPHHKLOMAI m_LastPhase; // 0xB8
	private uint m_PointId; // 0xBC
	private GKECLCBKHEJ m_Type; // 0xC0
	private uint m_SubType; // 0xC4
	private uint m_DelayCallHidePathID; // 0xC8
	private uint m_DelayCallClearTeamGoalSelectItemID; // 0xCC
	private bool m_CanClickItem; // 0xD0
	private bool m_GoContianerCanShow; // 0xD1
	private const string m_GoContainerOpenAnimation = "UIFX_UIHudCSTeamGoalBtn_Open";
	private const string m_GoContainerCloseAnimation = "UIFX_UIHudCSTeamGoalBtn_Close";
	private float m_GoContainerCloseAnimationLength; // 0xD4
	private uint m_DelayCallGoContainerHideID; // 0xD8
	private Dictionary<int, UIHudCSTeamGoalBtnItem> m_CSTeamGoalBtnItemDict; // 0xE0

	// Methods

	// RVA: 0x1D00DBC Offset: 0x1D00DBC VA: 0x1D00DBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D00E60 Offset: 0x1D00E60 VA: 0x1D00E60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D01304 Offset: 0x1D01304 VA: 0x1D01304 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D0149C Offset: 0x1D0149C VA: 0x1D0149C
	private void OnTeamGoalBtnClick() { }

	// RVA: 0x1D0159C Offset: 0x1D0159C VA: 0x1D0159C
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D01D38 Offset: 0x1D01D38 VA: 0x1D01D38
	private void OnRefreshTeamGoalGoContainer(bool isShow) { }

	// RVA: 0x1D02060 Offset: 0x1D02060 VA: 0x1D02060
	public void BindTeamGoalTarget(uint id, string hintTxt, GKECLCBKHEJ type, uint subType) { }

	// RVA: 0x1D022F8 Offset: 0x1D022F8 VA: 0x1D022F8
	public void ResetTeamGoalBtnCtrl() { }

	// RVA: 0x1D02408 Offset: 0x1D02408 VA: 0x1D02408
	public void TryShowTeamGoalSelectItem(uint id, int playerIndex, bool showSelectUIFX = false) { }

	// RVA: 0x1D02E08 Offset: 0x1D02E08 VA: 0x1D02E08
	public void TryHideTeamGoalSelectItem(uint id, int playerIndex) { }

	// RVA: 0x1D019D4 Offset: 0x1D019D4 VA: 0x1D019D4
	private void ClearTeamGoalSelectItem() { }

	// RVA: 0x1D018C8 Offset: 0x1D018C8 VA: 0x1D018C8
	private void RecyclePath() { }

	// RVA: 0x1D01368 Offset: 0x1D01368 VA: 0x1D01368
	private void CancelDelay() { }

	// RVA: 0x1D02FDC Offset: 0x1D02FDC VA: 0x1D02FDC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D0309C Offset: 0x1D0309C VA: 0x1D0309C
	private void <OnRefreshTeamGoalGoContainer>b__19_0() { }

	// RVA: 0x1D030D4 Offset: 0x1D030D4 VA: 0x1D030D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D030DC Offset: 0x1D030DC VA: 0x1D030DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
