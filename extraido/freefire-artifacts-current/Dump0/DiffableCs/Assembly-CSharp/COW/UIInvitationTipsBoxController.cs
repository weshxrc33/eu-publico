// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIInvitationTipsBoxController : UIBaseController // TypeDefIndex: 27818
{

	// Fields
	private UIInvitationTipsBoxView m_View; // 0xB0
	private UIModelInvitation m_ModelInvitation; // 0xB8
	private List<UIInvitationTipsBoxContentController> ContentList; // 0xC0

	// Methods

	// RVA: 0x4F91178 Offset: 0x4F91178 VA: 0x4F91178
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F91224 Offset: 0x4F91224 VA: 0x4F91224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F91634 Offset: 0x4F91634 VA: 0x4F91634 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F918CC Offset: 0x4F918CC VA: 0x4F918CC
	private void HideInvitationTipsBox(UiScreenshotContext ctx) { }

	// RVA: 0x4F9197C Offset: 0x4F9197C VA: 0x4F9197C
	public bool IsInvitationDataOverMaxCnt(object[] args) { }

	// RVA: 0x4F91C5C Offset: 0x4F91C5C VA: 0x4F91C5C
	private bool IsfilteredInvitationData(object[] args) { }

	// RVA: 0x4F91DF4 Offset: 0x4F91DF4 VA: 0x4F91DF4
	private bool IsInHCGuideProcess() { }

	// RVA: 0x4F91E80 Offset: 0x4F91E80 VA: 0x4F91E80
	public bool HasBlockingInvitationTipsBoxData() { }

	// RVA: 0x4F91F1C Offset: 0x4F91F1C VA: 0x4F91F1C
	private bool HasPendingBlockingInvitationData() { }

	// RVA: 0x4F92AF8 Offset: 0x4F92AF8 VA: 0x4F92AF8
	public void SetUIData() { }

	// RVA: 0x4F93288 Offset: 0x4F93288 VA: 0x4F93288
	private void Expired() { }

	// RVA: 0x4F930D8 Offset: 0x4F930D8 VA: 0x4F930D8
	private void ResetContentDepth() { }

	// RVA: 0x4F921C8 Offset: 0x4F921C8 VA: 0x4F921C8
	private bool CheckData(object[] args) { }

	// RVA: 0x4F92DD8 Offset: 0x4F92DD8 VA: 0x4F92DD8
	public void GetUIData(out object[] data, out ulong time, out ulong id) { }

	// RVA: 0x4F936E8 Offset: 0x4F936E8 VA: 0x4F936E8
	public void PeekUIData(out object[] data) { }

	// RVA: 0x4F93618 Offset: 0x4F93618 VA: 0x4F93618
	private void OnExpired() { }

	// RVA: 0x4F92FD0 Offset: 0x4F92FD0 VA: 0x4F92FD0
	private void AddContent(UIInvitationTipsBoxContentController content) { }

	// RVA: 0x4F93584 Offset: 0x4F93584 VA: 0x4F93584
	private void RemoveContent() { }

	// RVA: 0x4F938DC Offset: 0x4F938DC VA: 0x4F938DC
	public void GroupInviteBlock() { }

	// RVA: 0x4F93A44 Offset: 0x4F93A44 VA: 0x4F93A44
	public void GroupJoinBlock(object[] arg) { }

	// RVA: 0x4F93BAC Offset: 0x4F93BAC VA: 0x4F93BAC
	public List<CachedInvitationData> GetCurrentDisplayingInvitationsForCache() { }

	// RVA: 0x4F94078 Offset: 0x4F94078 VA: 0x4F94078
	public void CloseAllForCache() { }

	// RVA: 0x4F94208 Offset: 0x4F94208 VA: 0x4F94208
	public void .ctor() { }

	// RVA: 0x4F942C0 Offset: 0x4F942C0 VA: 0x4F942C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F942C8 Offset: 0x4F942C8 VA: 0x4F942C8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
