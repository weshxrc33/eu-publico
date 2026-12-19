// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewPlayerV3ExploreCampTaskTabController : UIBaseController // TypeDefIndex: 18102
{

	// Fields
	private const string TAB_NAME = "T_49_MF_EXPLORE_SESSION";
	private const string TAB_UNLOCK_TIP = "T_49_MF_EXPLORE_TIPS";
	private UINewPlayerV3ExploreCampTaskTabView m_View; // 0xB0
	private uint m_SectionID; // 0xB8
	private int m_TabIndex; // 0xBC
	private bool m_IsTabUnlock; // 0xC0

	// Properties
	public uint SectionID { get; }
	public int TabIndex { get; set; }

	// Methods

	// RVA: 0x2635330 Offset: 0x2635330 VA: 0x2635330
	public uint get_SectionID() { }

	// RVA: 0x2635390 Offset: 0x2635390 VA: 0x2635390
	public int get_TabIndex() { }

	// RVA: 0x2635AD8 Offset: 0x2635AD8 VA: 0x2635AD8
	public void set_TabIndex(int value) { }

	// RVA: 0x2638D24 Offset: 0x2638D24 VA: 0x2638D24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2638DD8 Offset: 0x2638DD8 VA: 0x2638DD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2639028 Offset: 0x2639028 VA: 0x2639028 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2635430 Offset: 0x2635430 VA: 0x2635430
	public void OnTabClick() { }

	// RVA: 0x263604C Offset: 0x263604C VA: 0x263604C
	public void OnTabSelect() { }

	// RVA: 0x2636140 Offset: 0x2636140 VA: 0x2636140
	public void OnTabUnselect() { }

	// RVA: 0x2635720 Offset: 0x2635720 VA: 0x2635720
	public void InitTabView(uint sectionID) { }

	// RVA: 0x2635B40 Offset: 0x2635B40 VA: 0x2635B40
	public void RefreshTabView() { }

	// RVA: 0x263908C Offset: 0x263908C VA: 0x263908C
	public void .ctor() { }

	// RVA: 0x2639114 Offset: 0x2639114 VA: 0x2639114
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x263911C Offset: 0x263911C VA: 0x263911C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
