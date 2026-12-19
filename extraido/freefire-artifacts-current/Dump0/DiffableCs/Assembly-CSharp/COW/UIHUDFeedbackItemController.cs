// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDFeedbackItemController : UIHUDFeedbackItemBaseController // TypeDefIndex: 21366
{

	// Fields
	protected UIHUDFeedbackItemView m_View; // 0xC0
	private uint m_AsyncLoadTicket; // 0xC8
	private ResourceID m_VfxResID; // 0xCC
	private GameObject m_Instance; // 0xD0

	// Methods

	// RVA: 0x34FEA60 Offset: 0x34FEA60 VA: 0x34FEA60
	public static ResourceID GetResourceID() { }

	// RVA: 0x34FEB0C Offset: 0x34FEB0C VA: 0x34FEB0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34FECA8 Offset: 0x34FECA8 VA: 0x34FECA8 Slot: 60
	protected override GameObject GetLabelRoot() { }

	// RVA: 0x34FED10 Offset: 0x34FED10 VA: 0x34FED10
	public void SetData(NotifyShowDataSimple data) { }

	// RVA: 0x34FF374 Offset: 0x34FF374 VA: 0x34FF374
	private void OnVfxPoolInstantiated(uint ticket, bool success, Object instance) { }

	// RVA: 0x34FF564 Offset: 0x34FF564 VA: 0x34FF564 Slot: 57
	public override void HideIcon() { }

	// RVA: 0x34FF1F0 Offset: 0x34FF1F0 VA: 0x34FF1F0
	private void RecyleVFX() { }

	// RVA: 0x34FF624 Offset: 0x34FF624 VA: 0x34FF624 Slot: 56
	public override void ShowIcon(NotificationData data) { }

	// RVA: 0x34FF6C0 Offset: 0x34FF6C0 VA: 0x34FF6C0
	public void .ctor() { }

	// RVA: 0x34FF790 Offset: 0x34FF790 VA: 0x34FF790
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34FF798 Offset: 0x34FF798 VA: 0x34FF798
	public GameObject <>iFixBaseProxy_GetLabelRoot() { }

	// RVA: 0x34FF7F8 Offset: 0x34FF7F8 VA: 0x34FF7F8
	public void <>iFixBaseProxy_HideIcon() { }
}
