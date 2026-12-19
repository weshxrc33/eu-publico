// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyIceWallDisplayController : UINavigationController, IEasyList // TypeDefIndex: 16885
{

	// Fields
	private UILobbyIceWallDisplayView m_View; // 0x128
	private UIModelIceWallDisplay m_Model; // 0x130
	private UIModelCollection m_ModelCollection; // 0x138
	private uint m_CurrentIceWallID; // 0x140
	private List<WeaponItemData> m_IceWallList; // 0x148
	private UICommonGuideController m_guideController; // 0x150
	private const uint icewalltype = 1201;
	public bool CanRefresh; // 0x158

	// Methods

	// RVA: 0x1F89888 Offset: 0x1F89888 VA: 0x1F89888
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F89934 Offset: 0x1F89934 VA: 0x1F89934 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F89F40 Offset: 0x1F89F40 VA: 0x1F89F40
	private void OnAutoRotateClicked() { }

	// RVA: 0x1F8A1D8 Offset: 0x1F8A1D8 VA: 0x1F8A1D8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1F8ADA8 Offset: 0x1F8ADA8 VA: 0x1F8ADA8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1F8AF4C Offset: 0x1F8AF4C VA: 0x1F8AF4C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F8B14C Offset: 0x1F8B14C VA: 0x1F8B14C Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F8B248 Offset: 0x1F8B248 VA: 0x1F8B248 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F8B2B8 Offset: 0x1F8B2B8 VA: 0x1F8B2B8
	private void OnGotoShopButtonClick() { }

	// RVA: 0x1F8B4A4 Offset: 0x1F8B4A4 VA: 0x1F8B4A4
	private void OnRemoveButtonClicked() { }

	// RVA: 0x1F8B6C8 Offset: 0x1F8B6C8 VA: 0x1F8B6C8 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1F8A4D0 Offset: 0x1F8A4D0 VA: 0x1F8A4D0
	private void SetIceWallShow(uint id) { }

	// RVA: 0x1F8B90C Offset: 0x1F8B90C VA: 0x1F8B90C
	private void OnClickCloseButton() { }

	// RVA: 0x1F8B9CC Offset: 0x1F8B9CC VA: 0x1F8B9CC
	private void ChangIceWall(WeaponSkinData ctx) { }

	// RVA: 0x1F8BD58 Offset: 0x1F8BD58 VA: 0x1F8BD58
	private void OnCameraMoveEnd(int data) { }

	// RVA: 0x1F8BDF8 Offset: 0x1F8BDF8 VA: 0x1F8BDF8
	public void .ctor() { }

	// RVA: 0x1F8BEB0 Offset: 0x1F8BEB0 VA: 0x1F8BEB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F8BEB8 Offset: 0x1F8BEB8 VA: 0x1F8BEB8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1F8BEC0 Offset: 0x1F8BEC0 VA: 0x1F8BEC0
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1F8BEC8 Offset: 0x1F8BEC8 VA: 0x1F8BEC8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F8BED0 Offset: 0x1F8BED0 VA: 0x1F8BED0
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16884
{

	// Fields
	public static readonly UILobbyIceWallDisplayController.<>c <>9; // 0x0
	public static Comparison<WeaponItemData> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x1F8BED8 Offset: 0x1F8BED8 VA: 0x1F8BED8
	private static void .cctor() { }

	// RVA: 0x1F8BF3C Offset: 0x1F8BF3C VA: 0x1F8BF3C
	public void .ctor() { }

	// RVA: 0x1F8BF44 Offset: 0x1F8BF44 VA: 0x1F8BF44
	internal int <SetIceWallShow>b__19_0(WeaponItemData a, WeaponItemData b) { }
}
