// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewWeaponPropertyPanelMaxController : UIFrontEndPreviewWeaponPropertyPanelBaseController // TypeDefIndex: 20519
{

	// Fields
	private UIFrontEndPreviewWeaponPropertyPanelView m_UIView; // 0x118
	private bool m_Expanded; // 0x120
	private const int BASE_HEIGHT = 65;
	private const int PROPERTY_ITEM_HEIGHT = 34;
	private Vector3 m_ExpandPos; // 0x124
	private int m_ShowLines; // 0x130
	private bool m_HasExpanded; // 0x134
	private List<WeaponScoreName> m_PvpScoreList; // 0x138
	private List<WeaponScoreName> m_PveScoreList; // 0x140

	// Methods

	// RVA: 0x30EDCD4 Offset: 0x30EDCD4 VA: 0x30EDCD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x30EDD80 Offset: 0x30EDD80 VA: 0x30EDD80 Slot: 56
	protected override void InitBaseUIView() { }

	// RVA: 0x30EDF08 Offset: 0x30EDF08 VA: 0x30EDF08 Slot: 61
	protected override UIFrontEndPreviewWeaponPropertyPanelBaseView InitBaseView() { }

	// RVA: 0x30EDF70 Offset: 0x30EDF70 VA: 0x30EDF70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30EE1DC Offset: 0x30EE1DC VA: 0x30EE1DC
	private void OnDetailBtnClicked() { }

	// RVA: 0x30EE44C Offset: 0x30EE44C VA: 0x30EE44C
	private void OnDetailPveBtnClicked() { }

	// RVA: 0x30EE604 Offset: 0x30EE604 VA: 0x30EE604
	private void OnDetailPvpPveBtnClicked() { }

	// RVA: 0x30EE7BC Offset: 0x30EE7BC VA: 0x30EE7BC Slot: 62
	protected override void InitPvpItems() { }

	// RVA: 0x30EE9DC Offset: 0x30EE9DC VA: 0x30EE9DC Slot: 64
	protected override bool OnRefreshPVP(uint itemID, uint weaponID) { }

	// RVA: 0x30EFC78 Offset: 0x30EFC78 VA: 0x30EFC78
	public static int CompareConfigSort(WeaponScoreName a, WeaponScoreName b) { }

	// RVA: 0x30EFCF0 Offset: 0x30EFCF0 VA: 0x30EFCF0 Slot: 65
	protected override void InitPveItems() { }

	// RVA: 0x30F0064 Offset: 0x30F0064 VA: 0x30F0064 Slot: 66
	protected override bool OnRefreshPVE(uint itemID) { }

	// RVA: 0x30F10C0 Offset: 0x30F10C0 VA: 0x30F10C0
	private void OnExpandBtnClick() { }

	// RVA: 0x30F1DC8 Offset: 0x30F1DC8 VA: 0x30F1DC8
	private void ResetPropertyShow() { }

	// RVA: 0x30F1A98 Offset: 0x30F1A98 VA: 0x30F1A98
	private void ExpandProperty() { }

	// RVA: 0x30EF8F4 Offset: 0x30EF8F4 VA: 0x30EF8F4
	private int GetLines(int num) { }

	// RVA: 0x30EF974 Offset: 0x30EF974 VA: 0x30EF974
	private void InitPropertyView(int num) { }

	// RVA: 0x30F1F3C Offset: 0x30F1F3C VA: 0x30F1F3C Slot: 67
	protected override void RefreshCustomizeStyle() { }

	// RVA: 0x30F2294 Offset: 0x30F2294 VA: 0x30F2294
	public void .ctor() { }

	// RVA: 0x30F2344 Offset: 0x30F2344 VA: 0x30F2344
	public void <>iFixBaseProxy_RefreshCustomizeStyle() { }

	// RVA: 0x30F234C Offset: 0x30F234C VA: 0x30F234C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30F2350 Offset: 0x30F2350 VA: 0x30F2350
	public void <>iFixBaseProxy_InitPvpItems() { }

	// RVA: 0x30F2358 Offset: 0x30F2358 VA: 0x30F2358
	public bool <>iFixBaseProxy_OnRefreshPVP(uint P0, uint P1) { }

	// RVA: 0x30F2360 Offset: 0x30F2360 VA: 0x30F2360
	public void <>iFixBaseProxy_InitPveItems() { }

	// RVA: 0x30F2368 Offset: 0x30F2368 VA: 0x30F2368
	public bool <>iFixBaseProxy_OnRefreshPVE(uint P0) { }
}
