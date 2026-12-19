// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultCommonItemController : UIEasyListItemController, IUINewVaultLovableItem // TypeDefIndex: 22840
{

	// Fields
	protected UINewVaultCommonItemView m_View; // 0xC8
	protected UINewVaultItemViewData m_data; // 0xD0
	protected UIStandardItemMAXBController m_standardItemCtrl; // 0xD8
	protected GameObject m_FistGetEffect; // 0xE0
	private GameObject m_LoveNode; // 0xE8
	private GameObject m_LoveNodeVFX; // 0xF0
	protected UIModelNewVault m_ModelNewVault; // 0xF8
	private bool m_FreshMultiSelectFromClick; // 0x100
	private bool m_OptionalBundle; // 0x101
	private bool m_IsOwned; // 0x102
	private bool m_IsMultiSelectEuiped; // 0x103
	private INewVaultMultiSelectComponent m_IParentNultiSelectComponent; // 0x108

	// Properties
	private INewVaultMultiSelectComponent IParentNultiSelectComponent { get; }

	// Methods

	// RVA: 0x3CC97D8 Offset: 0x3CC97D8 VA: 0x3CC97D8
	private INewVaultMultiSelectComponent get_IParentNultiSelectComponent() { }

	// RVA: 0x3CC98B0 Offset: 0x3CC98B0 VA: 0x3CC98B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CC0830 Offset: 0x3CC0830 VA: 0x3CC0830 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CC995C Offset: 0x3CC995C VA: 0x3CC995C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3CC1F9C Offset: 0x3CC1F9C VA: 0x3CC1F9C Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x3CC1484 Offset: 0x3CC1484 VA: 0x3CC1484 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CC99CC Offset: 0x3CC99CC VA: 0x3CC99CC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CC0D5C Offset: 0x3CC0D5C VA: 0x3CC0D5C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3CC292C Offset: 0x3CC292C VA: 0x3CC292C Slot: 65
	protected virtual void AfterDataReady() { }

	// RVA: 0x3CC298C Offset: 0x3CC298C VA: 0x3CC298C Slot: 66
	protected virtual void CheckIsNewGet() { }

	// RVA: 0x3CC2764 Offset: 0x3CC2764 VA: 0x3CC2764 Slot: 67
	protected virtual void SetLoveNodeState() { }

	// RVA: 0x3CC9A4C Offset: 0x3CC9A4C VA: 0x3CC9A4C
	public void RefreshABReady() { }

	// RVA: 0x3CC259C Offset: 0x3CC259C VA: 0x3CC259C Slot: 68
	public virtual void RefreshEquipState() { }

	// RVA: 0x3CC9B68 Offset: 0x3CC9B68 VA: 0x3CC9B68
	public void RefreshNewGetState() { }

	// RVA: 0x3CC27D4 Offset: 0x3CC27D4 VA: 0x3CC27D4 Slot: 69
	public virtual void RefreshIsLoved(bool playVFX = false) { }

	// RVA: 0x3CC9C34 Offset: 0x3CC9C34 VA: 0x3CC9C34 Slot: 70
	public virtual void RefreshMultiSelectState() { }

	// RVA: 0x3CC24E4 Offset: 0x3CC24E4 VA: 0x3CC24E4 Slot: 71
	public virtual void RefreshLockState() { }

	// RVA: 0x3CC22AC Offset: 0x3CC22AC VA: 0x3CC22AC
	public void SetFirstGetEffectActive(bool active) { }

	// RVA: 0x3CC1A0C Offset: 0x3CC1A0C VA: 0x3CC1A0C
	public void SetLoveNodeActive(bool active) { }

	// RVA: 0x3CC1D60 Offset: 0x3CC1D60 VA: 0x3CC1D60
	public void SetLoveNodeVFXActive(bool active) { }

	// RVA: 0x3CC9E80 Offset: 0x3CC9E80 VA: 0x3CC9E80 Slot: 72
	public virtual void OnClickMultiSelectForEquip() { }

	// RVA: 0x3CCA15C Offset: 0x3CCA15C VA: 0x3CCA15C Slot: 73
	public virtual void RefreshMultiSelectEquipState() { }

	// RVA: 0x3CC24C8 Offset: 0x3CC24C8 VA: 0x3CC24C8
	public void .ctor() { }

	// RVA: 0x3CCA408 Offset: 0x3CCA408 VA: 0x3CCA408
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CCA410 Offset: 0x3CCA410 VA: 0x3CCA410
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3CCA418 Offset: 0x3CCA418 VA: 0x3CCA418
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x3CCA420 Offset: 0x3CCA420 VA: 0x3CCA420
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x3CCA428 Offset: 0x3CCA428 VA: 0x3CCA428
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
