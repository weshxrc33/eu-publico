// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisInventoryItemSmallController : UIBaseController // TypeDefIndex: 16923
{

	// Fields
	private UIHippoCrisisInventoryItemSmallView m_View; // 0xB0
	private IHippoCrisisBackPackItemUIData m_Data; // 0xB8
	private HippoCrisisStoreItemData m_CurStoreData; // 0xC0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xC8
	private CHJDJHMPOJG m_ItemData; // 0xD0

	// Methods

	// RVA: 0x1FBDB88 Offset: 0x1FBDB88 VA: 0x1FBDB88
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FBDC34 Offset: 0x1FBDC34 VA: 0x1FBDC34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FBDE2C Offset: 0x1FBDE2C VA: 0x1FBDE2C Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x1FBDE90 Offset: 0x1FBDE90 VA: 0x1FBDE90
	public void SetViewData(IHippoCrisisBackPackItemUIData data) { }

	[IDTag(0)]
	// RVA: 0x1FBE1C4 Offset: 0x1FBE1C4 VA: 0x1FBE1C4
	public void SetViewData(HippoCrisisStoreItemData data) { }

	// RVA: 0x1FBE024 Offset: 0x1FBE024 VA: 0x1FBE024
	private void RefreshItemView() { }

	// RVA: 0x1FBE364 Offset: 0x1FBE364 VA: 0x1FBE364
	public void SetWeaponAttachmentViewData(IHippoCrisisBackPackItemUIData data, HIBNAJHCNIM attachmentType) { }

	// RVA: 0x1FBE5A4 Offset: 0x1FBE5A4 VA: 0x1FBE5A4
	public void SetMainWeaponAttachmentDefaultView(HIBNAJHCNIM attachmentType) { }

	// RVA: 0x1FBE7EC Offset: 0x1FBE7EC VA: 0x1FBE7EC
	public void SetEquipmentAttachmentDefaultView() { }

	// RVA: 0x1FBE8E0 Offset: 0x1FBE8E0 VA: 0x1FBE8E0
	public void SetEmptyDefaultView() { }

	// RVA: 0x1FBE9D4 Offset: 0x1FBE9D4 VA: 0x1FBE9D4
	public void SetEmptySlotDefaultView(EHippoCrisisEquipmentSlot eSlot) { }

	// RVA: 0x1FBE2B8 Offset: 0x1FBE2B8 VA: 0x1FBE2B8
	private void ResetView() { }

	// RVA: 0x1FBECD0 Offset: 0x1FBECD0 VA: 0x1FBECD0
	public void .ctor() { }

	// RVA: 0x1FBED58 Offset: 0x1FBED58 VA: 0x1FBED58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FBED60 Offset: 0x1FBED60 VA: 0x1FBED60
	public void <>iFixBaseProxy_OnUIDestory() { }
}
