// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRelationshipMsgDetailWndController : UIPopupWindowController // TypeDefIndex: 23256
{

	// Fields
	private UIRelationshipMsgDetailWndView m_View; // 0xF0
	private UIModelRelationShip modelRelationShip; // 0xF8
	private RelationshipMessageInfo m_RelationMsgInfo; // 0x100
	private uint m_delayCall; // 0x108
	private ulong m_SendMsgAccountId; // 0x110

	// Methods

	// RVA: 0x3ECF2A0 Offset: 0x3ECF2A0 VA: 0x3ECF2A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ECF64C Offset: 0x3ECF64C VA: 0x3ECF64C
	private void CloseMsgDetailWnd(RelationshipMessageInfo ctx) { }

	// RVA: 0x3ECF6D8 Offset: 0x3ECF6D8 VA: 0x3ECF6D8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3ECF73C Offset: 0x3ECF73C VA: 0x3ECF73C
	public static ResourceID GetResourceID() { }

	[IDTag(1)]
	// RVA: 0x3ECC650 Offset: 0x3ECC650 VA: 0x3ECC650
	public void SetUIData(RelationshipMessageInfo reInfo, string CDNUrl) { }

	[IDTag(0)]
	// RVA: 0x3ECF7E8 Offset: 0x3ECF7E8 VA: 0x3ECF7E8
	public void SetUIData(RelationshipInfo reInfo, string CDNUrl) { }

	// RVA: 0x3ECFBE0 Offset: 0x3ECFBE0 VA: 0x3ECFBE0
	private void OnClickClose() { }

	// RVA: 0x3ECFC44 Offset: 0x3ECFC44 VA: 0x3ECFC44 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3ECFCFC Offset: 0x3ECFCFC VA: 0x3ECFCFC
	private void OnClickConfirm() { }

	// RVA: 0x3ECFDB4 Offset: 0x3ECFDB4 VA: 0x3ECFDB4
	private void OnClickRefuce() { }

	// RVA: 0x3ECFE6C Offset: 0x3ECFE6C VA: 0x3ECFE6C
	public void .ctor() { }

	// RVA: 0x3ECFE74 Offset: 0x3ECFE74 VA: 0x3ECFE74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ECFE7C Offset: 0x3ECFE7C VA: 0x3ECFE7C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3ECFE84 Offset: 0x3ECFE84 VA: 0x3ECFE84
	public void <>iFixBaseProxy_OnUIClose() { }
}
