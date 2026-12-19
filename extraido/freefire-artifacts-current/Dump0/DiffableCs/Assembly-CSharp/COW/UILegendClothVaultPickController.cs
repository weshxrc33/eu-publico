// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILegendClothVaultPickController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22495
{

	// Fields
	private UILegendClothVaultPickView m_View; // 0x128
	private UIModelInventory m_UIModelInventory; // 0x130
	private UIModelTailor m_UIModelTailor; // 0x138
	private List<ClothVaultData> m_PickItemsList; // 0x140

	// Methods

	// RVA: 0x3B2B420 Offset: 0x3B2B420 VA: 0x3B2B420
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B2B4CC Offset: 0x3B2B4CC VA: 0x3B2B4CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B2B770 Offset: 0x3B2B770 VA: 0x3B2B770 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3B2BE94 Offset: 0x3B2BE94 VA: 0x3B2BE94 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B2BFB0 Offset: 0x3B2BFB0 VA: 0x3B2BFB0 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B2B95C Offset: 0x3B2B95C VA: 0x3B2B95C
	private void RefreshView() { }

	// RVA: 0x3B2C06C Offset: 0x3B2C06C VA: 0x3B2C06C
	private void RefreshItemsList() { }

	// RVA: 0x3B2C6F0 Offset: 0x3B2C6F0 VA: 0x3B2C6F0 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3B2C7D0 Offset: 0x3B2C7D0 VA: 0x3B2C7D0 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3B2C840 Offset: 0x3B2C840 VA: 0x3B2C840
	public void .ctor() { }

	// RVA: 0x3B2C8F8 Offset: 0x3B2C8F8 VA: 0x3B2C8F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B2C900 Offset: 0x3B2C900 VA: 0x3B2C900
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22494
{

	// Fields
	public static readonly UILegendClothVaultPickController.<>c <>9; // 0x0
	public static Converter<ClothVaultData, uint> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x3B2C908 Offset: 0x3B2C908 VA: 0x3B2C908
	private static void .cctor() { }

	// RVA: 0x3B2C96C Offset: 0x3B2C96C VA: 0x3B2C96C
	public void .ctor() { }

	// RVA: 0x3B2C974 Offset: 0x3B2C974 VA: 0x3B2C974
	internal uint <RefreshView>b__9_0(ClothVaultData x) { }
}
