// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryAttachmentGoldSlotItemController : UIHudInventoryAttachmentSlotItemController // TypeDefIndex: 21524
{

	// Fields
	private bool m_IsWeaponUpgrade; // 0xF8
	private bool m_IsQualityMark; // 0xF9
	private bool m_IsAwaken; // 0xFA
	private uint m_AwakenWeaponUid; // 0xFC
	private bool m_IsCanAwaken; // 0x100

	// Methods

	// RVA: 0x361BC80 Offset: 0x361BC80 VA: 0x361BC80
	public static ResourceID GetResourceID() { }

	// RVA: 0x361BD2C Offset: 0x361BD2C VA: 0x361BD2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x361C160 Offset: 0x361C160 VA: 0x361C160 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x361C328 Offset: 0x361C328 VA: 0x361C328 Slot: 58
	public override void OnDrapStart() { }

	// RVA: 0x361C384 Offset: 0x361C384 VA: 0x361C384 Slot: 59
	public override bool OnDrapRelease(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x361C3E8 Offset: 0x361C3E8 VA: 0x361C3E8
	private void OnItemClick(UIInventoryItemControllerBase itemController) { }

	// RVA: 0x361C624 Offset: 0x361C624 VA: 0x361C624
	public void UpdateProgress(float progress) { }

	// RVA: 0x361C6D4 Offset: 0x361C6D4 VA: 0x361C6D4
	public void SetMaxProgress() { }

	// RVA: 0x361C770 Offset: 0x361C770 VA: 0x361C770
	public void SetAwakenState(bool isAwaken, uint weaponUid) { }

	// RVA: 0x361C9F4 Offset: 0x361C9F4 VA: 0x361C9F4
	public void SetCanAwakenState(bool isCanAwaken) { }

	// RVA: 0x361CC10 Offset: 0x361CC10 VA: 0x361CC10
	public void SetGoldQualityMark(JLKLCBKGBAO weaponData) { }

	// RVA: 0x361CF80 Offset: 0x361CF80 VA: 0x361CF80
	public void SetUpdateContainer(EBEAIDHFOOG info) { }

	// RVA: 0x361C98C Offset: 0x361C98C VA: 0x361C98C
	private void ResetState() { }

	// RVA: 0x361D228 Offset: 0x361D228 VA: 0x361D228 Slot: 70
	public override void SetUIData(UIItem item) { }

	// RVA: 0x361DB58 Offset: 0x361DB58 VA: 0x361DB58
	public void .ctor() { }

	// RVA: 0x361DC58 Offset: 0x361DC58 VA: 0x361DC58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x361DC5C Offset: 0x361DC5C VA: 0x361DC5C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x361DC60 Offset: 0x361DC60 VA: 0x361DC60
	public void <>iFixBaseProxy_OnDrapStart() { }

	// RVA: 0x361DD5C Offset: 0x361DD5C VA: 0x361DD5C
	public bool <>iFixBaseProxy_OnDrapRelease(UIInventoryItemDragDropContainer P0) { }

	// RVA: 0x361DEB4 Offset: 0x361DEB4 VA: 0x361DEB4
	public void <>iFixBaseProxy_SetUIData(UIItem P0) { }
}
