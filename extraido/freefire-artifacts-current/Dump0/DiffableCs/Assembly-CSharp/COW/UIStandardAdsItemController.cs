// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardAdsItemController : UIBaseController // TypeDefIndex: 19214
{

	// Fields
	private UIStandardAdsItemView m_View; // 0xB0
	public int AdIndex; // 0xB8

	// Methods

	// RVA: 0x2AEEB40 Offset: 0x2AEEB40 VA: 0x2AEEB40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AEEBEC Offset: 0x2AEEBEC VA: 0x2AEEBEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AEEDB0 Offset: 0x2AEEDB0 VA: 0x2AEEDB0 Slot: 56
	public virtual void RefreshUIData(UIModelLobbyAds.AdInfo info) { }

	// RVA: 0x2AEEEB4 Offset: 0x2AEEEB4 VA: 0x2AEEEB4 Slot: 57
	public virtual void OnCenterIn(bool isLeft) { }

	// RVA: 0x2AEEF18 Offset: 0x2AEEF18 VA: 0x2AEEF18 Slot: 58
	public virtual void OnCenterFinish() { }

	// RVA: 0x2AEEF74 Offset: 0x2AEEF74 VA: 0x2AEEF74 Slot: 59
	public virtual void OnCenterOut(bool isLeft) { }

	// RVA: 0x2AED508 Offset: 0x2AED508 VA: 0x2AED508
	public void SetTextureSize(float width, float height) { }

	// RVA: 0x2AEEFD8 Offset: 0x2AEEFD8 VA: 0x2AEEFD8
	public void .ctor() { }

	// RVA: 0x2AEF060 Offset: 0x2AEF060 VA: 0x2AEF060
	public void <>iFixBaseProxy_OnUIInit() { }
}
