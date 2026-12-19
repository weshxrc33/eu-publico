// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameShopItemController : UIBaseController // TypeDefIndex: 21521
{

	// Fields
	public const float TIME_LIMIT_RED_TIME = 30;
	private UIHudInGameShopItemViewExt m_View; // 0xB0
	private HPNFKCFLLDJ m_ItemInfo; // 0xB8
	private bool m_Selected; // 0xC0

	// Properties
	public UIHudInGameShopItemViewExt view { get; }
	protected bool UseCoin { get; }

	// Methods

	// RVA: 0x3612F60 Offset: 0x3612F60 VA: 0x3612F60
	public UIHudInGameShopItemViewExt get_view() { }

	// RVA: 0x36171A4 Offset: 0x36171A4 VA: 0x36171A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3617250 Offset: 0x3617250 VA: 0x3617250 Slot: 20
	public override bool IsSuspended() { }

	// RVA: 0x361738C Offset: 0x361738C VA: 0x361738C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3617CF8 Offset: 0x3617CF8 VA: 0x3617CF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36181C0 Offset: 0x36181C0 VA: 0x36181C0
	private void Update() { }

	// RVA: 0x3612804 Offset: 0x3612804 VA: 0x3612804
	public int GetSortOrder() { }

	// RVA: 0x3618254 Offset: 0x3618254 VA: 0x3618254
	private void OnItemBtnClick() { }

	// RVA: 0x3617C50 Offset: 0x3617C50 VA: 0x3617C50
	protected bool get_UseCoin() { }

	// RVA: 0x3611AA8 Offset: 0x3611AA8 VA: 0x3611AA8
	public void SetUIData(HPNFKCFLLDJ data) { }

	// RVA: 0x36121F4 Offset: 0x36121F4 VA: 0x36121F4
	public void RefreshUIData(HPNFKCFLLDJ data) { }

	// RVA: 0x3619094 Offset: 0x3619094 VA: 0x3619094
	private void OnItemPress(GameObject go, bool pressed) { }

	// RVA: 0x3619290 Offset: 0x3619290 VA: 0x3619290
	private void OnItemClick(GameObject go) { }

	// RVA: 0x36192FC Offset: 0x36192FC VA: 0x36192FC
	private void ShowDetail(GameObject go) { }

	// RVA: 0x3619474 Offset: 0x3619474 VA: 0x3619474
	private void OnClearSelectedItem() { }

	// RVA: 0x36194F0 Offset: 0x36194F0 VA: 0x36194F0
	private void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x36183A4 Offset: 0x36183A4 VA: 0x36183A4
	private void SetSelected(bool v) { }

	// RVA: 0x3619598 Offset: 0x3619598 VA: 0x3619598
	private void OnTokenChanged(int data) { }

	// RVA: 0x3618BA4 Offset: 0x3618BA4 VA: 0x3618BA4
	private void UpdateActivityItemIconShowState() { }

	// RVA: 0x3619638 Offset: 0x3619638 VA: 0x3619638
	private void OnBagCapacityLeftChanged(int left) { }

	// RVA: 0x36196D4 Offset: 0x36196D4 VA: 0x36196D4
	private void OnGlobalAvailableNumChanged(int itemId, int availableNum) { }

	// RVA: 0x36197AC Offset: 0x36197AC VA: 0x36197AC
	private void OnRefreshShopAvaiable() { }

	// RVA: 0x3619AB8 Offset: 0x3619AB8 VA: 0x3619AB8
	private void OnPersonalBoughtCountChanged(uint itemId, uint haveBoughtCount) { }

	// RVA: 0x3619BA8 Offset: 0x3619BA8 VA: 0x3619BA8
	private void OnShopHudInited(int tokenCount, int capacityLeft) { }

	// RVA: 0x361A134 Offset: 0x361A134 VA: 0x361A134
	private void OnBattleStylePlayerLevelChange(uint data) { }

	// RVA: 0x3619CFC Offset: 0x3619CFC VA: 0x3619CFC
	private void OnBattleStyleAbilityLevelChange() { }

	// RVA: 0x36186E4 Offset: 0x36186E4 VA: 0x36186E4
	private void UpdateLimitationLabelByGlobalLimit(int available) { }

	// RVA: 0x361881C Offset: 0x361881C VA: 0x361881C
	private void UpdateLimitationLabelByPersonalLimit(int haveBoughtCount, int totalLimit) { }

	// RVA: 0x3618424 Offset: 0x3618424 VA: 0x3618424
	private void UpdateTimeLimit(int lastTime) { }

	// RVA: 0x361A19C Offset: 0x361A19C VA: 0x361A19C
	private void TimeLimitEnd() { }

	// RVA: 0x361A210 Offset: 0x361A210 VA: 0x361A210
	private void OnPOIMissionStateChanged(uint poimissionId) { }

	[IDTag(0)]
	// RVA: 0x361A278 Offset: 0x361A278 VA: 0x361A278
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventStartContext data) { }

	[IDTag(1)]
	// RVA: 0x361A2E0 Offset: 0x361A2E0 VA: 0x361A2E0
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x3618934 Offset: 0x3618934 VA: 0x3618934
	private void CheckMissionCardState() { }

	// RVA: 0x361A348 Offset: 0x361A348 VA: 0x361A348
	private void OnRefreshNewTag(uint itemID) { }

	// RVA: 0x361A3DC Offset: 0x361A3DC VA: 0x361A3DC
	public void .ctor() { }

	// RVA: 0x361A464 Offset: 0x361A464 VA: 0x361A464
	public bool <>iFixBaseProxy_IsSuspended() { }

	// RVA: 0x361A46C Offset: 0x361A46C VA: 0x361A46C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x361A474 Offset: 0x361A474 VA: 0x361A474
	public void <>iFixBaseProxy_OnUIDestory() { }
}
