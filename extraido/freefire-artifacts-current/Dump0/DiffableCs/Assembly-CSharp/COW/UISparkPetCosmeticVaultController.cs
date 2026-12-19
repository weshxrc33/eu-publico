// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetCosmeticVaultController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19177
{

	// Fields
	private Transform m_ParentTransform; // 0xB0
	private UISparkPetCosmeticVaultView m_View; // 0xB8
	private UIModelSparkPet m_ModelSparkPet; // 0xC0
	private Dictionary<int, int> m_CosmeticCategoryTabCtrlIndexDict; // 0xC8
	private Dictionary<int, int> m_CosmeticCategoryHeaderCtrlIndexDict; // 0xD0
	private Dictionary<int, Dictionary<uint, int>> m_CosmeticItemCtrlIndexDict; // 0xD8
	private ESparkPetCosmeticType m_CurrentSelectedCosmeticType; // 0xE0
	private List<int> m_HeaderItemIndexList; // 0xE8
	private List<int> m_CategoryBoundsIndices; // 0xF0
	private UITable2VirtualBoundsHelper m_Table2VirtualBoundsHelper; // 0xF8
	private bool m_CanUpdateChangeTab; // 0x100

	// Methods

	// RVA: 0x2A8675C Offset: 0x2A8675C VA: 0x2A8675C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A86810 Offset: 0x2A86810 VA: 0x2A86810 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A86DFC Offset: 0x2A86DFC VA: 0x2A86DFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A86CCC Offset: 0x2A86CCC VA: 0x2A86CCC
	private void InitVirtualBoundsHelper() { }

	// RVA: 0x2A86E74 Offset: 0x2A86E74 VA: 0x2A86E74
	private void Update() { }

	// RVA: 0x2A86FF8 Offset: 0x2A86FF8 VA: 0x2A86FF8
	private void UpdateChangeTab() { }

	// RVA: 0x2A87080 Offset: 0x2A87080 VA: 0x2A87080
	private void SelectTabByIndex(int categoryIndex) { }

	// RVA: 0x2A871BC Offset: 0x2A871BC VA: 0x2A871BC
	private void SelectTabByType(ESparkPetCosmeticType cosmeticType) { }

	// RVA: 0x2A86D50 Offset: 0x2A86D50 VA: 0x2A86D50
	private void InitUI() { }

	// RVA: 0x2A872D4 Offset: 0x2A872D4 VA: 0x2A872D4
	private void InitCategoryTabs() { }

	// RVA: 0x2A8767C Offset: 0x2A8767C VA: 0x2A8767C
	private void InitCosmeticListContent() { }

	// RVA: 0x2A8815C Offset: 0x2A8815C VA: 0x2A8815C
	private void OnItemClicked(UiSparkpetVaultItemClickContext objects) { }

	// RVA: 0x2A88670 Offset: 0x2A88670 VA: 0x2A88670
	private void OnTabClicked(uint type) { }

	// RVA: 0x2A88758 Offset: 0x2A88758 VA: 0x2A88758
	private void OnBackClick() { }

	// RVA: 0x2A888BC Offset: 0x2A888BC VA: 0x2A888BC
	private void CloseWithEvent() { }

	// RVA: 0x2A889F0 Offset: 0x2A889F0 VA: 0x2A889F0
	public void SetParentTransform(Transform parentTransform) { }

	// RVA: 0x2A88A60 Offset: 0x2A88A60 VA: 0x2A88A60
	public void SetContainerPosition(Vector3 position) { }

	// RVA: 0x2A88B0C Offset: 0x2A88B0C VA: 0x2A88B0C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A88B98 Offset: 0x2A88B98 VA: 0x2A88B98 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A88C78 Offset: 0x2A88C78 VA: 0x2A88C78 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A88DD4 Offset: 0x2A88DD4 VA: 0x2A88DD4 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A88E44 Offset: 0x2A88E44 VA: 0x2A88E44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A88FFC Offset: 0x2A88FFC VA: 0x2A88FFC
	private UITable2.IUITable2Item <OnUIInit>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x2A890B0 Offset: 0x2A890B0 VA: 0x2A890B0
	private UITable2.IUITable2Item <OnUIInit>b__13_1() { }

	// RVA: 0x2A89164 Offset: 0x2A89164 VA: 0x2A89164
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A8916C Offset: 0x2A8916C VA: 0x2A8916C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESparkPetCosmeticListType // TypeDefIndex: 19176
{

	// Fields
	public int value__; // 0x0
	public const UISparkPetCosmeticVaultController.ESparkPetCosmeticListType Header = 1;
	public const UISparkPetCosmeticVaultController.ESparkPetCosmeticListType Content = 2;
}
