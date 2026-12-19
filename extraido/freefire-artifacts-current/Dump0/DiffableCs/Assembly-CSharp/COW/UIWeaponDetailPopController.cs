// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponDetailPopController : UIPopupWindowController // TypeDefIndex: 23814
{

	// Fields
	private UIWeaponDetailPopView m_View; // 0xF0
	private uint m_WeaponId; // 0xF8
	private uint m_SkinId; // 0xFC
	private WeaponSpecialMode m_WeaponSpecialMode; // 0x100
	private List<UIWeaponPropertyToggleController> m_ToggleCtrls; // 0x108
	private List<UIFrontEndPreviewWeaponPropertyItemController> m_pvpPropertyItems; // 0x110
	private List<WeaponScoreName> m_SortedScoreNames; // 0x118
	private Dictionary<uint, float> m_DicScoreIDToProperty; // 0x120
	private const int GOTO_HEIGHT = 30;
	private const int TOPBTN_HEIGHT = 62;
	private const int ORI_BG_WIDTH = 508;
	private const int EXPAND_BG_WIDTH = 840;
	private Vector3 EXPAND_BG_MOVE_DISTANCE; // 0x128
	private Vector3 CENTER_MOVE_POS; // 0x134
	private const int EXPAND_LINE_WIDTH = 804;
	private bool m_ShowLeftTable; // 0x140
	private const float m_HeightSpace = 40;
	private int m_AdjustWidthDiff; // 0x144
	private UIRoot m_UIRoot; // 0x148

	// Properties
	public bool ShowLeftTable { get; }
	public uint WeaponId { get; }

	// Methods

	// RVA: 0x411B4F8 Offset: 0x411B4F8 VA: 0x411B4F8
	public bool get_ShowLeftTable() { }

	// RVA: 0x411B558 Offset: 0x411B558 VA: 0x411B558
	public uint get_WeaponId() { }

	// RVA: 0x411B5B8 Offset: 0x411B5B8 VA: 0x411B5B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x411B664 Offset: 0x411B664 VA: 0x411B664 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x411B9FC Offset: 0x411B9FC VA: 0x411B9FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x411BA60 Offset: 0x411BA60 VA: 0x411BA60
	public void SetUIData(uint weaponID) { }

	// RVA: 0x411BB7C Offset: 0x411BB7C VA: 0x411BB7C
	private void OnMasteryBtnClick() { }

	// RVA: 0x411BD1C Offset: 0x411BD1C VA: 0x411BD1C
	private void OnGloryLeaderBoardBtnClick() { }

	// RVA: 0x411C060 Offset: 0x411C060 VA: 0x411C060
	private void GotoWeaponPractice() { }

	// RVA: 0x411BACC Offset: 0x411BACC VA: 0x411BACC
	private void InitUIData() { }

	// RVA: 0x411C240 Offset: 0x411C240 VA: 0x411C240
	private void InitGloryAndMastery() { }

	// RVA: 0x411D310 Offset: 0x411D310 VA: 0x411D310
	private bool RefreshBtnJmpToLadderLeaderboardView() { }

	// RVA: 0x411C438 Offset: 0x411C438 VA: 0x411C438
	private void InitInformation() { }

	// RVA: 0x411D444 Offset: 0x411D444 VA: 0x411D444
	private void InitWeaponTag() { }

	// RVA: 0x411C7C4 Offset: 0x411C7C4 VA: 0x411C7C4
	private void InitUpdateHistory() { }

	// RVA: 0x411CAEC Offset: 0x411CAEC VA: 0x411CAEC
	private void InitGotoBtn() { }

	// RVA: 0x411CB60 Offset: 0x411CB60 VA: 0x411CB60
	private void InitWeaponProperty() { }

	// RVA: 0x411D980 Offset: 0x411D980 VA: 0x411D980
	private void RefreshSpecialPropertyLabel(WeaponSpecialMode weaponSpecialMode) { }

	// RVA: 0x411E018 Offset: 0x411E018 VA: 0x411E018
	private void InitPvpItems() { }

	// RVA: 0x411E418 Offset: 0x411E418 VA: 0x411E418
	public void ChangeToggleState(uint weaponID) { }

	// RVA: 0x411DB44 Offset: 0x411DB44 VA: 0x411DB44
	public void RefreshWeaponProperty(uint weaponID, uint level = 0) { }

	// RVA: 0x411D04C Offset: 0x411D04C VA: 0x411D04C
	private void RefreshBgAndPos() { }

	// RVA: 0x411E604 Offset: 0x411E604 VA: 0x411E604
	public void SetPositionWithOutLeftTab(Vector3 itemPos) { }

	// RVA: 0x411E8E0 Offset: 0x411E8E0 VA: 0x411E8E0
	public void SetPositionCenter() { }

	// RVA: 0x411E9A4 Offset: 0x411E9A4 VA: 0x411E9A4
	public void .ctor() { }

	// RVA: 0x411EB48 Offset: 0x411EB48 VA: 0x411EB48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x411EB50 Offset: 0x411EB50 VA: 0x411EB50
	public void <>iFixBaseProxy_OnUIDestory() { }
}
