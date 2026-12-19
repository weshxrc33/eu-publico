// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIProfileOverviewCardInfoBaseController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23130
{

	// Fields
	private const int NORMAL_ROWS_PER_LINE = 2;
	private bool m_ShareBtnAvailable; // 0xAA
	private string m_ShareTitleKey; // 0xB0
	private UIScrollView m_RankScrollView; // 0xB8
	private UIDragScrollViewAxisLock m_DragAxisLock; // 0xC0
	protected UIButton m_ShareBtn; // 0xC8
	protected TweenAlpha m_TweenAlpha; // 0xD0
	protected TweenPosition m_TweenPosition; // 0xD8
	protected UIScrollView m_InfoScrollView; // 0xE0
	protected UITable2 m_InfoTable2; // 0xE8
	protected GameObject m_Title; // 0xF0
	protected UILabel m_TitleLabel; // 0xF8
	protected UILabel m_ShareLabel; // 0x100
	public Action onShareClick; // 0x108

	// Properties
	protected virtual bool UseBigRow { get; }
	protected virtual bool ScrollsItself { get; }

	// Methods

	// RVA: 0x3E2EDCC Offset: 0x3E2EDCC VA: 0x3E2EDCC Slot: 59
	protected virtual bool get_UseBigRow() { }

	// RVA: 0x3E2EE28 Offset: 0x3E2EE28 VA: 0x3E2EE28 Slot: 60
	protected virtual bool get_ScrollsItself() { }

	//  Slot: 61
	protected abstract void BindView();

	// RVA: 0x3E2EE84 Offset: 0x3E2EE84 VA: 0x3E2EE84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E2F2C8 Offset: 0x3E2F2C8 VA: 0x3E2F2C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E2F1C4 Offset: 0x3E2F1C4 VA: 0x3E2F1C4
	private void InitRowTemplate() { }

	// RVA: 0x3E2F33C Offset: 0x3E2F33C VA: 0x3E2F33C
	public void BindRankScrollView(UIScrollView rankScrollView) { }

	// RVA: 0x3E2F3B4 Offset: 0x3E2F3B4 VA: 0x3E2F3B4
	private void BindDragAxisLock() { }

	// RVA: 0x3E2F5A4 Offset: 0x3E2F5A4 VA: 0x3E2F5A4
	public void SetViewData(ProfileOverviewInfoData data) { }

	// RVA: 0x3E2F878 Offset: 0x3E2F878 VA: 0x3E2F878
	private void OnShareBtnClick() { }

	// RVA: 0x3E2F8F4 Offset: 0x3E2F8F4 VA: 0x3E2F8F4
	public void SetShareBtnState(bool show) { }

	// RVA: 0x3E2F9B0 Offset: 0x3E2F9B0 VA: 0x3E2F9B0
	public void SetShareLabel(string text) { }

	// RVA: 0x3E2FA94 Offset: 0x3E2FA94 VA: 0x3E2FA94
	public void SetTitleState(bool show, uint seasonId = 0) { }

	// RVA: 0x3E2F0A8 Offset: 0x3E2F0A8 VA: 0x3E2F0A8
	private void SetTitleActive(bool show) { }

	// RVA: 0x3E2FC98 Offset: 0x3E2FC98 VA: 0x3E2FC98
	public void HideTailArrow() { }

	// RVA: 0x3E2FD9C Offset: 0x3E2FD9C VA: 0x3E2FD9C
	public void SetAnimState(bool enable) { }

	// RVA: 0x3E2FE24 Offset: 0x3E2FE24 VA: 0x3E2FE24
	public void PlayAnim() { }

	// RVA: 0x3E2FEBC Offset: 0x3E2FEBC VA: 0x3E2FEBC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3E2FFA8 Offset: 0x3E2FFA8 VA: 0x3E2FFA8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3E300A0 Offset: 0x3E300A0 VA: 0x3E300A0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3E30138 Offset: 0x3E30138 VA: 0x3E30138
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E301C0 Offset: 0x3E301C0 VA: 0x3E301C0
	private UITable2.IUITable2Item <InitRowTemplate>b__21_0() { }

	// RVA: 0x3E3041C Offset: 0x3E3041C VA: 0x3E3041C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E30424 Offset: 0x3E30424 VA: 0x3E30424
	public void <>iFixBaseProxy_OnUIDestory() { }
}
