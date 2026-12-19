// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGroupInviteOrJoinWndController : UIPopupWindowController // TypeDefIndex: 21021
{

	// Fields
	private UIGroupInviteOrJoinWndView m_View; // 0xF0
	private Action m_InviteBtnClick; // 0xF8
	private Action m_JoinInBtnClick; // 0x100
	private const uint SPRITE_OFFSET = 5;

	// Methods

	// RVA: 0x337F628 Offset: 0x337F628 VA: 0x337F628
	public static ResourceID GetResourceID() { }

	// RVA: 0x337F6D4 Offset: 0x337F6D4 VA: 0x337F6D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x337F9F4 Offset: 0x337F9F4 VA: 0x337F9F4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x337FA58 Offset: 0x337FA58 VA: 0x337FA58 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x337FAB8 Offset: 0x337FAB8 VA: 0x337FAB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x337FB1C Offset: 0x337FB1C VA: 0x337FB1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x337FB80 Offset: 0x337FB80 VA: 0x337FB80
	private void CloseByRefreshList() { }

	// RVA: 0x337C848 Offset: 0x337C848 VA: 0x337C848
	public void SetViewData(Action invite, Action join, Vector3 pos, float offsetX = 0) { }

	// RVA: 0x337FC80 Offset: 0x337FC80 VA: 0x337FC80
	private void OnMaskBtnClick() { }

	// RVA: 0x337FCE4 Offset: 0x337FCE4 VA: 0x337FCE4
	private void OnInviteBtnClick() { }

	// RVA: 0x337FD60 Offset: 0x337FD60 VA: 0x337FD60
	private void OnJoinInBtnClick() { }

	// RVA: 0x337FDDC Offset: 0x337FDDC VA: 0x337FDDC
	public void .ctor() { }

	// RVA: 0x337FDE4 Offset: 0x337FDE4 VA: 0x337FDE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x337FDEC Offset: 0x337FDEC VA: 0x337FDEC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x337FDF4 Offset: 0x337FDF4 VA: 0x337FDF4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x337FDFC Offset: 0x337FDFC VA: 0x337FDFC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x337FE04 Offset: 0x337FE04 VA: 0x337FE04
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
