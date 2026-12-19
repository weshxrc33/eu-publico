// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudFlagBattleHypeProcessBarController : UIBaseController // TypeDefIndex: 21377
{

	// Fields
	protected UIHudFlagBattleHypeProcessBarView m_View; // 0xB0
	private List<UIFlagBattleChooseItemController> m_CacheChooseItems; // 0xB8
	private EOLIEELIPFN m_Game; // 0xC0
	private ushort m_CurrentHypeValue; // 0xC8
	private ushort m_LastHypeValue; // 0xCA
	private ushort m_MaxHypeValue; // 0xCC
	protected ushort m_CurrentHypeLevel; // 0xCE
	private ushort m_MaxHypeLevel; // 0xD0
	private float m_HypeChangeProcess; // 0xD4
	private const int m_SliderChangeSpeed = 3;
	private const float m_HypeValueChangedPassedTime = 2;
	private bool m_HypeValueHadChanged; // 0xD8
	private float m_Timer; // 0xDC
	private const float m_hypeValPerLevel = 1000;
	private bool m_HasInitSelectItemCnt; // 0xE0
	private bool m_IsPress; // 0xE1
	private bool m_IsShowDetail; // 0xE2
	private Color m_DefaultFullColor; // 0xE4
	private ResourceID m_DefaultSliderFullEffect; // 0xF4
	private ResourceID m_DefaultLevelupAudioEffect; // 0xF8
	private ResourceID m_LevelMaxAudioEffect; // 0xFC
	private Dictionary<uint, UIHudFlagBattleHypeProcessBarController.FlagBattleSlider> m_SlidersInfo; // 0x100
	private UISprite m_TargetSlider; // 0x108
	private UICamera m_UICamera; // 0x110
	private Camera m_Camera; // 0x118
	private float m_HitDist; // 0x120
	private const string CONDITION1NAME = "BtnFire";
	private const string CONDITION2NAME = "InventoryEntryContent";
	private bool m_IsTriggerBtnClick; // 0x124
	private float m_LeftScreenWidth; // 0x128
	private Vector3 LevelUpBtnOrginalPos; // 0x12C
	private Vector3 LevelUpBtnFourPos; // 0x138
	private List<UILabel> m_CacheDescInfos; // 0x148
	private bool m_IgnoreFirstIfReconnect; // 0x150

	// Properties
	protected bool IsShowDetail { get; set; }
	protected Dictionary<uint, UIHudFlagBattleHypeProcessBarController.FlagBattleSlider> SlidersInfo { get; }
	public bool HadHypeValueChanged { get; set; }

	// Methods

	// RVA: 0x350DF3C Offset: 0x350DF3C VA: 0x350DF3C
	protected bool get_IsShowDetail() { }

	// RVA: 0x350DF9C Offset: 0x350DF9C VA: 0x350DF9C
	protected void set_IsShowDetail(bool value) { }

	// RVA: 0x350E004 Offset: 0x350E004 VA: 0x350E004
	protected Dictionary<uint, UIHudFlagBattleHypeProcessBarController.FlagBattleSlider> get_SlidersInfo() { }

	// RVA: 0x350E064 Offset: 0x350E064 VA: 0x350E064
	public static ResourceID GetResourceID() { }

	// RVA: 0x350E110 Offset: 0x350E110 VA: 0x350E110 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x350ED94 Offset: 0x350ED94 VA: 0x350ED94 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x350F23C Offset: 0x350F23C VA: 0x350F23C
	public bool get_HadHypeValueChanged() { }

	// RVA: 0x350F29C Offset: 0x350F29C VA: 0x350F29C
	public void set_HadHypeValueChanged(bool value) { }

	// RVA: 0x350F360 Offset: 0x350F360 VA: 0x350F360
	protected void Update() { }

	// RVA: 0x350F470 Offset: 0x350F470 VA: 0x350F470
	private void UpdateProcess() { }

	// RVA: 0x350F5A0 Offset: 0x350F5A0 VA: 0x350F5A0
	private void UpdateTouchInfo() { }

	// RVA: 0x350F618 Offset: 0x350F618 VA: 0x350F618
	private void UpdateLongPressInfo() { }

	// RVA: 0x350FB0C Offset: 0x350FB0C VA: 0x350FB0C
	private bool CheckPCTouch(Vector3 pos) { }

	// RVA: 0x350F820 Offset: 0x350F820 VA: 0x350F820
	private bool CheckMobileTouch() { }

	// RVA: 0x350FBA4 Offset: 0x350FBA4 VA: 0x350FBA4
	private bool CheckPos(Vector2 pos) { }

	// RVA: 0x350F928 Offset: 0x350F928 VA: 0x350F928
	private void OnMeetTouchCondition() { }

	// RVA: 0x350FEB4 Offset: 0x350FEB4 VA: 0x350FEB4
	private void UpdateTargetSlider() { }

	// RVA: 0x351016C Offset: 0x351016C VA: 0x351016C
	private void InitSelectItem(int cnt) { }

	// RVA: 0x350EB60 Offset: 0x350EB60 VA: 0x350EB60
	private void InitSlider() { }

	// RVA: 0x35103BC Offset: 0x35103BC VA: 0x35103BC
	private void OnHudCustomizeSettingChanged() { }

	// RVA: 0x35104CC Offset: 0x35104CC VA: 0x35104CC
	private void OnPlayerFourSymbolsSelectAttribute(UiFoursymbolsPlayerSelectAttributeContext ctx) { }

	// RVA: 0x3510C7C Offset: 0x3510C7C VA: 0x3510C7C
	private void OnPlayerReviveShowBuffUI(bool show) { }

	// RVA: 0x3510E88 Offset: 0x3510E88 VA: 0x3510E88
	private void OnPlayerFourSymbolsPendingAttributeUpdate() { }

	// RVA: 0x3511024 Offset: 0x3511024 VA: 0x3511024 Slot: 56
	protected virtual void OnLevelUpBtnClick() { }

	// RVA: 0x35107F8 Offset: 0x35107F8 VA: 0x35107F8
	private void ShowSelectAttributeView() { }

	// RVA: 0x35110B4 Offset: 0x35110B4 VA: 0x35110B4
	private void OnLongPressBtn(bool isPress) { }

	// RVA: 0x3511154 Offset: 0x3511154 VA: 0x3511154 Slot: 57
	protected virtual void ShowDetail(bool b) { }

	// RVA: 0x3510B2C Offset: 0x3510B2C VA: 0x3510B2C
	private void UpdateDescInfo() { }

	// RVA: 0x35113A4 Offset: 0x35113A4 VA: 0x35113A4 Slot: 58
	protected virtual void ShowHypeDesc(Dictionary<byte, uint> data) { }

	// RVA: 0x351175C Offset: 0x351175C VA: 0x351175C
	private void UpdateInfoBg() { }

	// RVA: 0x351195C Offset: 0x351195C VA: 0x351195C Slot: 59
	protected virtual void UpdateSliderInfo() { }

	// RVA: 0x3511C64 Offset: 0x3511C64 VA: 0x3511C64
	protected void ShowSliderSprEffect(UIHudFlagBattleHypeProcessBarController.FlagBattleSlider sliderInfo) { }

	// RVA: 0x351206C Offset: 0x351206C VA: 0x351206C
	protected void ResetSliderSprEffect(UIHudFlagBattleHypeProcessBarController.FlagBattleSlider sliderInfo) { }

	// RVA: 0x35121A8 Offset: 0x35121A8 VA: 0x35121A8 Slot: 60
	protected virtual void ShowSliderLvInfo(Dictionary<byte, uint> selectedAtt) { }

	// RVA: 0x3512450 Offset: 0x3512450 VA: 0x3512450
	protected void RefreshForPlayer(ushort curHypeValue, ushort maxHypeValue, ushort curHypeLv, ushort maxHypeLv) { }

	// RVA: 0x350F6B0 Offset: 0x350F6B0 VA: 0x350F6B0
	private void ShowSliderValueChange(float progress) { }

	// RVA: 0x3512674 Offset: 0x3512674 VA: 0x3512674
	private void ShowHypeChangeEffect(bool isIncreasing) { }

	// RVA: 0x3512818 Offset: 0x3512818 VA: 0x3512818
	private void RefreshHypeValueState() { }

	// RVA: 0x35128C4 Offset: 0x35128C4 VA: 0x35128C4
	private void OnHypeValueChange(ushort value, ushort value1) { }

	// RVA: 0x3512960 Offset: 0x3512960 VA: 0x3512960 Slot: 61
	protected virtual void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x3512AEC Offset: 0x3512AEC VA: 0x3512AEC
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x3512B54 Offset: 0x3512B54 VA: 0x3512B54
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x3512BBC Offset: 0x3512BBC VA: 0x3512BBC Slot: 62
	internal virtual void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x3512C38 Offset: 0x3512C38 VA: 0x3512C38
	public void UpdateFSModePos(float y) { }

	// RVA: 0x3512CD4 Offset: 0x3512CD4 VA: 0x3512CD4
	public void .ctor() { }

	// RVA: 0x3512EEC Offset: 0x3512EEC VA: 0x3512EEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3512EF4 Offset: 0x3512EF4 VA: 0x3512EF4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FlagBattleSlider // TypeDefIndex: 21376
{

	// Fields
	public byte Camp; // 0x10
	public UISprite SliderSpr; // 0x18
	public GameObject EffectGo; // 0x20
	public ParticleSystem ParticleSys; // 0x28

	// Methods

	// RVA: 0x3510378 Offset: 0x3510378 VA: 0x3510378
	public void .ctor(byte camp, UISprite sliderSpr) { }
}
