// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayTargetEventController : UIHudAdminAbuseGamePlaySubPanelBase, IUIModelDataChangeObserver // TypeDefIndex: 15772
{

	// Fields
	private const string LOC_TIME_MINUTES = "T_55_D_ADMINABUSE_COMMON_TEXT2";
	private const string LOC_TIME_PERMANENT = "T_55_D_ADMINABUSE_COMMON_TEXT9";
	private const string FALLBACK_WANTED_LAST_TIME = "300;600;0";
	private const string WANTED_LAST_TIME_CONFIG_KEY = "WantedLastTime";
	private const string COMMON_ENEMY_LAST_TIME_CONFIG_KEY = "CommonEnemyLastTime";
	private const int MaxRewardCount = 2;
	private const string SaveFailedTipKey = "T_56_D_ADMINABUSE_TIP29";
	private UIHudAdminAbuseGamePlayTargetEventView m_View; // 0xB0
	private UIPopMenuSmallControler m_POISelectCtrl; // 0xB8
	private List<JFABLAPKOBD> m_POISelectDataList; // 0xC0
	private List<IACLGAEILIF> m_PlaceNameDataList; // 0xC8
	private readonly List<int> m_EventLastTimes; // 0xD0
	private UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType m_CurrentEventType; // 0xD8
	private int m_SelectedDurationSec; // 0xDC
	private byte m_SelectedTimeIndex; // 0xE0
	private KCJACPDJNPE m_PlayerTargetSelect; // 0xE4
	private HMGPJFPFGNN m_ChasePlayerID; // 0xE8
	private readonly List<GEEPPNFKBFO> m_SelectedRewards; // 0x100
	private readonly List<UIHudAdminAbuseGamePlayTargetEventController.RewardItemDisplay> m_RewardItems; // 0x108
	private UIHudAdminAbuseGamePlayTargetEventController.EAdminAbuseAppearStyle m_AppearStyle; // 0x110
	private object m_AppearParam; // 0x118
	private HMGPJFPFGNN m_SelectedAppearPlayerID; // 0x120
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionCtrl; // 0x138
	private UIHudAdminAbuseGamePlayRewardSelectionController m_RewardSelectionCtrl; // 0x140
	private NJNJIKMMBGK m_EditingPreset; // 0x148

	// Properties
	public UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType CurrentEventType { get; }
	public int SelectedDurationSec { get; }
	public KCJACPDJNPE PlayerTargetSelect { get; }
	public HMGPJFPFGNN ChasePlayerID { get; }

	// Methods

	// RVA: 0x1AB0C44 Offset: 0x1AB0C44 VA: 0x1AB0C44
	public UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType get_CurrentEventType() { }

	// RVA: 0x1AB0C9C Offset: 0x1AB0C9C VA: 0x1AB0C9C
	public int get_SelectedDurationSec() { }

	// RVA: 0x1AB0CF4 Offset: 0x1AB0CF4 VA: 0x1AB0CF4
	public KCJACPDJNPE get_PlayerTargetSelect() { }

	// RVA: 0x1AB0D4C Offset: 0x1AB0D4C VA: 0x1AB0D4C
	public HMGPJFPFGNN get_ChasePlayerID() { }

	// RVA: 0x1AB0DB8 Offset: 0x1AB0DB8 VA: 0x1AB0DB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AB0E64 Offset: 0x1AB0E64 VA: 0x1AB0E64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AB202C Offset: 0x1AB202C VA: 0x1AB202C Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1AB2BFC Offset: 0x1AB2BFC VA: 0x1AB2BFC Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1AB2E80 Offset: 0x1AB2E80 VA: 0x1AB2E80 Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AB2F10 Offset: 0x1AB2F10 VA: 0x1AB2F10 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AB20C0 Offset: 0x1AB20C0 VA: 0x1AB20C0
	private void RefreshFeatureTabs() { }

	// RVA: 0x1AB30E8 Offset: 0x1AB30E8 VA: 0x1AB30E8
	private void OnTargetEventSelect(UIToggleButton selectButton) { }

	// RVA: 0x1AB337C Offset: 0x1AB337C VA: 0x1AB337C
	private void OnTimeSelect(UIToggleButton selectButton) { }

	// RVA: 0x1AB3734 Offset: 0x1AB3734 VA: 0x1AB3734 Slot: 58
	public override bool OnConfirmExecute() { }

	// RVA: 0x1AB41FC Offset: 0x1AB41FC VA: 0x1AB41FC Slot: 59
	public override bool OnSaveAsPreset() { }

	// RVA: 0x1AB4388 Offset: 0x1AB4388 VA: 0x1AB4388
	private bool SaveKillEvent() { }

	// RVA: 0x1AB43E8 Offset: 0x1AB43E8 VA: 0x1AB43E8
	private bool SaveCommonEnemyEvent() { }

	// RVA: 0x1AB4448 Offset: 0x1AB4448 VA: 0x1AB4448
	private bool SaveEventPreset(IGODHBIMNNH skillType, KCJACPDJNPE targetSelect) { }

	// RVA: 0x1AB4844 Offset: 0x1AB4844 VA: 0x1AB4844
	public bool ApplySavedPreset(NJNJIKMMBGK preset) { }

	// RVA: 0x1AB4FF4 Offset: 0x1AB4FF4 VA: 0x1AB4FF4
	private bool ValidateConfirmConditions() { }

	// RVA: 0x1AB3D8C Offset: 0x1AB3D8C VA: 0x1AB3D8C
	private bool ConfirmCommonEnemyEvent() { }

	// RVA: 0x1AB55BC Offset: 0x1AB55BC VA: 0x1AB55BC
	private void OnPlayerTargetSelect(UIToggleButton selectButton) { }

	// RVA: 0x1AB5AD8 Offset: 0x1AB5AD8 VA: 0x1AB5AD8
	private void ScrollTargetIntoView(Transform target) { }

	// RVA: 0x1AB5C20 Offset: 0x1AB5C20 VA: 0x1AB5C20
	private void OnAppearPOIBtnClick() { }

	// RVA: 0x1AB5D10 Offset: 0x1AB5D10 VA: 0x1AB5D10
	private void OnAppearPlayerBtnClick() { }

	// RVA: 0x1AB5F1C Offset: 0x1AB5F1C VA: 0x1AB5F1C
	private void OnPOISelectBtnClick() { }

	// RVA: 0x1AB6178 Offset: 0x1AB6178 VA: 0x1AB6178
	private void OnHotzoneSelected(uint hotzoneID) { }

	// RVA: 0x1AB62FC Offset: 0x1AB62FC VA: 0x1AB62FC
	private void OnPlayerSelectBtnClick() { }

	// RVA: 0x1AB54D4 Offset: 0x1AB54D4 VA: 0x1AB54D4
	private void ShowAppearPlayerSelection() { }

	// RVA: 0x1AB668C Offset: 0x1AB668C VA: 0x1AB668C
	private void OnAppearRandomBtnClick() { }

	// RVA: 0x1AB6780 Offset: 0x1AB6780 VA: 0x1AB6780
	private void GeneratePOISelectData() { }

	// RVA: 0x1AB19E0 Offset: 0x1AB19E0 VA: 0x1AB19E0
	private List<JFABLAPKOBD> GetPOISelectDataList() { }

	// RVA: 0x1AB1A7C Offset: 0x1AB1A7C VA: 0x1AB1A7C
	private List<IACLGAEILIF> GetPlaceNameDataList() { }

	// RVA: 0x1AB1C2C Offset: 0x1AB1C2C VA: 0x1AB1C2C
	private IACLGAEILIF GetPlaceNameData(uint hotzoneID) { }

	// RVA: 0x1AB6BAC Offset: 0x1AB6BAC VA: 0x1AB6BAC
	private void OnPOISelect(object data) { }

	// RVA: 0x1AB2F70 Offset: 0x1AB2F70 VA: 0x1AB2F70
	private void ClearEventSelection() { }

	// RVA: 0x1AB6C14 Offset: 0x1AB6C14 VA: 0x1AB6C14
	private void EnsureDefaultTimeSelected() { }

	// RVA: 0x1AB6F6C Offset: 0x1AB6F6C VA: 0x1AB6F6C
	private uint GetRandomPlayerID() { }

	// RVA: 0x1AB57D8 Offset: 0x1AB57D8 VA: 0x1AB57D8
	private void PickRandomChasePlayer() { }

	// RVA: 0x1AB7200 Offset: 0x1AB7200 VA: 0x1AB7200
	private void ShowTargetSelection() { }

	// RVA: 0x1AB6354 Offset: 0x1AB6354 VA: 0x1AB6354
	private void ShowPlayerSelection(Action<TargetSelectionPlayerData> onConfirm, HMGPJFPFGNN preselectPlayerID, bool excludeKnockDown = false) { }

	// RVA: 0x1AB2C98 Offset: 0x1AB2C98 VA: 0x1AB2C98
	private void HideTargetSelection() { }

	// RVA: 0x1AB514C Offset: 0x1AB514C VA: 0x1AB514C
	private void OnRewardEditBtnClick() { }

	// RVA: 0x1AB72E8 Offset: 0x1AB72E8 VA: 0x1AB72E8
	private void OnBountryTargetButtonClick() { }

	// RVA: 0x1AB59D0 Offset: 0x1AB59D0 VA: 0x1AB59D0
	private void ShowBountryTargetPlayer(string playerName) { }

	// RVA: 0x1AB1910 Offset: 0x1AB1910 VA: 0x1AB1910
	private void HideBountryTargetPlayer() { }

	// RVA: 0x1AB2D8C Offset: 0x1AB2D8C VA: 0x1AB2D8C
	private void HideRewardSelection() { }

	// RVA: 0x1AB7340 Offset: 0x1AB7340 VA: 0x1AB7340
	private void OnRewardSelectionConfirmed(List<int> selectedIndexes) { }

	// RVA: 0x1AB2280 Offset: 0x1AB2280 VA: 0x1AB2280
	private void RefreshSelectedRewards() { }

	// RVA: 0x1AB4CF8 Offset: 0x1AB4CF8 VA: 0x1AB4CF8
	private void RenderSelectedRewards() { }

	// RVA: 0x1AB7778 Offset: 0x1AB7778 VA: 0x1AB7778
	private UIHudAdminAbuseGamePlayTargetEventController.RewardItemDisplay GetOrCreateRewardItem(int index) { }

	// RVA: 0x1AB8080 Offset: 0x1AB8080 VA: 0x1AB8080
	private void OnRewardDeleted(GEEPPNFKBFO config) { }

	// RVA: 0x1AB466C Offset: 0x1AB466C VA: 0x1AB466C
	private List<uint> GetSelectedRewardIDs() { }

	// RVA: 0x1AB7690 Offset: 0x1AB7690 VA: 0x1AB7690
	private bool ContainsReward(uint rewardID) { }

	// RVA: 0x1AB7F98 Offset: 0x1AB7F98 VA: 0x1AB7F98
	private static BaseItemInfo CreateItemInfo(GEEPPNFKBFO config) { }

	// RVA: 0x1AB81B4 Offset: 0x1AB81B4 VA: 0x1AB81B4
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1AB83F4 Offset: 0x1AB83F4 VA: 0x1AB83F4
	private void OnAppearPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1AB3824 Offset: 0x1AB3824 VA: 0x1AB3824
	private bool ConfirmKillEvent() { }

	// RVA: 0x1AB1D44 Offset: 0x1AB1D44 VA: 0x1AB1D44
	private void RefreshTargetEventContainers(UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType eventType) { }

	// RVA: 0x1AB2468 Offset: 0x1AB2468 VA: 0x1AB2468
	private void RefreshEventTimeGroup() { }

	// RVA: 0x1AB8530 Offset: 0x1AB8530 VA: 0x1AB8530
	private void ParseEventLastTimes(string configKey) { }

	// RVA: 0x1AB862C Offset: 0x1AB862C VA: 0x1AB862C
	private static void ParseEventLastTimeString(string raw, List<int> result) { }

	// RVA: 0x1AB87B0 Offset: 0x1AB87B0 VA: 0x1AB87B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AB8970 Offset: 0x1AB8970 VA: 0x1AB8970
	private bool <OnUIInit>b__37_0(JFABLAPKOBD data) { }

	// RVA: 0x1AB89A8 Offset: 0x1AB89A8 VA: 0x1AB89A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AB89B0 Offset: 0x1AB89B0 VA: 0x1AB89B0
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1AB8A04 Offset: 0x1AB8A04 VA: 0x1AB8A04
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1AB8A58 Offset: 0x1AB8A58 VA: 0x1AB8A58
	public bool <>iFixBaseProxy_OnConfirmExecute() { }

	// RVA: 0x1AB8AAC Offset: 0x1AB8AAC VA: 0x1AB8AAC
	public bool <>iFixBaseProxy_OnSaveAsPreset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAdminAbuseAppearStyle // TypeDefIndex: 15765
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayTargetEventController.EAdminAbuseAppearStyle None = 0;
	public const UIHudAdminAbuseGamePlayTargetEventController.EAdminAbuseAppearStyle POI = 1;
	public const UIHudAdminAbuseGamePlayTargetEventController.EAdminAbuseAppearStyle Player = 2;
	public const UIHudAdminAbuseGamePlayTargetEventController.EAdminAbuseAppearStyle Random = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETargetEventType // TypeDefIndex: 15766
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType None = 0;
	public const UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType KillEvent = 1;
	public const UIHudAdminAbuseGamePlayTargetEventController.ETargetEventType CommonEnemyEvent = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardItemDisplay // TypeDefIndex: 15767
{

	// Fields
	public GameObject Root; // 0x10
	public UIStandardItemMiniController ItemController; // 0x18
	public UIButton DeleteButton; // 0x20
	public GEEPPNFKBFO Config; // 0x28

	// Methods

	// RVA: 0x1ACEF8C Offset: 0x1ACEF8C VA: 0x1ACEF8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15768
{

	// Fields
	public static readonly UIHudAdminAbuseGamePlayTargetEventController.<>c <>9; // 0x0
	public static Converter<uint, string> <>9__89_0; // 0x8

	// Methods

	// RVA: 0x1ACEF94 Offset: 0x1ACEF94 VA: 0x1ACEF94
	private static void .cctor() { }

	// RVA: 0x1ACEFF8 Offset: 0x1ACEFF8 VA: 0x1ACEFF8
	public void .ctor() { }

	// RVA: 0x1ACF000 Offset: 0x1ACF000 VA: 0x1ACF000
	internal string <ConfirmKillEvent>b__89_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 15769
{

	// Fields
	public UIHudAdminAbuseGamePlayTargetEventController <>4__this; // 0x10
	public NJNJIKMMBGK editingPreset; // 0x18

	// Methods

	// RVA: 0x1ACF028 Offset: 0x1ACF028 VA: 0x1ACF028
	public void .ctor() { }

	// RVA: 0x1ACF030 Offset: 0x1ACF030 VA: 0x1ACF030
	internal void <SaveEventPreset>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 15770
{

	// Fields
	public uint hotzoneID; // 0x10

	// Methods

	// RVA: 0x1ACF068 Offset: 0x1ACF068 VA: 0x1ACF068
	public void .ctor() { }

	// RVA: 0x1ACF070 Offset: 0x1ACF070 VA: 0x1ACF070
	internal bool <GetPlaceNameData>b__0(IACLGAEILIF data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 15771
{

	// Fields
	public UIHudAdminAbuseGamePlayTargetEventController <>4__this; // 0x10
	public UIHudAdminAbuseGamePlayTargetEventController.RewardItemDisplay item; // 0x18

	// Methods

	// RVA: 0x1ACF094 Offset: 0x1ACF094 VA: 0x1ACF094
	public void .ctor() { }

	// RVA: 0x1ACF09C Offset: 0x1ACF09C VA: 0x1ACF09C
	internal void <GetOrCreateRewardItem>b__0() { }
}
