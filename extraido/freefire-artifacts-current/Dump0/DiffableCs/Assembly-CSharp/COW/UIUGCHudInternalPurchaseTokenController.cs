// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCHudInternalPurchaseTokenController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19507
{

	// Fields
	private UIUGCHudInternalPurchaseTokenView m_View; // 0xB0
	private UIModelUGCCommerceIAP m_Model; // 0xB8
	private UIModelUser m_ModelUser; // 0xC0
	private uint m_TokenType; // 0xC8

	// Methods

	// RVA: 0x2C06D60 Offset: 0x2C06D60 VA: 0x2C06D60
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C06E14 Offset: 0x2C06E14 VA: 0x2C06E14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C070EC Offset: 0x2C070EC VA: 0x2C070EC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C072F4 Offset: 0x2C072F4 VA: 0x2C072F4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C024C0 Offset: 0x2C024C0 VA: 0x2C024C0
	public void SetViewData(UGCTokenData data) { }

	// RVA: 0x2C026C0 Offset: 0x2C026C0 VA: 0x2C026C0
	public void RefreshTokenCount() { }

	// RVA: 0x2C071CC Offset: 0x2C071CC VA: 0x2C071CC
	private void RefreshAddBtn() { }

	// RVA: 0x2C07420 Offset: 0x2C07420 VA: 0x2C07420
	private void OnAddBtnClick() { }

	// RVA: 0x2C07380 Offset: 0x2C07380 VA: 0x2C07380
	private int GetUserTokenCount() { }

	// RVA: 0x2C0767C Offset: 0x2C0767C VA: 0x2C0767C
	public void .ctor() { }

	// RVA: 0x2C07704 Offset: 0x2C07704 VA: 0x2C07704
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EUGCInternalPurchaseTokenType // TypeDefIndex: 19506
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudInternalPurchaseTokenController.EUGCInternalPurchaseTokenType UGCToken = 0;
	public const UIUGCHudInternalPurchaseTokenController.EUGCInternalPurchaseTokenType Gems = 1;
}
