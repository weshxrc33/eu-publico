// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICollectionScoreItemController : UIBaseController // TypeDefIndex: 20161
{

	// Fields
	private UICollectionScoreItemView m_View; // 0xB0
	private WeaponScoreName m_ScoreName; // 0xB8
	private Color COLOR_SCORE_RED; // 0xC0
	private Color COLOR_SCORE_GREEN; // 0xD0
	private List<GameObject> m_UpIconList; // 0xE0
	private List<GameObject> m_DownIconList; // 0xE8
	private bool m_CanRefreshByEvent; // 0xF0

	// Methods

	// RVA: 0x2F74A24 Offset: 0x2F74A24 VA: 0x2F74A24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F74AD0 Offset: 0x2F74AD0 VA: 0x2F74AD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F75288 Offset: 0x2F75288 VA: 0x2F75288 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x2F75498 Offset: 0x2F75498 VA: 0x2F75498
	public void SetUIData(WeaponScoreName name, uint wpid, uint skinId = 0) { }

	[IDTag(0)]
	// RVA: 0x2F7552C Offset: 0x2F7552C VA: 0x2F7552C
	public void SetUIData(uint wpid, uint skinId = 0) { }

	// RVA: 0x2F7601C Offset: 0x2F7601C VA: 0x2F7601C
	private void EnapblePropertyScoreTweenAlpha(int propertyId, int scoreVal) { }

	// RVA: 0x2F75DC0 Offset: 0x2F75DC0 VA: 0x2F75DC0
	private void SetAllScoreTweenAlpha(bool showBlink) { }

	// RVA: 0x2F76190 Offset: 0x2F76190 VA: 0x2F76190
	private void OnWeaponSkinChanged(uint wpid, uint skinId) { }

	// RVA: 0x2F76230 Offset: 0x2F76230 VA: 0x2F76230
	public void SetArrowOffSet(int x) { }

	// RVA: 0x2F764A8 Offset: 0x2F764A8 VA: 0x2F764A8
	public void ChangeScoreColor(Color color) { }

	// RVA: 0x2F76534 Offset: 0x2F76534 VA: 0x2F76534
	public void ForbidRefreshByEvent() { }

	// RVA: 0x2F7658C Offset: 0x2F7658C VA: 0x2F7658C
	public void .ctor() { }

	// RVA: 0x2F7663C Offset: 0x2F7663C VA: 0x2F7663C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F76644 Offset: 0x2F76644 VA: 0x2F76644
	public void <>iFixBaseProxy_OnUIDestory() { }
}
