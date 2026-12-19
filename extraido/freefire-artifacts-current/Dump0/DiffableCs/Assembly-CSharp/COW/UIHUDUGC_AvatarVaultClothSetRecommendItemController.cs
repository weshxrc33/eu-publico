// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_AvatarVaultClothSetRecommendItemController : UIEasyListItemController // TypeDefIndex: 19362
{

	// Fields
	private UINewVaultClothSetRecommendItemView m_View; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private uint m_SetID; // 0xD8
	private readonly List<UIStandardItemMAXBController> m_ClothSetList; // 0xE0

	// Methods

	// RVA: 0x2B8BC70 Offset: 0x2B8BC70 VA: 0x2B8BC70
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B8BD24 Offset: 0x2B8BD24 VA: 0x2B8BD24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B8BFA4 Offset: 0x2B8BFA4 VA: 0x2B8BFA4 Slot: 56
	public override void SetViewData(object data, int dataIndex) { }

	// RVA: 0x2B8C560 Offset: 0x2B8C560 VA: 0x2B8C560 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2B8C5CC Offset: 0x2B8C5CC VA: 0x2B8C5CC Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2B8C64C Offset: 0x2B8C64C VA: 0x2B8C64C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2B8C314 Offset: 0x2B8C314 VA: 0x2B8C314
	private void RefreshClothSet(List<AvatarWardrobeData> clothSet) { }

	// RVA: 0x2B8C6CC Offset: 0x2B8C6CC VA: 0x2B8C6CC
	private void AddClothItem(AvatarWardrobeData clothData, uint avatarID, bool female, bool avatarCantWearHeadAdditive) { }

	// RVA: 0x2B8C180 Offset: 0x2B8C180 VA: 0x2B8C180
	private void ClearClothSetList() { }

	// RVA: 0x2B8C9F0 Offset: 0x2B8C9F0 VA: 0x2B8C9F0
	private bool IsClothNotAvailable(AvatarWardrobeData clothData, bool avatarCantWearHeadAdditive) { }

	// RVA: 0x2B8CABC Offset: 0x2B8CABC VA: 0x2B8CABC
	private bool HasMultipleLinkSetId(AvatarWardrobeData item) { }

	// RVA: 0x2B8CB80 Offset: 0x2B8CB80 VA: 0x2B8CB80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B8CC0C Offset: 0x2B8CC0C VA: 0x2B8CC0C
	private int <SetViewData>b__6_0(AvatarWardrobeData item) { }

	// RVA: 0x2B8CC20 Offset: 0x2B8CC20 VA: 0x2B8CC20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B8CC28 Offset: 0x2B8CC28 VA: 0x2B8CC28
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2B8CC30 Offset: 0x2B8CC30 VA: 0x2B8CC30
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2B8CC38 Offset: 0x2B8CC38 VA: 0x2B8CC38
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
