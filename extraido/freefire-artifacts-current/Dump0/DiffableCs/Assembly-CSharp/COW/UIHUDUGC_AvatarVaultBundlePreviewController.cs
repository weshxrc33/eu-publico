// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_AvatarVaultBundlePreviewController : UIBaseController, IEasyList // TypeDefIndex: 19359
{

	// Fields
	private const string BUNDLE_PREVIEW_TITLE_KEY = "T_37_JH_WS_TITLE32";
	private UIFrontEndPreviewBundlePreviewBaseView m_View; // 0xB0
	private Vector3 m_PreviewScrollViewOriginalPos; // 0xB8
	private readonly List<BaseItemInfo> m_BundleItemInfos; // 0xC8

	// Methods

	// RVA: 0x2B88F3C Offset: 0x2B88F3C VA: 0x2B88F3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B88FE8 Offset: 0x2B88FE8 VA: 0x2B88FE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B89564 Offset: 0x2B89564 VA: 0x2B89564
	public void RefreshByClothesSetItem(uint itemID) { }

	// RVA: 0x2B89780 Offset: 0x2B89780 VA: 0x2B89780
	public void RefreshByClothesSetID(uint setID) { }

	// RVA: 0x2B893BC Offset: 0x2B893BC VA: 0x2B893BC
	public void HidePreview() { }

	// RVA: 0x2B89674 Offset: 0x2B89674 VA: 0x2B89674
	private uint ResolveClothesSetID(uint itemID) { }

	// RVA: 0x2B8997C Offset: 0x2B8997C VA: 0x2B8997C
	private void BuildBundleItemInfos(uint setID, List<BaseItemInfo> itemInfos) { }

	// RVA: 0x2B89254 Offset: 0x2B89254 VA: 0x2B89254
	private void RefreshBundleTitle(bool showBundleTitle) { }

	// RVA: 0x2B89BA0 Offset: 0x2B89BA0 VA: 0x2B89BA0 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B89C80 Offset: 0x2B89C80 VA: 0x2B89C80 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B89CF0 Offset: 0x2B89CF0 VA: 0x2B89CF0
	public void .ctor() { }

	// RVA: 0x2B89DA8 Offset: 0x2B89DA8 VA: 0x2B89DA8
	public void <>iFixBaseProxy_OnUIInit() { }
}
