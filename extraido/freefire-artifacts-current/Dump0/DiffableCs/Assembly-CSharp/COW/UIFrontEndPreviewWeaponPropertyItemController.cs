// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFrontEndPreviewWeaponPropertyItemController : UIBaseController // TypeDefIndex: 24308
{

	// Fields
	private UIFrontEndPreviewWeaponPropertyItemView m_View; // 0xB0
	private WeaponScoreName m_ScoreName; // 0xB8
	private Color COLOR_SCORE_DEFAULT; // 0xC0
	private Color COLOR_SCORE_RED; // 0xD0
	private Color COLOR_SCORE_GREEN; // 0xE0
	private Color COLOR_WEAPONMAIN_BG; // 0xF0
	private Color COLOR_HACKERSTORE_BG; // 0x100
	private Vector3 ElitePassNamePos; // 0x110
	private Vector3 ElitePassBarPos; // 0x11C
	private List<GameObject> m_UpIconList; // 0x128
	private List<GameObject> m_DownIconList; // 0x130
	private float m_Property; // 0x138
	private Color COLOR_DETAIL_BARFG; // 0x13C
	private Color COLOR_DETAIL_DELTABG; // 0x14C

	// Properties
	public float Property { get; }

	// Methods

	// RVA: 0x43376B0 Offset: 0x43376B0 VA: 0x43376B0
	public float get_Property() { }

	// RVA: 0x4337710 Offset: 0x4337710 VA: 0x4337710
	public static ResourceID GetResourceID() { }

	// RVA: 0x43377BC Offset: 0x43377BC VA: 0x43377BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4337EF8 Offset: 0x4337EF8 VA: 0x4337EF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4338090 Offset: 0x4338090 VA: 0x4338090
	public void SetUIData(WeaponScoreName name, uint wpid, uint skinId = 0, UIFrontEndPreviewWeaponPropertyItemStyle style = 0, WeaponPropertyPanelMaxFrom from = 0) { }

	// RVA: 0x4338C64 Offset: 0x4338C64 VA: 0x4338C64
	private void SetUIDataByNameAndScore(int score) { }

	// RVA: 0x43390A8 Offset: 0x43390A8 VA: 0x43390A8
	private void EnapblePropertyScoreTweenAlpha(int propertyId, int scoreVal) { }

	// RVA: 0x4338A08 Offset: 0x4338A08 VA: 0x4338A08
	private void SetAllScoreTweenAlpha(bool showBlink) { }

	// RVA: 0x433921C Offset: 0x433921C VA: 0x433921C
	public void RefreshUIByStyleAndFrom(UIFrontEndPreviewWeaponPropertyItemStyle style, WeaponPropertyPanelMaxFrom from) { }

	// RVA: 0x4339398 Offset: 0x4339398 VA: 0x4339398
	private void SetArrowOffSet(int x) { }

	// RVA: 0x4339610 Offset: 0x4339610 VA: 0x4339610
	private void SetBarBgColor(Color color) { }

	// RVA: 0x43396C0 Offset: 0x43396C0 VA: 0x43396C0
	public void ChangeColorInDetailPop(float oriProperty) { }

	// RVA: 0x433998C Offset: 0x433998C VA: 0x433998C
	public void .ctor() { }

	// RVA: 0x4339AC8 Offset: 0x4339AC8 VA: 0x4339AC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4339AD0 Offset: 0x4339AD0 VA: 0x4339AD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
