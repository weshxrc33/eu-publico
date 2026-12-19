// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISmallDetailTipsController : UIPopupWindowController // TypeDefIndex: 16476
{

	// Fields
	private UISmallDetailTipsView m_View; // 0xF0
	public Action<UIDetailTipsController> _onClose; // 0xF8
	private Action m_ConfirmCallBack; // 0x100
	private Action m_CancelCallBack; // 0x108
	private bool m_CloseWithCollider; // 0x110

	// Methods

	// RVA: 0x1DB3338 Offset: 0x1DB3338 VA: 0x1DB3338
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DB33DC Offset: 0x1DB33DC VA: 0x1DB33DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB37B4 Offset: 0x1DB37B4 VA: 0x1DB37B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DB3944 Offset: 0x1DB3944 VA: 0x1DB3944 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1DB399C Offset: 0x1DB399C VA: 0x1DB399C Slot: 60
	public override int MinGroupDepth() { }

	[IDTag(1)]
	// RVA: 0x1DB3A00 Offset: 0x1DB3A00 VA: 0x1DB3A00
	public void SetData(Vector3 itemPos, BaseItemInfo info) { }

	[IDTag(0)]
	// RVA: 0x1DB3B2C Offset: 0x1DB3B2C VA: 0x1DB3B2C
	public void SetData(Vector3 itemPos, BaseItemInfo info, string name, string descrip, Vector3 offset, TipsBtnInfo[] btn_info_list, bool use_collider, EArrowFixedType arrowFixedType) { }

	// RVA: 0x1DB4554 Offset: 0x1DB4554 VA: 0x1DB4554
	private void OnConfirmClick() { }

	// RVA: 0x1DB4690 Offset: 0x1DB4690 VA: 0x1DB4690
	private void OnCancleClick() { }

	// RVA: 0x1DB461C Offset: 0x1DB461C VA: 0x1DB461C
	private void CloseWithCollider() { }

	// RVA: 0x1DB4758 Offset: 0x1DB4758 VA: 0x1DB4758
	private void _OnClose(string args) { }

	// RVA: 0x1DB4878 Offset: 0x1DB4878 VA: 0x1DB4878
	private void OnNavigationPused() { }

	// RVA: 0x1DB48EC Offset: 0x1DB48EC VA: 0x1DB48EC
	public void .ctor() { }

	// RVA: 0x1DB48F4 Offset: 0x1DB48F4 VA: 0x1DB48F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DB48FC Offset: 0x1DB48FC VA: 0x1DB48FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1DB4904 Offset: 0x1DB4904 VA: 0x1DB4904
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1DB490C Offset: 0x1DB490C VA: 0x1DB490C
	public int <>iFixBaseProxy_MinGroupDepth() { }
}
