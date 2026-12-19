// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSRoundBonusInfoController : UIBaseController // TypeDefIndex: 21295
{

	// Fields
	private UIHudCSRoundBonusInfoView m_View; // 0xB0
	private List<GameObject> m_BonusItemList; // 0xB8
	private Color m_DefaultIconColor; // 0xC0
	private const string DEFAULT_CS_ABILITY_POINT_ICON_NAME = "UI_CS_Grow_Icon_Crystal_01";

	// Methods

	// RVA: 0x34AE178 Offset: 0x34AE178 VA: 0x34AE178
	public static ResourceID GetResourceID() { }

	// RVA: 0x34AE21C Offset: 0x34AE21C VA: 0x34AE21C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34AE584 Offset: 0x34AE584 VA: 0x34AE584
	public void SetBonusDetailsView(MCOMPNIAHBO res) { }

	// RVA: 0x34AF064 Offset: 0x34AF064 VA: 0x34AF064
	private string GetCSAbilityPointIconName() { }

	// RVA: 0x34AEC9C Offset: 0x34AEC9C VA: 0x34AEC9C
	private UICoinBonusItem GetBonusItem(int index) { }

	// RVA: 0x34AF134 Offset: 0x34AF134 VA: 0x34AF134
	public void RepositionGrid() { }

	// RVA: 0x34AEE94 Offset: 0x34AEE94 VA: 0x34AEE94
	private string GetDescriptionOfBonusType(FOHACPECMEO bonusType) { }

	// RVA: 0x34AE464 Offset: 0x34AE464 VA: 0x34AE464
	private void OnHudSettingChanged() { }

	// RVA: 0x34AF224 Offset: 0x34AF224 VA: 0x34AF224
	public bool SetCommonCoinsBonusView(int cnt, FOHACPECMEO reason) { }

	// RVA: 0x34AF618 Offset: 0x34AF618 VA: 0x34AF618
	public void .ctor() { }

	// RVA: 0x34AF6D8 Offset: 0x34AF6D8 VA: 0x34AF6D8
	public void <>iFixBaseProxy_OnUIInit() { }
}
