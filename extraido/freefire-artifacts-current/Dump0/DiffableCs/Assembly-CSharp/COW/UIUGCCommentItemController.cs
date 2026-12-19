// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCommentItemController : UIBaseController // TypeDefIndex: 23658
{

	// Fields
	private UIUGCCommentItemView m_View; // 0xB0
	private WorkshopCommentConfigData m_Data; // 0xB8
	private bool m_HasSelected; // 0xC0
	private bool m_CanBeSelected; // 0xC1

	// Methods

	// RVA: 0x4075FC0 Offset: 0x4075FC0 VA: 0x4075FC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x407606C Offset: 0x407606C VA: 0x407606C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4074914 Offset: 0x4074914 VA: 0x4074914
	public void SetToBeSelectedViewData(WorkshopCommentConfigData data, bool hasSelected, bool canSelected, uint likeRate = 0) { }

	// RVA: 0x40762A0 Offset: 0x40762A0 VA: 0x40762A0
	private void OnUIUGCCommentItemClick() { }

	// RVA: 0x4076520 Offset: 0x4076520 VA: 0x4076520
	public void .ctor() { }

	// RVA: 0x40765A8 Offset: 0x40765A8 VA: 0x40765A8
	public void <>iFixBaseProxy_OnUIInit() { }
}
