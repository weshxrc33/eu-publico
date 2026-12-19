// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_AvatarVaultClothSetRecommendController : UIBaseController, IEasyList // TypeDefIndex: 19361
{

	// Fields
	private UINewVaultClothSetRecommendView m_View; // 0xB0
	private UIModelAvatar m_ModelAvatar; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private Action m_OnClose; // 0xC8
	private readonly List<UIStandardItemMAXBController> m_ClothSetList; // 0xD0

	// Methods

	// RVA: 0x2B8A44C Offset: 0x2B8A44C VA: 0x2B8A44C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B8A4F8 Offset: 0x2B8A4F8 VA: 0x2B8A4F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B8A778 Offset: 0x2B8A778 VA: 0x2B8A778 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2B8A800 Offset: 0x2B8A800 VA: 0x2B8A800
	public void SetViewData(uint selectClothID, Action onClose) { }

	// RVA: 0x2B8AF08 Offset: 0x2B8AF08 VA: 0x2B8AF08
	private void RefreshSingleSet(uint setID, Transform parent) { }

	// RVA: 0x2B8B32C Offset: 0x2B8B32C VA: 0x2B8B32C
	private void AddClothItem(Transform parent, AvatarWardrobeData clothData, uint avatarID, bool female, bool avatarCantWearHeadAdditive) { }

	// RVA: 0x2B8B668 Offset: 0x2B8B668 VA: 0x2B8B668
	private bool CanShowClothForCurrentAvatar(AvatarWardrobeData clothData, uint avatarID, bool female) { }

	// RVA: 0x2B8B788 Offset: 0x2B8B788 VA: 0x2B8B788
	private bool IsClothNotAvailable(AvatarWardrobeData clothData, bool avatarCantWearHeadAdditive) { }

	// RVA: 0x2B8B0A4 Offset: 0x2B8B0A4 VA: 0x2B8B0A4
	private uint GetCurrentAvatarID() { }

	// RVA: 0x2B8B258 Offset: 0x2B8B258 VA: 0x2B8B258
	private bool IsAvatarCantWearHeadAdditive(uint avatarID) { }

	// RVA: 0x2B8ADDC Offset: 0x2B8ADDC VA: 0x2B8ADDC
	private AvatarWardrobeData GetRealSeriesItemData(AvatarWardrobeData data) { }

	// RVA: 0x2B8AC48 Offset: 0x2B8AC48 VA: 0x2B8AC48
	private void ClearClothSetList() { }

	// RVA: 0x2B8B854 Offset: 0x2B8B854 VA: 0x2B8B854 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B8B934 Offset: 0x2B8B934 VA: 0x2B8B934 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B8BA20 Offset: 0x2B8BA20 VA: 0x2B8BA20
	public uint GetCurrentAvatarIDForItem() { }

	// RVA: 0x2B8BA80 Offset: 0x2B8BA80 VA: 0x2B8BA80
	public bool IsCurrentAvatarFemaleForItem() { }

	// RVA: 0x2B8BB3C Offset: 0x2B8BB3C VA: 0x2B8BB3C
	public bool IsCurrentAvatarCantWearHeadAdditiveForItem() { }

	// RVA: 0x2B8BBA8 Offset: 0x2B8BBA8 VA: 0x2B8BBA8
	public void .ctor() { }

	// RVA: 0x2B8BC60 Offset: 0x2B8BC60 VA: 0x2B8BC60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B8BC68 Offset: 0x2B8BC68 VA: 0x2B8BC68
	public void <>iFixBaseProxy_OnUIClose() { }
}
