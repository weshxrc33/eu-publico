// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyEquipmentController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16944
{

	// Fields
	private UIHippoCrisisLobbyEquipmentView m_View; // 0xB0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xB8
	private UIHippoCrisisLobbyEquipmentWeaponSlotItemController m_MainWeapon1Ctrl; // 0xC0
	private UIHippoCrisisLobbyEquipmentWeaponSlotItemController m_MainWeapon2Ctrl; // 0xC8
	private UIHippoCrisisLobbyEquipmentWeaponSlotSmallItemController m_MelleWeaponCtrl; // 0xD0
	private UIHippoCrisisLobbyEquipmentWeaponSlotSmallItemController m_SecondaryWeaponCtrl; // 0xD8
	private UIHippoCrisisLobbyEquipmentSlotItemController m_HelmentCtrl; // 0xE0
	private UIHippoCrisisLobbyEquipmentSlotItemController m_VestCtrl; // 0xE8
	private UIHippoCrisisLobbyEquipmentSlotItemController m_BagCtrl; // 0xF0
	private UIHippoCrisisLobbyEquipmentSlotItemController m_CamouflageCtrl; // 0xF8
	private uint m_TotleValue; // 0x100

	// Methods

	// RVA: 0x2007560 Offset: 0x2007560 VA: 0x2007560
	public static ResourceID GetResourceID() { }

	// RVA: 0x200760C Offset: 0x200760C VA: 0x200760C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20078AC Offset: 0x20078AC VA: 0x20078AC
	public void Refresh() { }

	// RVA: 0x20079AC Offset: 0x20079AC VA: 0x20079AC
	private void RefreshMainWeapon1() { }

	// RVA: 0x2007DA8 Offset: 0x2007DA8 VA: 0x2007DA8
	private void RefreshMainWeapon2() { }

	// RVA: 0x2008118 Offset: 0x2008118 VA: 0x2008118
	private void RefreshMelleWeapon() { }

	// RVA: 0x2008488 Offset: 0x2008488 VA: 0x2008488
	private void RefreshSecondaryWeapon() { }

	// RVA: 0x20087F8 Offset: 0x20087F8 VA: 0x20087F8
	private void RefreshVest() { }

	// RVA: 0x2008B68 Offset: 0x2008B68 VA: 0x2008B68
	private void RefreshHelmet() { }

	// RVA: 0x2008ED8 Offset: 0x2008ED8 VA: 0x2008ED8
	private void RefreshBag() { }

	// RVA: 0x2009248 Offset: 0x2009248 VA: 0x2009248
	private void RefreshCamouflage() { }

	// RVA: 0x200A17C Offset: 0x200A17C VA: 0x200A17C
	private void OnMainBtnClick() { }

	// RVA: 0x200A2E0 Offset: 0x200A2E0 VA: 0x200A2E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x200A344 Offset: 0x200A344 VA: 0x200A344 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x200A3AC Offset: 0x200A3AC VA: 0x200A3AC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x200A498 Offset: 0x200A498 VA: 0x200A498
	public void .ctor() { }

	// RVA: 0x200A520 Offset: 0x200A520 VA: 0x200A520
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x200A528 Offset: 0x200A528 VA: 0x200A528
	public void <>iFixBaseProxy_OnUIDestory() { }
}
