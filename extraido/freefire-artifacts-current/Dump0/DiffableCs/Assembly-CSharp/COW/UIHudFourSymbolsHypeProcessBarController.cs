// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudFourSymbolsHypeProcessBarController : UIBaseController // TypeDefIndex: 21395
{

	// Fields
	private UIHudFourSymbolsHypeProcessBarView m_View; // 0xB0
	private List<UIFourSymbolsChooseItemController> m_CacheChooseItems; // 0xB8
	private FEGAGIIPNIG m_Game; // 0xC0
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
	private Dictionary<uint, FourSymbolSlider> m_SlidersInfo; // 0x100
	private UISprite m_TargetSlider; // 0x108
	private UICamera m_UICamera; // 0x110
	private Camera m_Camera; // 0x118
	private float m_HitDist; // 0x120
	private const string CONDITION1NAME = "BtnFire";
	private const string CONDITION2NAME = "InventoryEntryContent";
	private bool m_IsTriggerBtnClick; // 0x124
	private float m_LeftScreenWidth; // 0x128
	private List<UILabel> m_CacheDescInfos; // 0x130
	private bool m_IgnoreFirstIfReconnect; // 0x138

	// Properties
	public bool HadHypeValueChanged { get; set; }

	// Methods

	// RVA: 0x3562138 Offset: 0x3562138 VA: 0x3562138
	public static ResourceID GetResourceID() { }

	// RVA: 0x35621E4 Offset: 0x35621E4 VA: 0x35621E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3562D88 Offset: 0x3562D88 VA: 0x3562D88 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35631BC Offset: 0x35631BC VA: 0x35631BC
	public bool get_HadHypeValueChanged() { }

	// RVA: 0x356321C Offset: 0x356321C VA: 0x356321C
	public void set_HadHypeValueChanged(bool value) { }

	// RVA: 0x35632E0 Offset: 0x35632E0 VA: 0x35632E0
	protected void Update() { }

	// RVA: 0x35633DC Offset: 0x35633DC VA: 0x35633DC
	private void UpdateProcess() { }

	// RVA: 0x356350C Offset: 0x356350C VA: 0x356350C
	private void UpdateTouchInfo() { }

	// RVA: 0x3563584 Offset: 0x3563584 VA: 0x3563584
	private void UpdateLongPressInfo() { }

	// RVA: 0x3563C50 Offset: 0x3563C50 VA: 0x3563C50
	private bool CheckPCTouch(Vector3 pos) { }

	// RVA: 0x3563714 Offset: 0x3563714 VA: 0x3563714
	private bool CheckMobileTouch() { }

	// RVA: 0x3563CE8 Offset: 0x3563CE8 VA: 0x3563CE8
	private bool CheckPos(Vector2 pos) { }

	// RVA: 0x356381C Offset: 0x356381C VA: 0x356381C
	private void OnMeetTouchCondition() { }

	// RVA: 0x3563FF8 Offset: 0x3563FF8 VA: 0x3563FF8
	private void UpdateTargetSlider() { }

	// RVA: 0x35642A0 Offset: 0x35642A0 VA: 0x35642A0
	private void InitSelectItem(int cnt) { }

	// RVA: 0x3562B54 Offset: 0x3562B54 VA: 0x3562B54
	private void InitSlider() { }

	// RVA: 0x35644F0 Offset: 0x35644F0 VA: 0x35644F0
	private void OnPlayerFourSymbolsSelectAttribute(UiFoursymbolsPlayerSelectAttributeContext ctx) { }

	// RVA: 0x35657DC Offset: 0x35657DC VA: 0x35657DC
	private void OnPlayerFourSymbolsPendingAttributeUpdate() { }

	// RVA: 0x3565964 Offset: 0x3565964 VA: 0x3565964
	private void OnLevelUpBtnClick() { }

	// RVA: 0x3564808 Offset: 0x3564808 VA: 0x3564808
	private void ShowSelectAttributeView() { }

	// RVA: 0x35659F4 Offset: 0x35659F4 VA: 0x35659F4
	private void OnLongPressBtn(bool isPress) { }

	// RVA: 0x3563A00 Offset: 0x3563A00 VA: 0x3563A00
	private void ShowDetail(bool b) { }

	// RVA: 0x3565384 Offset: 0x3565384 VA: 0x3565384
	private void UpdateDescInfo() { }

	// RVA: 0x3565A80 Offset: 0x3565A80 VA: 0x3565A80
	private void UpdateInfoBg() { }

	// RVA: 0x3564B3C Offset: 0x3564B3C VA: 0x3564B3C
	private void UpdateSliderInfo() { }

	// RVA: 0x3563608 Offset: 0x3563608 VA: 0x3563608
	private void ShowSliderValueChange(float progress) { }

	// RVA: 0x3565C80 Offset: 0x3565C80 VA: 0x3565C80
	private void ShowHypeChangeEffect(bool isIncreasing) { }

	// RVA: 0x3565E24 Offset: 0x3565E24 VA: 0x3565E24
	private void RefreshHypeValueState() { }

	// RVA: 0x3565ED0 Offset: 0x3565ED0 VA: 0x3565ED0
	private void OnHypeValueChange(ushort value, ushort value1) { }

	// RVA: 0x3565F6C Offset: 0x3565F6C VA: 0x3565F6C
	private void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x35660F8 Offset: 0x35660F8 VA: 0x35660F8
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x3566160 Offset: 0x3566160 VA: 0x3566160
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x35661C8 Offset: 0x35661C8 VA: 0x35661C8
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x3566244 Offset: 0x3566244 VA: 0x3566244
	public void .ctor() { }

	// RVA: 0x3566410 Offset: 0x3566410 VA: 0x3566410
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3566418 Offset: 0x3566418 VA: 0x3566418
	public void <>iFixBaseProxy_OnUIDestory() { }
}
