// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentIAPCDNItemController : UIBaseController // TypeDefIndex: 22932
{

	// Fields
	private AdvertDesc m_Desc; // 0xB0
	private UIPaymentIAPCDNItemView m_View; // 0xB8
	private UIModelUGCCommerceIAP m_ModelUGCCommerceIAP; // 0xC0
	public int AdIndex; // 0xC8
	private Dictionary<uint, uint> m_DictCDNTypeToGopos; // 0xD0

	// Methods

	// RVA: 0x3D315C0 Offset: 0x3D315C0 VA: 0x3D315C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D3166C Offset: 0x3D3166C VA: 0x3D3166C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D3190C Offset: 0x3D3190C VA: 0x3D3190C
	public void SetData(AdvertDesc info) { }

	// RVA: 0x3D31D80 Offset: 0x3D31D80 VA: 0x3D31D80
	public void SetDefaultTexture(ResourceID resourceId) { }

	// RVA: 0x3D31C4C Offset: 0x3D31C4C VA: 0x3D31C4C
	private void ApplyCdnUrlToNetworkTexture(UINetworkTextureExt networkTexture, string url, uint endTime) { }

	// RVA: 0x3D31DE4 Offset: 0x3D31DE4 VA: 0x3D31DE4
	private void OnCDNBtnClick() { }

	// RVA: 0x3D31CEC Offset: 0x3D31CEC VA: 0x3D31CEC
	private void RefreshVFX() { }

	// RVA: 0x3D31AB8 Offset: 0x3D31AB8 VA: 0x3D31AB8
	private void RefreshCDNSize() { }

	// RVA: 0x3D31FD0 Offset: 0x3D31FD0 VA: 0x3D31FD0
	public void .ctor() { }

	// RVA: 0x3D320C8 Offset: 0x3D320C8 VA: 0x3D320C8
	public void <>iFixBaseProxy_OnUIInit() { }
}
