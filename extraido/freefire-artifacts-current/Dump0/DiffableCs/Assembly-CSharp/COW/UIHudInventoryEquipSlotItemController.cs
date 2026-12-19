// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryEquipSlotItemController : UIInventoryItemControllerBase // TypeDefIndex: 21535
{

	// Fields
	private UIHudInventoryEquipSlotItemView m_View; // 0xE0
	private GameObject m_EmptyBG; // 0xE8
	private UIHudInventoryAttachmentSlotItemController m_Attachment; // 0xF0
	private UIHudTechDeviceEnergyController m_TechDeviceEnergyCtrl; // 0xF8
	private NKCFLGANPBP m_HelightSlot; // 0x100
	private GameObject m_BreathVFX; // 0x108
	private VisualInstanceHolder m_BreathVFXHolder; // 0x110

	// Methods

	// RVA: 0x3622AAC Offset: 0x3622AAC VA: 0x3622AAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3622B58 Offset: 0x3622B58 VA: 0x3622B58
	public static bool KillCamDontDestroy() { }

	// RVA: 0x3622BA4 Offset: 0x3622BA4 VA: 0x3622BA4 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x3622C04 Offset: 0x3622C04 VA: 0x3622C04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3622D80 Offset: 0x3622D80 VA: 0x3622D80 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3623BF0 Offset: 0x3623BF0 VA: 0x3623BF0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3623C8C Offset: 0x3623C8C VA: 0x3623C8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3623E4C Offset: 0x3623E4C VA: 0x3623E4C
	public void SetDrapDropType(KDPEMLEJPKM type, GameObject emptyBG) { }

	// RVA: 0x3623004 Offset: 0x3623004 VA: 0x3623004
	public void SetUIData(UIItem item) { }

	// RVA: 0x36243E0 Offset: 0x36243E0 VA: 0x36243E0
	public void RefreshTechDeviceEnergy() { }

	// RVA: 0x3623EE4 Offset: 0x3623EE4 VA: 0x3623EE4
	public void RefreshMinDurabilityLockState() { }

	// RVA: 0x36246F8 Offset: 0x36246F8 VA: 0x36246F8
	public void RefreshMinDurabilityLockLevelSprite() { }

	// RVA: 0x36241AC Offset: 0x36241AC VA: 0x36241AC
	public void RefreshAttachmentState() { }

	// RVA: 0x3624904 Offset: 0x3624904 VA: 0x3624904 Slot: 60
	protected override bool HandleReleaseEvent(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x3624D4C Offset: 0x3624D4C VA: 0x3624D4C Slot: 58
	public override void OnDrapStart() { }

	// RVA: 0x3624E44 Offset: 0x3624E44 VA: 0x3624E44
	private void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x3624FE0 Offset: 0x3624FE0 VA: 0x3624FE0
	private void OnInventoryOpen() { }

	// RVA: 0x3625190 Offset: 0x3625190 VA: 0x3625190 Slot: 59
	public override bool OnDrapRelease(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x36252F0 Offset: 0x36252F0 VA: 0x36252F0 Slot: 62
	public override UIToggle GetToggle() { }

	// RVA: 0x3625358 Offset: 0x3625358 VA: 0x3625358 Slot: 63
	public override GameObject GetHighlightGO() { }

	// RVA: 0x36253C0 Offset: 0x36253C0 VA: 0x36253C0 Slot: 64
	public override void SetHighlightGoActive(bool paramActive) { }

	// RVA: 0x36254C0 Offset: 0x36254C0 VA: 0x36254C0 Slot: 65
	public override GameObject GetDragGO() { }

	// RVA: 0x3625528 Offset: 0x3625528 VA: 0x3625528 Slot: 66
	public override GameObject GetNonDragGO() { }

	// RVA: 0x3625590 Offset: 0x3625590 VA: 0x3625590 Slot: 67
	public override GameObject GetDragRedGo() { }

	// RVA: 0x36255F8 Offset: 0x36255F8 VA: 0x36255F8
	public void OnBtnSlotClick() { }

	// RVA: 0x362589C Offset: 0x362589C VA: 0x362589C
	public bool IsAttachmentValid(KBBOBAHJJHL data) { }

	// RVA: 0x3625944 Offset: 0x3625944 VA: 0x3625944
	public void ShowVFXAttachment(KBBOBAHJJHL data) { }

	// RVA: 0x3625CE4 Offset: 0x3625CE4 VA: 0x3625CE4
	public void StopVFXAttachment() { }

	// RVA: 0x3625E58 Offset: 0x3625E58 VA: 0x3625E58
	public void EnableBtnSlot() { }

	// RVA: 0x3625ECC Offset: 0x3625ECC VA: 0x3625ECC
	public void DisableBtnSlot() { }

	// RVA: 0x3625F40 Offset: 0x3625F40 VA: 0x3625F40
	public string GetAttachmentDesc() { }

	// RVA: 0x36260EC Offset: 0x36260EC VA: 0x36260EC
	public void .ctor() { }

	// RVA: 0x36260F4 Offset: 0x36260F4 VA: 0x36260F4
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x36260FC Offset: 0x36260FC VA: 0x36260FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3626104 Offset: 0x3626104 VA: 0x3626104
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x362610C Offset: 0x362610C VA: 0x362610C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3626114 Offset: 0x3626114 VA: 0x3626114
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x362611C Offset: 0x362611C VA: 0x362611C
	public bool <>iFixBaseProxy_HandleReleaseEvent(UIInventoryItemDragDropContainer P0) { }

	// RVA: 0x3626124 Offset: 0x3626124 VA: 0x3626124
	public void <>iFixBaseProxy_OnDrapStart() { }

	// RVA: 0x362612C Offset: 0x362612C VA: 0x362612C
	public bool <>iFixBaseProxy_OnDrapRelease(UIInventoryItemDragDropContainer P0) { }
}
