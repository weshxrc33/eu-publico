// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonYearMainController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 19005
{

	// Fields
	private uint m_SeasonYearId; // 0x124
	private SeasonYearDesc m_SeasonYearDesc; // 0x128
	private string m_SeasonYearTitleLabel; // 0x130
	private UIModelSeasonYear m_ModelSeasonYear; // 0x138
	private UIModelActivity m_ModelActivity; // 0x140
	private UISeasonYearMainView m_View; // 0x148
	private Dictionary<uint, Type> m_SeasonYearMainTypeDict; // 0x150
	private Dictionary<uint, Type> m_SeasonYearStartPopUpDict; // 0x158
	private Dictionary<uint, UISeasonYearMainBaseController> m_SeasonYearMainTypeCtrlDict; // 0x160
	private UISeasonYearPopUpController m_SeasonYearChangeCtrl; // 0x168
	private UISeasonYearMainBaseController m_SeasonYearMainCtrl; // 0x170
	private UISeasonYearPopMenuController m_SwitchYearCtrl; // 0x178
	private uint m_PopAnimDelayCall; // 0x180
	private uint m_SwitchAnimDelayCall; // 0x184
	private uint m_ChangeToNewYearDelayCall; // 0x188
	private bool m_IsCurSeasonYearFirstIn; // 0x18C

	// Methods

	// RVA: 0x29CCBE8 Offset: 0x29CCBE8 VA: 0x29CCBE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x29CCC94 Offset: 0x29CCC94 VA: 0x29CCC94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29CDB44 Offset: 0x29CDB44 VA: 0x29CDB44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x29CDC8C Offset: 0x29CDC8C VA: 0x29CDC8C Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x29CE264 Offset: 0x29CE264 VA: 0x29CE264 Slot: 48
	public override void BeforeSharePreview() { }

	// RVA: 0x29CE2D4 Offset: 0x29CE2D4 VA: 0x29CE2D4 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x29CE340 Offset: 0x29CE340 VA: 0x29CE340 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x29CE530 Offset: 0x29CE530 VA: 0x29CE530 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x29CD43C Offset: 0x29CD43C VA: 0x29CD43C
	private void InitSwitchYearView() { }

	// RVA: 0x29CEA5C Offset: 0x29CEA5C VA: 0x29CEA5C
	private void GenerateSwitchYearMenuData() { }

	// RVA: 0x29CEEB0 Offset: 0x29CEEB0 VA: 0x29CEEB0
	private void OnSwitchYearSelect(object data) { }

	// RVA: 0x29CE7A0 Offset: 0x29CE7A0 VA: 0x29CE7A0
	private string GetSeasonYearText(uint seasonYearId) { }

	// RVA: 0x29CF098 Offset: 0x29CF098 VA: 0x29CF098
	private void SetSeasonYearView(uint seasonYearId) { }

	// RVA: 0x29CF810 Offset: 0x29CF810 VA: 0x29CF810
	private void OnPlayMainAnim(int animType) { }

	// RVA: 0x29CFAD4 Offset: 0x29CFAD4 VA: 0x29CFAD4
	private void SwitchSeasonYearView(uint id) { }

	// RVA: 0x29CF548 Offset: 0x29CF548 VA: 0x29CF548
	private void SetSeasonYearMainView(uint seasonyearId) { }

	// RVA: 0x29CD63C Offset: 0x29CD63C VA: 0x29CD63C
	private void PlayStartAnim() { }

	// RVA: 0x29CF888 Offset: 0x29CF888 VA: 0x29CF888
	private void PlaySwitchAnim(uint seasonYearId, bool isFirstIn = false) { }

	// RVA: 0x29CF1C0 Offset: 0x29CF1C0 VA: 0x29CF1C0
	private void SetNameCDN() { }

	// RVA: 0x29CFE40 Offset: 0x29CFE40 VA: 0x29CFE40
	private void SetShareRewardView() { }

	// RVA: 0x29CFF94 Offset: 0x29CFF94 VA: 0x29CFF94
	private void OnSeasonDataBtnClick() { }

	// RVA: 0x29D0154 Offset: 0x29D0154 VA: 0x29D0154
	private void OnRuleBtnClick() { }

	// RVA: 0x29D0638 Offset: 0x29D0638 VA: 0x29D0638
	private void OnShareBtnClick() { }

	// RVA: 0x29D07D8 Offset: 0x29D07D8 VA: 0x29D07D8
	private void OnCloseBtnClick() { }

	// RVA: 0x29CDFB4 Offset: 0x29CDFB4 VA: 0x29CDFB4
	private void ShowTwentySixAvatar() { }

	// RVA: 0x29CDD2C Offset: 0x29CDD2C VA: 0x29CDD2C
	private void HideTwentySixAvatar(UiShowFullScreenPreviewContext ctx) { }

	// RVA: 0x29D0898 Offset: 0x29D0898 VA: 0x29D0898
	private void PlayMainAnim(int animType) { }

	// RVA: 0x29D09A0 Offset: 0x29D09A0 VA: 0x29D09A0
	private void SetButtonEnable() { }

	// RVA: 0x29CFCF8 Offset: 0x29CFCF8 VA: 0x29CFCF8
	private void SetButtonState(bool enable) { }

	// RVA: 0x29CFB90 Offset: 0x29CFB90 VA: 0x29CFB90
	private void SetContentActive(bool active) { }

	// RVA: 0x29D0B4C Offset: 0x29D0B4C VA: 0x29D0B4C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29D0E60 Offset: 0x29D0E60 VA: 0x29D0E60 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29D0EEC Offset: 0x29D0EEC VA: 0x29D0EEC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29D11C8 Offset: 0x29D11C8 VA: 0x29D11C8
	private void <PlaySwitchAnim>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x29D11F0 Offset: 0x29D11F0 VA: 0x29D11F0
	private void <OnShareBtnClick>b__38_0() { }

	// RVA: 0x29D13B8 Offset: 0x29D13B8 VA: 0x29D13B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29D13C0 Offset: 0x29D13C0 VA: 0x29D13C0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29D13C8 Offset: 0x29D13C8 VA: 0x29D13C8
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x29D13D0 Offset: 0x29D13D0 VA: 0x29D13D0
	public void <>iFixBaseProxy_BeforeSharePreview() { }

	// RVA: 0x29D13D8 Offset: 0x29D13D8 VA: 0x29D13D8
	public void <>iFixBaseProxy_AfterSharePreview() { }

	// RVA: 0x29D13E0 Offset: 0x29D13E0 VA: 0x29D13E0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x29D13E8 Offset: 0x29D13E8 VA: 0x29D13E8
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
