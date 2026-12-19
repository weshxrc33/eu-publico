// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileSkinPreviewComponentController : UIBaseController // TypeDefIndex: 24068
{

	// Fields
	private UIProfileSkinPreviewComponentView m_View; // 0xB0
	private Dictionary<uint, UIProfileSkinPreviewItemController> m_DictPreviewTypeToCtrl; // 0xB8
	private List<UIProfileSkinPreviewItemController> m_SkinPreviewItemCtrlList; // 0xC0
	private Dictionary<uint, Transform> m_DictPreivewTypeToTransform; // 0xC8
	private Dictionary<uint, GameObject> m_DictPreviewTypeToDefaultSprite; // 0xD0
	private UIModelWishList m_ModelWishList; // 0xD8
	private List<uint> m_ClothIDList; // 0xE0
	private uint m_WeaponSkinID; // 0xE8
	private uint m_GroupAnimID; // 0xEC

	// Methods

	// RVA: 0x426767C Offset: 0x426767C VA: 0x426767C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42680A0 Offset: 0x42680A0 VA: 0x42680A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x426814C Offset: 0x426814C VA: 0x426814C
	public void SetViewData(List<uint> clothIDList, uint weaponSkinID, uint groupAnimID) { }

	// RVA: 0x4268AC4 Offset: 0x4268AC4 VA: 0x4268AC4
	public void UnselectAllItem() { }

	// RVA: 0x426788C Offset: 0x426788C VA: 0x426788C
	private void InitDictPreivewTypeToTransform() { }

	// RVA: 0x4267AF4 Offset: 0x4267AF4 VA: 0x4267AF4
	private void InitDictPreviewTypeToDefaultSprite() { }

	// RVA: 0x4267CCC Offset: 0x4267CCC VA: 0x4267CCC
	private void InitCtrlList() { }

	// RVA: 0x42681E4 Offset: 0x42681E4 VA: 0x42681E4
	private void RefreshArcItemList() { }

	// RVA: 0x4268F50 Offset: 0x4268F50 VA: 0x4268F50
	public void .ctor() { }

	// RVA: 0x4269008 Offset: 0x4269008 VA: 0x4269008
	public void <>iFixBaseProxy_OnUIInit() { }
}
