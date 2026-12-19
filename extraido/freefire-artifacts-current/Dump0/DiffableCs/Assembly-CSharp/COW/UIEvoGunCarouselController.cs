// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunCarouselController : UIBaseController // TypeDefIndex: 16620
{

	// Fields
	private UIEvoGunCarouselView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private List<UIEvoGunCarouselItemController> m_ListItemCtrls; // 0xC0
	private List<UIEvoGunCarouselDotController> m_ListDotCtrls; // 0xC8
	private List<UICarouselTickData> m_TickDatas; // 0xD0
	private int m_LastSelectedIndex; // 0xD8
	private SkinOwnAndOpenInfo m_Data; // 0xE0
	private Action<WeaponSkinUpgradeInfoData> m_AnalyseCarouselFeatureInfoCallBack; // 0xE8
	private UIEvoGunNavigationComponentController m_NaviController; // 0xF0
	private List<WeaponSkinUpgradeInfoData> m_ListCarouselData; // 0xF8
	private bool m_TickPauseByActive; // 0x100
	private const string LABELPROGRESSTXT = "{0}/{1}";
	private EvoGunCarouselTickDataOnStartLogicPool m_TickOnStartLogicPool; // 0x108
	private bool m_IsShowPrivilegeList; // 0x110
	private UIEvoGunNavigationPrivilegeController m_PrivilegeListController; // 0x118

	// Properties
	public UIEvoGunNavigationComponentController NaviPageController { get; }

	// Methods

	// RVA: 0x1E5F5E0 Offset: 0x1E5F5E0 VA: 0x1E5F5E0
	public UIEvoGunNavigationComponentController get_NaviPageController() { }

	// RVA: 0x1E5F76C Offset: 0x1E5F76C VA: 0x1E5F76C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E5F818 Offset: 0x1E5F818 VA: 0x1E5F818 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E5FC24 Offset: 0x1E5FC24 VA: 0x1E5FC24
	private void Update() { }

	// RVA: 0x1E5FD08 Offset: 0x1E5FD08 VA: 0x1E5FD08
	private void OnShowPrivilegeListBtnClick() { }

	// RVA: 0x1E5FD7C Offset: 0x1E5FD7C VA: 0x1E5FD7C
	private void RefreshPrivilegeListState(bool state) { }

	// RVA: 0x1E5FFD4 Offset: 0x1E5FFD4 VA: 0x1E5FFD4
	private void RefreshPrivilegeList() { }

	// RVA: 0x1E60130 Offset: 0x1E60130 VA: 0x1E60130
	private void InitCarouselItem() { }

	// RVA: 0x1E60D04 Offset: 0x1E60D04 VA: 0x1E60D04
	private void AnalyseCarouselFeatureInfoCallBackFunc(WeaponSkinUpgradeInfoData carouselItem) { }

	// RVA: 0x1E6026C Offset: 0x1E6026C VA: 0x1E6026C
	private void RefreshCarouselView() { }

	// RVA: 0x1E612F0 Offset: 0x1E612F0 VA: 0x1E612F0
	private void OnScrollCenter(GameObject centerGo) { }

	// RVA: 0x1E61638 Offset: 0x1E61638 VA: 0x1E61638
	private void PauseCarouselTick() { }

	// RVA: 0x1E61708 Offset: 0x1E61708 VA: 0x1E61708
	private void OnScrollFinish() { }

	// RVA: 0x1E60E5C Offset: 0x1E60E5C VA: 0x1E60E5C
	private void DebugText(string log) { }

	// RVA: 0x1E61778 Offset: 0x1E61778 VA: 0x1E61778
	public void SetViewData(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E61950 Offset: 0x1E61950 VA: 0x1E61950
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E61BEC Offset: 0x1E61BEC VA: 0x1E61BEC
	private void <OnUIInit>b__18_0() { }

	// RVA: 0x1E61CB8 Offset: 0x1E61CB8 VA: 0x1E61CB8
	public void <>iFixBaseProxy_OnUIInit() { }
}
