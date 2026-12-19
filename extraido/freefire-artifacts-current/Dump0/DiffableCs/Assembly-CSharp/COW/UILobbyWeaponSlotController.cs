// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyWeaponSlotController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16896
{

	// Fields
	private int m_Slot; // 0xAC
	private UILobbyWeaponSlotView m_view; // 0xB0
	private WeaponSkinBaseInfo m_ItemData; // 0xB8
	private UIModelWeaponRack m_Data; // 0xC0
	private bool m_IsDragOver; // 0xC8
	private const string CLOSEKEY = "HDWeaponSlot";

	// Methods

	// RVA: 0x1F974DC Offset: 0x1F974DC VA: 0x1F974DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F97588 Offset: 0x1F97588 VA: 0x1F97588 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F97A1C Offset: 0x1F97A1C VA: 0x1F97A1C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F97BCC Offset: 0x1F97BCC VA: 0x1F97BCC
	public void SetViewData(int slot, uint weaponID) { }

	// RVA: 0x1F97EB0 Offset: 0x1F97EB0 VA: 0x1F97EB0
	public void SendCreateEvent(WeaponSkinBaseInfo info) { }

	// RVA: 0x1F9808C Offset: 0x1F9808C VA: 0x1F9808C
	public void OnDragOver() { }

	// RVA: 0x1F981B8 Offset: 0x1F981B8 VA: 0x1F981B8
	public void OnDragOut() { }

	// RVA: 0x1F97D04 Offset: 0x1F97D04 VA: 0x1F97D04
	private void SetCloneObject() { }

	// RVA: 0x1F98288 Offset: 0x1F98288 VA: 0x1F98288
	public bool HasWeaponInSlot() { }

	// RVA: 0x1F982F0 Offset: 0x1F982F0 VA: 0x1F982F0
	public void OnClickDeleteButton() { }

	// RVA: 0x1F985E4 Offset: 0x1F985E4 VA: 0x1F985E4
	private void OnClickSlotButton() { }

	// RVA: 0x1F98854 Offset: 0x1F98854 VA: 0x1F98854
	private void OnSlotButtonClicked(int slot) { }

	// RVA: 0x1F98910 Offset: 0x1F98910 VA: 0x1F98910
	private void OnRemoveDeleteButton(string data) { }

	// RVA: 0x1F98A20 Offset: 0x1F98A20 VA: 0x1F98A20
	public void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x1F98A8C Offset: 0x1F98A8C VA: 0x1F98A8C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F98BA0 Offset: 0x1F98BA0 VA: 0x1F98BA0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F98C2C Offset: 0x1F98C2C VA: 0x1F98C2C
	public void .ctor() { }

	// RVA: 0x1F98CB4 Offset: 0x1F98CB4 VA: 0x1F98CB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F98CBC Offset: 0x1F98CBC VA: 0x1F98CBC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
