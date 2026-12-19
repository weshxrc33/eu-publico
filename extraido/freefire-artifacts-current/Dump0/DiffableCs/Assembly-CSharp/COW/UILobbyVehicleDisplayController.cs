// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyVehicleDisplayController : UINavigationController, IEasyList // TypeDefIndex: 16894
{

	// Fields
	private UILobbyVehicleDisplayView m_View; // 0x128
	private UIModelVehicleDisplay m_Model; // 0x130
	private UIModelCollection m_ModelCollection; // 0x138
	private UIPopMenuSmallControler m_PopMenuVehicle; // 0x140
	private LDDOLCACKHH m_SelectedData; // 0x148
	private uint m_CurrentSkinID; // 0x150
	private List<PopMenuData> m_VehicleTypeFilterPopMenuList; // 0x158
	private Dictionary<uint, VehicleDisplayItemData> m_VehicleDic; // 0x160
	private UICommonGuideController m_guideController; // 0x168

	// Methods

	// RVA: 0x1F926FC Offset: 0x1F926FC VA: 0x1F926FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F927A8 Offset: 0x1F927A8 VA: 0x1F927A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F92DC8 Offset: 0x1F92DC8 VA: 0x1F92DC8
	private void OnAutoRotateClicked() { }

	// RVA: 0x1F93060 Offset: 0x1F93060 VA: 0x1F93060 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1F93C08 Offset: 0x1F93C08 VA: 0x1F93C08 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1F93D38 Offset: 0x1F93D38 VA: 0x1F93D38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F93F38 Offset: 0x1F93F38 VA: 0x1F93F38 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F94034 Offset: 0x1F94034 VA: 0x1F94034 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F940A4 Offset: 0x1F940A4 VA: 0x1F940A4
	private void OnGotoShopButtonClick() { }

	// RVA: 0x1F94248 Offset: 0x1F94248 VA: 0x1F94248
	private void OnRemoveButtonClicked() { }

	// RVA: 0x1F9446C Offset: 0x1F9446C VA: 0x1F9446C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1F946B0 Offset: 0x1F946B0 VA: 0x1F946B0
	private void GeneratePopMenuData() { }

	// RVA: 0x1F94E9C Offset: 0x1F94E9C VA: 0x1F94E9C
	private void OnPopMenuItemSelected(object obj) { }

	// RVA: 0x1F934DC Offset: 0x1F934DC VA: 0x1F934DC
	private void SetVehicleList(uint vehicleID) { }

	// RVA: 0x1F94FF0 Offset: 0x1F94FF0 VA: 0x1F94FF0
	private void ChangeVehicle(VehicleSkinData ctx) { }

	// RVA: 0x1F95378 Offset: 0x1F95378 VA: 0x1F95378
	private void OnCameraMoveEnd(int data) { }

	// RVA: 0x1F95664 Offset: 0x1F95664 VA: 0x1F95664
	public void .ctor() { }

	// RVA: 0x1F95770 Offset: 0x1F95770 VA: 0x1F95770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F95778 Offset: 0x1F95778 VA: 0x1F95778
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1F95780 Offset: 0x1F95780 VA: 0x1F95780
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1F95788 Offset: 0x1F95788 VA: 0x1F95788
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F95790 Offset: 0x1F95790 VA: 0x1F95790
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16893
{

	// Fields
	public static readonly UILobbyVehicleDisplayController.<>c <>9; // 0x0
	public static Comparison<PopMenuData> <>9__20_0; // 0x8
	public static Comparison<VehicleDisplayItemData> <>9__22_0; // 0x10

	// Methods

	// RVA: 0x1F95798 Offset: 0x1F95798 VA: 0x1F95798
	private static void .cctor() { }

	// RVA: 0x1F957FC Offset: 0x1F957FC VA: 0x1F957FC
	public void .ctor() { }

	// RVA: 0x1F95804 Offset: 0x1F95804 VA: 0x1F95804
	internal int <GeneratePopMenuData>b__20_0(PopMenuData a, PopMenuData b) { }

	// RVA: 0x1F958F4 Offset: 0x1F958F4 VA: 0x1F958F4
	internal int <SetVehicleList>b__22_0(VehicleDisplayItemData a, VehicleDisplayItemData b) { }
}
