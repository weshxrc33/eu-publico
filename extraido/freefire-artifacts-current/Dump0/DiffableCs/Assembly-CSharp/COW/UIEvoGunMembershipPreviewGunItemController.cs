// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunMembershipPreviewGunItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20446
{

	// Fields
	private UIEvoGunMembershipPreviewGunItemView m_View; // 0xB0
	private UIFullScreenPreviewEvoGunMemberShipController m_Parent; // 0xB8
	private uint m_Id; // 0xC0
	private int m_Index; // 0xC4
	private bool iconIsReady; // 0xC8

	// Methods

	// RVA: 0x309EFAC Offset: 0x309EFAC VA: 0x309EFAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x309F058 Offset: 0x309F058 VA: 0x309F058 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x309F2DC Offset: 0x309F2DC VA: 0x309F2DC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x309F350 Offset: 0x309F350 VA: 0x309F350
	private void OnClick() { }

	// RVA: 0x309F500 Offset: 0x309F500 VA: 0x309F500
	public void SetData(uint id, int index) { }

	// RVA: 0x309F628 Offset: 0x309F628 VA: 0x309F628 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x309F7D4 Offset: 0x309F7D4 VA: 0x309F7D4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x309F860 Offset: 0x309F860 VA: 0x309F860
	public void .ctor() { }

	// RVA: 0x309F8F8 Offset: 0x309F8F8 VA: 0x309F8F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x309F900 Offset: 0x309F900 VA: 0x309F900
	public void <>iFixBaseProxy_OnDestroy() { }
}
