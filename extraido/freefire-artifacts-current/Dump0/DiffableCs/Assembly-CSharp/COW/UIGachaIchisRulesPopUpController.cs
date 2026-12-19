// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaIchisRulesPopUpController : UIGachaRulesPopUpController, IEasyList // TypeDefIndex: 17142
{

	// Fields
	private static readonly string ICHIS_RECORD_FILTER_ALL; // 0x0
	private UIModelIchis m_ModelIchis; // 0x170
	private int m_IchisRecordFilterTierIndex; // 0x178
	private bool m_IchisRecordOnlySelf; // 0x17C
	private UIPopMenuSmallControler m_IchisRecordPopMenuCtrl; // 0x180
	private bool m_IchisRecordInited; // 0x188
	private bool m_IchisRecordActive; // 0x189
	private uint m_IchisRecordChestId; // 0x18C
	private uint m_IchisRecordChestSubId; // 0x190
	private bool m_PersonalHistoryInited; // 0x194
	private bool m_PersonalHistoryActive; // 0x195
	private uint m_PersonalHistoryChestId; // 0x198
	private uint m_PersonalHistoryChestSubId; // 0x19C
	private int m_PersonalHistoryFilterTierIndex; // 0x1A0
	private UIPopMenuSmallControler m_PersonalHistoryPopMenuCtrl; // 0x1A8

	// Methods

	// RVA: 0x20E08F8 Offset: 0x20E08F8 VA: 0x20E08F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x20E09AC Offset: 0x20E09AC VA: 0x20E09AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20E0CB8 Offset: 0x20E0CB8 VA: 0x20E0CB8 Slot: 81
	public override void SetViewData(uint chestID) { }

	// RVA: 0x20E0DF0 Offset: 0x20E0DF0 VA: 0x20E0DF0
	public void NavigateToIchisRecord() { }

	// RVA: 0x20E0EDC Offset: 0x20E0EDC VA: 0x20E0EDC Slot: 83
	protected override void OnRulesTabSelect(UIToggleButton btn) { }

	// RVA: 0x20E0FD4 Offset: 0x20E0FD4 VA: 0x20E0FD4 Slot: 82
	protected override void SetDropRateTabActive() { }

	// RVA: 0x20E1224 Offset: 0x20E1224 VA: 0x20E1224 Slot: 84
	protected override void OnDropRateTabSelect(UIToggleButton btn) { }

	// RVA: 0x20E13BC Offset: 0x20E13BC VA: 0x20E13BC Slot: 80
	protected override void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x20E2810 Offset: 0x20E2810 VA: 0x20E2810 Slot: 85
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x20E28B8 Offset: 0x20E28B8 VA: 0x20E28B8 Slot: 86
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20E2B70 Offset: 0x20E2B70 VA: 0x20E2B70
	private UIModelIchis GetModelIchis() { }

	// RVA: 0x20E1ABC Offset: 0x20E1ABC VA: 0x20E1ABC
	private bool TryGetIchisChestKey(out uint chestId, out uint chestSubId) { }

	// RVA: 0x20E2C44 Offset: 0x20E2C44 VA: 0x20E2C44
	private bool IsIchisGuaranteedConfigured() { }

	// RVA: 0x20E10A0 Offset: 0x20E10A0 VA: 0x20E10A0
	private bool IsIchisGuaranteedEnabled() { }

	// RVA: 0x20E2CDC Offset: 0x20E2CDC VA: 0x20E2CDC
	private List<SharedGachaGoodsDesc> GetIchisGuaranteedGoods(uint chestId, uint chestSubId) { }

	// RVA: 0x20E3210 Offset: 0x20E3210 VA: 0x20E3210
	private BaseItemInfo CreateIchisBaseItemInfo(SharedGachaGoodsDesc goods) { }

	// RVA: 0x20E1138 Offset: 0x20E1138 VA: 0x20E1138
	private bool IsIchisProbabilityEnabled() { }

	// RVA: 0x20E32EC Offset: 0x20E32EC VA: 0x20E32EC
	private int GetIchisProbabilityPrecision() { }

	// RVA: 0x20E340C Offset: 0x20E340C VA: 0x20E340C
	private string GetIchisMinProbabilityText(int precision) { }

	// RVA: 0x20E34E4 Offset: 0x20E34E4 VA: 0x20E34E4
	private Decimal GetDecimalPow10(int power) { }

	// RVA: 0x20E1B68 Offset: 0x20E1B68 VA: 0x20E1B68
	private void SetIchisGuaranteedDropLabel(uint chestId, uint chestSubId) { }

	// RVA: 0x20E1E14 Offset: 0x20E1E14 VA: 0x20E1E14
	private void SetIchisGrandPrizeList(uint chestId, uint chestSubId) { }

	// RVA: 0x20E22F8 Offset: 0x20E22F8 VA: 0x20E22F8
	private List<UIGachaRulesPopUpRateItemData> GenerateIchisDropRateItemData(uint chestId, uint chestSubId) { }

	// RVA: 0x20E3628 Offset: 0x20E3628 VA: 0x20E3628
	private string FormatIchisProbabilityText(uint itemCount, ulong totalCount) { }

	// RVA: 0x20E394C Offset: 0x20E394C VA: 0x20E394C
	private void OnIchisRecordTabSelect(UIToggleButton btn) { }

	// RVA: 0x20E3E1C Offset: 0x20E3E1C VA: 0x20E3E1C
	private void OnIchisRecordToggleSelf() { }

	// RVA: 0x20E43E4 Offset: 0x20E43E4 VA: 0x20E43E4
	private void OnIchisRecordFilterSelect(object data) { }

	// RVA: 0x20E44B0 Offset: 0x20E44B0 VA: 0x20E44B0
	private void GenerateIchisRecordFilterMenuData() { }

	// RVA: 0x20E2A78 Offset: 0x20E2A78 VA: 0x20E2A78
	private void OnIchisHistoryRecordUpdated(object[] param) { }

	// RVA: 0x20E3E94 Offset: 0x20E3E94 VA: 0x20E3E94
	private void RefreshIchisRecordList() { }

	// RVA: 0x20E4904 Offset: 0x20E4904 VA: 0x20E4904
	private void OnPersonalHistoryTabSelect(UIToggleButton btn) { }

	// RVA: 0x20E53F0 Offset: 0x20E53F0 VA: 0x20E53F0
	private void OnPersonalHistoryFilterSelect(object data) { }

	// RVA: 0x20E54BC Offset: 0x20E54BC VA: 0x20E54BC
	private void GeneratePersonalHistoryFilterMenuData() { }

	// RVA: 0x20E2AF8 Offset: 0x20E2AF8 VA: 0x20E2AF8
	private void OnPersonalHistoryRecordUpdated() { }

	// RVA: 0x20E4EA8 Offset: 0x20E4EA8 VA: 0x20E4EA8
	private void RefreshPersonalHistoryList() { }

	// RVA: 0x20E5910 Offset: 0x20E5910 VA: 0x20E5910 Slot: 87
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x20E59F0 Offset: 0x20E59F0 VA: 0x20E59F0 Slot: 88
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x20E5ADC Offset: 0x20E5ADC VA: 0x20E5ADC
	public void .ctor() { }

	// RVA: 0x20E5AF0 Offset: 0x20E5AF0 VA: 0x20E5AF0
	private static void .cctor() { }

	// RVA: 0x20E5B5C Offset: 0x20E5B5C VA: 0x20E5B5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20E5B64 Offset: 0x20E5B64 VA: 0x20E5B64
	public void <>iFixBaseProxy_SetViewData(uint P0) { }

	// RVA: 0x20E5B6C Offset: 0x20E5B6C VA: 0x20E5B6C
	public void <>iFixBaseProxy_OnRulesTabSelect(UIToggleButton P0) { }

	// RVA: 0x20E5B74 Offset: 0x20E5B74 VA: 0x20E5B74
	public void <>iFixBaseProxy_SetDropRateTabActive() { }

	// RVA: 0x20E5B7C Offset: 0x20E5B7C VA: 0x20E5B7C
	public void <>iFixBaseProxy_OnDropRateTabSelect(UIToggleButton P0) { }

	// RVA: 0x20E5B84 Offset: 0x20E5B84 VA: 0x20E5B84
	public void <>iFixBaseProxy_ShowRareProbabilityTips(UiGachaProbabilityGettedContext P0) { }

	// RVA: 0x20E5B8C Offset: 0x20E5B8C VA: 0x20E5B8C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x20E5B94 Offset: 0x20E5B94 VA: 0x20E5B94
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PersonalHistoryListCallbacks : IEasyList // TypeDefIndex: 17140
{

	// Fields
	private readonly UIGachaIchisRulesPopUpController m_Owner; // 0x10

	// Methods

	// RVA: 0x20E4E74 Offset: 0x20E4E74 VA: 0x20E4E74
	public void .ctor(UIGachaIchisRulesPopUpController owner) { }

	// RVA: 0x20E5B9C Offset: 0x20E5B9C VA: 0x20E5B9C Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x20E5C84 Offset: 0x20E5C84 VA: 0x20E5C84 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17141
{

	// Fields
	public static readonly UIGachaIchisRulesPopUpController.<>c <>9; // 0x0
	public static Comparison<SharedGachaGoodsDesc> <>9__37_0; // 0x8
	public static Comparison<GachaRulesPopUpIchisRecordData> <>9__44_0; // 0x10

	// Methods

	// RVA: 0x20E5D70 Offset: 0x20E5D70 VA: 0x20E5D70
	private static void .cctor() { }

	// RVA: 0x20E5DD4 Offset: 0x20E5DD4 VA: 0x20E5DD4
	public void .ctor() { }

	// RVA: 0x20E5DDC Offset: 0x20E5DDC VA: 0x20E5DDC
	internal int <GenerateIchisDropRateItemData>b__37_0(SharedGachaGoodsDesc a, SharedGachaGoodsDesc b) { }

	// RVA: 0x20E5EA8 Offset: 0x20E5EA8 VA: 0x20E5EA8
	internal int <RefreshIchisRecordList>b__44_0(GachaRulesPopUpIchisRecordData a, GachaRulesPopUpIchisRecordData b) { }
}
