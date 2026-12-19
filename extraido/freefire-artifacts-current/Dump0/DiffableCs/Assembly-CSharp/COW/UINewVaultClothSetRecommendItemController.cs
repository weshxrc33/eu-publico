// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultClothSetRecommendItemController : UIEasyListItemController // TypeDefIndex: 22839
{

	// Fields
	private UINewVaultClothSetRecommendItemView m_View; // 0xC8
	private UIModelAvatar m_ModelAvatar; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private uint m_SetID; // 0xE0
	private List<UIStandardItemMAXBController> m_ClothSetList; // 0xE8

	// Methods

	// RVA: 0x3CC87D8 Offset: 0x3CC87D8 VA: 0x3CC87D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CC888C Offset: 0x3CC888C VA: 0x3CC888C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CC8B44 Offset: 0x3CC8B44 VA: 0x3CC8B44 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3CC7874 Offset: 0x3CC7874 VA: 0x3CC7874
	public HashSet<uint> GetCheckedClothIDs() { }

	// RVA: 0x3CC93B0 Offset: 0x3CC93B0 VA: 0x3CC93B0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CC9570 Offset: 0x3CC9570 VA: 0x3CC9570 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CC95F0 Offset: 0x3CC95F0 VA: 0x3CC95F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3CC9654 Offset: 0x3CC9654 VA: 0x3CC9654
	private bool HasMultipleLinkSetId(AvatarWardrobeData item) { }

	// RVA: 0x3CC9718 Offset: 0x3CC9718 VA: 0x3CC9718
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3CC97A4 Offset: 0x3CC97A4 VA: 0x3CC97A4
	private int <SetViewData>b__7_0(AvatarWardrobeData item) { }

	// RVA: 0x3CC97B8 Offset: 0x3CC97B8 VA: 0x3CC97B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CC97C0 Offset: 0x3CC97C0 VA: 0x3CC97C0
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3CC97C8 Offset: 0x3CC97C8 VA: 0x3CC97C8
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3CC97D0 Offset: 0x3CC97D0 VA: 0x3CC97D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
