// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPayItemController : UIBaseController // TypeDefIndex: 22908
{

	// Fields
	private UIPayItemView m_View; // 0xB0
	private UIModelPayment.PayItemSlot m_Slot; // 0xB8
	private UIModelPayment m_ModelPayment; // 0xC0

	// Methods

	// RVA: 0x3D20044 Offset: 0x3D20044 VA: 0x3D20044
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D200F0 Offset: 0x3D200F0 VA: 0x3D200F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D20370 Offset: 0x3D20370 VA: 0x3D20370 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D203D4 Offset: 0x3D203D4 VA: 0x3D203D4
	public void SetData(UIModelPayment.PayItemSlot slot) { }

	// RVA: 0x3D20728 Offset: 0x3D20728 VA: 0x3D20728
	private void SetVirtualCurrencyAmount(UIModelPayment.PayItemSlot slot, PayItemData remoteData) { }

	// RVA: 0x3D20A50 Offset: 0x3D20A50 VA: 0x3D20A50
	private void SetCostString(PayItemData localData, PayItemData remoteData) { }

	// RVA: 0x3D20C8C Offset: 0x3D20C8C VA: 0x3D20C8C
	private void ApplyCdnUrlToNetworkTexture(UINetworkTextureExt networkTexture, string url) { }

	// RVA: 0x3D20D24 Offset: 0x3D20D24 VA: 0x3D20D24
	private void OnButtonClick() { }

	// RVA: 0x3D20E14 Offset: 0x3D20E14 VA: 0x3D20E14
	public void .ctor() { }

	// RVA: 0x3D20E9C Offset: 0x3D20E9C VA: 0x3D20E9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D20EA4 Offset: 0x3D20EA4 VA: 0x3D20EA4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
