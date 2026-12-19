// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSShopEntryController : UIBaseController // TypeDefIndex: 16280
{

	// Fields
	private UIHudCSShopEntryView m_View; // 0xB0
	private BNIFGNGDPKL m_ShopFlow; // 0xB8
	private ALGPHNCLEDL m_MatchPhase; // 0xBC
	private int m_CurRound; // 0xC0
	private int m_MaxRound; // 0xC4
	private MMEEJCMLFJD m_TakeTurnsShopState; // 0xC8
	public const uint VISIBILITY_STATE_GetOnVehicle = 268435456;
	private bool m_NeedUpdate; // 0xD0
	private float m_HideTime; // 0xD4
	private UITimeLabelHelper m_TimeHelper; // 0xD8

	// Methods

	// RVA: 0x1CF7B90 Offset: 0x1CF7B90 VA: 0x1CF7B90
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CF7C34 Offset: 0x1CF7C34 VA: 0x1CF7C34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CF8244 Offset: 0x1CF8244 VA: 0x1CF8244
	private void InitIsNewUI() { }

	// RVA: 0x1CF8374 Offset: 0x1CF8374 VA: 0x1CF8374
	private void OnGetOnVehicleShow(bool show) { }

	// RVA: 0x1CF83E0 Offset: 0x1CF83E0 VA: 0x1CF83E0
	private void OnGetOverrideMatchSetting() { }

	// RVA: 0x1CF84B4 Offset: 0x1CF84B4 VA: 0x1CF84B4
	private void OnShowCSGuideStoreBtn(int value) { }

	// RVA: 0x1CF85A8 Offset: 0x1CF85A8 VA: 0x1CF85A8
	private void OnShowCSVestGuideShopEntry(uint data) { }

	// RVA: 0x1CF8738 Offset: 0x1CF8738 VA: 0x1CF8738
	private void OnConflictShow(bool value) { }

	// RVA: 0x1CF87A0 Offset: 0x1CF87A0 VA: 0x1CF87A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CF8808 Offset: 0x1CF8808 VA: 0x1CF8808 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1CF888C Offset: 0x1CF888C VA: 0x1CF888C
	private void Update() { }

	// RVA: 0x1CF8BA4 Offset: 0x1CF8BA4 VA: 0x1CF8BA4
	private void OnShopBtnClick() { }

	// RVA: 0x1CF9054 Offset: 0x1CF9054 VA: 0x1CF9054
	public UIButton GetTutorialBtn() { }

	// RVA: 0x1CF9114 Offset: 0x1CF9114 VA: 0x1CF9114
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x1CF91D4 Offset: 0x1CF91D4 VA: 0x1CF91D4
	private void UpdateShopState(UiHudShowCsshopContext data) { }

	// RVA: 0x1CF92A0 Offset: 0x1CF92A0 VA: 0x1CF92A0
	public void SetCountdownTime(float secs) { }

	// RVA: 0x1CF88FC Offset: 0x1CF88FC VA: 0x1CF88FC
	private void UpdateVisibleState() { }

	// RVA: 0x1CF8140 Offset: 0x1CF8140 VA: 0x1CF8140
	private void DispatchVisibleEvent(bool value) { }

	// RVA: 0x1CF94C0 Offset: 0x1CF94C0 VA: 0x1CF94C0
	public void .ctor() { }

	// RVA: 0x1CF9548 Offset: 0x1CF9548 VA: 0x1CF9548
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CF9550 Offset: 0x1CF9550 VA: 0x1CF9550
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1CF9558 Offset: 0x1CF9558 VA: 0x1CF9558
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
