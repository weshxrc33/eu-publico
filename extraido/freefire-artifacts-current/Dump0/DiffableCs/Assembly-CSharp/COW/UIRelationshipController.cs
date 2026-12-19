// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRelationshipController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23249
{

	// Fields
	private UIRelationShipView m_View; // 0xB0
	private UICloseFriendController m_CloseFriendController; // 0xB8
	private EFriend.RelationType m_CurrentType; // 0xC0
	private UIRelationshipController.CtrlType m_CtrlType; // 0xC4
	private UIModelRelationShip m_Model; // 0xC8

	// Properties
	public UIRelationshipController.CtrlType CurCtrlType { get; set; }

	// Methods

	// RVA: 0x3ECABC4 Offset: 0x3ECABC4 VA: 0x3ECABC4
	public UIRelationshipController.CtrlType get_CurCtrlType() { }

	// RVA: 0x3ECAC24 Offset: 0x3ECAC24 VA: 0x3ECAC24
	public void set_CurCtrlType(UIRelationshipController.CtrlType value) { }

	// RVA: 0x3ECAC8C Offset: 0x3ECAC8C VA: 0x3ECAC8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ECAD38 Offset: 0x3ECAD38 VA: 0x3ECAD38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3ECAD9C Offset: 0x3ECAD9C VA: 0x3ECAD9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ECAFD0 Offset: 0x3ECAFD0 VA: 0x3ECAFD0 Slot: 39
	public override void Show() { }

	// RVA: 0x3ECB0C8 Offset: 0x3ECB0C8 VA: 0x3ECB0C8 Slot: 40
	public override void Hide() { }

	// RVA: 0x3ECB230 Offset: 0x3ECB230 VA: 0x3ECB230
	public void ShowContentByCurrentRelationship(EFriend.RelationType currentType) { }

	// RVA: 0x3ECB574 Offset: 0x3ECB574 VA: 0x3ECB574 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ECB654 Offset: 0x3ECB654 VA: 0x3ECB654 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3ECB488 Offset: 0x3ECB488 VA: 0x3ECB488
	private void InitControllers() { }

	// RVA: 0x3ECB6DC Offset: 0x3ECB6DC VA: 0x3ECB6DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3ECB7D0 Offset: 0x3ECB7D0 VA: 0x3ECB7D0
	private void OnCompatibleLogin() { }

	// RVA: 0x3ECB878 Offset: 0x3ECB878 VA: 0x3ECB878
	public void .ctor() { }

	// RVA: 0x3ECB900 Offset: 0x3ECB900 VA: 0x3ECB900
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3ECB908 Offset: 0x3ECB908 VA: 0x3ECB908
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ECB910 Offset: 0x3ECB910 VA: 0x3ECB910
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3ECB918 Offset: 0x3ECB918 VA: 0x3ECB918
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3ECB920 Offset: 0x3ECB920 VA: 0x3ECB920
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CtrlType // TypeDefIndex: 23248
{

	// Fields
	public int value__; // 0x0
	public const UIRelationshipController.CtrlType NONE = 0;
	public const UIRelationshipController.CtrlType CloseFriend = 1;
}
