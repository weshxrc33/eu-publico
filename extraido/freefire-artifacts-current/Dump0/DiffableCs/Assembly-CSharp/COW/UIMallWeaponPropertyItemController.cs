// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallWeaponPropertyItemController : UIBaseController // TypeDefIndex: 17749
{

	// Fields
	private UIMallWeaponPropertyItemView m_View; // 0xB0
	private WeaponScoreName m_ScoreName; // 0xB8
	private List<GameObject> m_UpIconList; // 0xC0
	private List<GameObject> m_DownIconList; // 0xC8
	private Color COLOR_SCORE_RED; // 0xD0
	private Color COLOR_SCORE_GREEN; // 0xE0

	// Methods

	// RVA: 0x2430D04 Offset: 0x2430D04 VA: 0x2430D04
	public static ResourceID GetResourceID() { }

	// RVA: 0x2430DB0 Offset: 0x2430DB0 VA: 0x2430DB0 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x2431384 Offset: 0x2431384 VA: 0x2431384
	public void SetUIData(WeaponScoreName name, uint wpid, uint skinId = 0) { }

	[IDTag(0)]
	// RVA: 0x2431420 Offset: 0x2431420 VA: 0x2431420
	private void SetUIData(uint wpid, uint skinId = 0) { }

	// RVA: 0x2431C78 Offset: 0x2431C78 VA: 0x2431C78
	public void .ctor() { }

	// RVA: 0x2431D20 Offset: 0x2431D20 VA: 0x2431D20
	public void <>iFixBaseProxy_OnUIInit() { }
}
