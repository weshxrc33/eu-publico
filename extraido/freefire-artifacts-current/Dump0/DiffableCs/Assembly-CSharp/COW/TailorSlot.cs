// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class TailorSlot : MonoBehaviour // TypeDefIndex: 19262
{

	// Fields
	public UIModelAvatarBase.EWardrobeType SlotType; // 0x20
	public Vector3 BGRotation; // 0x24
	public UIBasicSprite.Flip BGFlip; // 0x30
	public UIButton Button; // 0x38
	private TailorSlotItem m_SlotItem; // 0x40
	private TailorItemInfo m_TailorItemInfo; // 0x48

	// Methods

	// RVA: 0x2B0F4B0 Offset: 0x2B0F4B0 VA: 0x2B0F4B0
	public void SetTailorSlotItem(TailorSlotItem slotItem) { }

	// RVA: 0x2B0F634 Offset: 0x2B0F634 VA: 0x2B0F634
	private void RefreshTailorSlotItemBG() { }

	// RVA: 0x2B0F714 Offset: 0x2B0F714 VA: 0x2B0F714
	private void RefreshDefaultIcon() { }

	// RVA: 0x2B0FA60 Offset: 0x2B0FA60 VA: 0x2B0FA60
	private string EmptyIconName() { }

	// RVA: 0x2B0FCF8 Offset: 0x2B0FCF8 VA: 0x2B0FCF8
	private void RefreshTailorSlotLockState(bool isLock) { }

	// RVA: 0x2B0FEDC Offset: 0x2B0FEDC VA: 0x2B0FEDC
	public void SetNoClothState() { }

	// RVA: 0x2B10174 Offset: 0x2B10174 VA: 0x2B10174
	public void SetEmptyState() { }

	// RVA: 0x2B104E8 Offset: 0x2B104E8 VA: 0x2B104E8
	private void SetSlotItemIcon(ResourceID resourceID) { }

	// RVA: 0x2B10744 Offset: 0x2B10744 VA: 0x2B10744
	public void SetClothInfo(TailorItemInfo tailorItemInfo) { }

	// RVA: 0x2B10D34 Offset: 0x2B10D34 VA: 0x2B10D34
	public bool HasSetTailorSlotItem() { }

	// RVA: 0x2B10DF0 Offset: 0x2B10DF0 VA: 0x2B10DF0
	private void OnBtnClick() { }

	// RVA: 0x2B1113C Offset: 0x2B1113C VA: 0x2B1113C
	public void .ctor() { }
}
