// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseHistoryItemController : UIEasyListItemController // TypeDefIndex: 15787
{

	// Fields
	private const string LOC_PROGRESS_ONGOING = "T_55_D_ADMINABUSE_PROGRESS1";
	private const string LOC_PROGRESS_FINISHED = "T_55_D_ADMINABUSE_PROGRESS2";
	private const string LOC_ALL_PLAYERS = "T_55_D_ADMINABUSE_COMMON_TEXT5";
	private const string LOC_BUFF = "T_55_D_ADMINABUSE_COMMON2";
	private const string LOC_PICKUP = "T_55_D_ADMINABUSE_COMMON3";
	private const string LOC_BOMB = "T_55_D_ADMINABUSE_COMMON4";
	private const string LOC_TIME_PERMANENT = "T_55_D_ADMINABUSE_COMMON_TEXT9";
	private UIHudAdminAbuseHistoryItemView m_View; // 0xC8
	private UILabel m_InProgressLabel; // 0xD0
	private UILabel m_FinishedLabel; // 0xD8
	private readonly List<UIStandardItemMiniController> m_RewardItems; // 0xE0
	private uint m_CountdownEndTimeMs; // 0xE8
	private float m_CountdownTick; // 0xEC
	private bool m_BuffIconApplied; // 0xF0

	// Methods

	// RVA: 0x1AD9BD4 Offset: 0x1AD9BD4 VA: 0x1AD9BD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AD9C80 Offset: 0x1AD9C80 VA: 0x1AD9C80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AD9E54 Offset: 0x1AD9E54 VA: 0x1AD9E54 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1ADA7AC Offset: 0x1ADA7AC VA: 0x1ADA7AC
	private void SetHistoryInfo(UIModelAdminAbuse.AdminAbuseHistoryLocalEntry entry) { }

	// RVA: 0x1AD9F88 Offset: 0x1AD9F88 VA: 0x1AD9F88
	private void ResetView() { }

	// RVA: 0x1ADA230 Offset: 0x1ADA230 VA: 0x1ADA230
	private void SetSkillInfo(NFEDIAJPMEF historyType) { }

	// RVA: 0x1ADB880 Offset: 0x1ADB880 VA: 0x1ADB880
	private void SetSkillTypeIcon(GAJABOPEOGC skillInfo) { }

	// RVA: 0x1ADB9EC Offset: 0x1ADB9EC VA: 0x1ADB9EC
	private bool SetBuffIcon(POJCIMBAGHL buffConfig, uint buffID) { }

	// RVA: 0x1ADA8B0 Offset: 0x1ADA8B0 VA: 0x1ADA8B0
	private void ApplyGenericIconFallback(NFEDIAJPMEF historyType) { }

	// RVA: 0x1ADB740 Offset: 0x1ADB740 VA: 0x1ADB740
	private bool SetHistoryIcon(NFEDIAJPMEF historyType) { }

	// RVA: 0x1ADA538 Offset: 0x1ADA538 VA: 0x1ADA538
	private void SetState(NFEDIAJPMEF historyType, ODACGPEKGOI state) { }

	// RVA: 0x1ADBC90 Offset: 0x1ADBC90 VA: 0x1ADBC90
	protected void Update() { }

	// RVA: 0x1ADA98C Offset: 0x1ADA98C VA: 0x1ADA98C
	private void SetAddReward(List<string> parameters) { }

	// RVA: 0x1ADADDC Offset: 0x1ADADDC VA: 0x1ADADDC
	private void SetAddBuff(ODACGPEKGOI state, List<string> parameters) { }

	// RVA: 0x1ADB1A8 Offset: 0x1ADB1A8 VA: 0x1ADB1A8
	private void SetAddPickUp(List<string> parameters) { }

	// RVA: 0x1ADC374 Offset: 0x1ADC374 VA: 0x1ADC374
	private static BaseItemInfo BuildPickupItemInfo(uint itemID) { }

	// RVA: 0x1ADB35C Offset: 0x1ADB35C VA: 0x1ADB35C
	private void SetTargetOperation(List<string> parameters) { }

	// RVA: 0x1ADC228 Offset: 0x1ADC228 VA: 0x1ADC228
	private void SetTarget(bool allPlayers, string targetPlayerName) { }

	// RVA: 0x1ADC0C0 Offset: 0x1ADC0C0 VA: 0x1ADC0C0
	private bool TryParseBool(string value, out bool result) { }

	// RVA: 0x1ADB460 Offset: 0x1ADB460 VA: 0x1ADB460
	private void SetEvent(ODACGPEKGOI state, List<string> parameters) { }

	// RVA: 0x1ADC5F4 Offset: 0x1ADC5F4 VA: 0x1ADC5F4
	private void SetEventTarget(string targetPlayerName) { }

	// RVA: 0x1ADC6D4 Offset: 0x1ADC6D4 VA: 0x1ADC6D4
	private void SetEventCountdown(ODACGPEKGOI state, int duration, uint endTimeMs) { }

	// RVA: 0x1ADBD30 Offset: 0x1ADBD30 VA: 0x1ADBD30
	private void SetCountdown() { }

	// RVA: 0x1ADC808 Offset: 0x1ADC808 VA: 0x1ADC808
	private void SetEventResult(ODACGPEKGOI state, List<string> parameters, int parameterIndex) { }

	// RVA: 0x1ADC4C0 Offset: 0x1ADC4C0 VA: 0x1ADC4C0
	private void SetRewardItem(int index, BaseItemInfo itemInfo) { }

	// RVA: 0x1ADBEBC Offset: 0x1ADBEBC VA: 0x1ADBEBC
	private UIStandardItemMiniController GetRewardItem(int index) { }

	// RVA: 0x1ADCB90 Offset: 0x1ADCB90 VA: 0x1ADCB90
	public void .ctor() { }

	// RVA: 0x1ADCC1C Offset: 0x1ADCC1C VA: 0x1ADCC1C
	public void <>iFixBaseProxy_OnUIInit() { }
}
