// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapBomberMakerConfirmBtnController : UIBaseController // TypeDefIndex: 17386
{

	// Fields
	private UIHudMapBomberMakerConfirmBtnView m_View; // 0xB0
	private Action<bool> m_onConfirm; // 0xB8
	private Action m_onCancel; // 0xC0
	private Vector3 m_Position; // 0xC8
	private uint m_ItemId; // 0xD4
	private List<uint> m_ItemIds; // 0xD8

	// Methods

	// RVA: 0x2230AAC Offset: 0x2230AAC VA: 0x2230AAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2230B60 Offset: 0x2230B60 VA: 0x2230B60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2230ED0 Offset: 0x2230ED0 VA: 0x2230ED0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2230F34 Offset: 0x2230F34 VA: 0x2230F34
	public void SetData(List<uint> itemIds, Action<bool> onConfirm, Action onCancel) { }

	// RVA: 0x2230E00 Offset: 0x2230E00 VA: 0x2230E00
	public void ShowConfirmBtn(bool v) { }

	// RVA: 0x2230FD8 Offset: 0x2230FD8 VA: 0x2230FD8
	public void SetPos(Vector3 mapPos) { }

	// RVA: 0x223106C Offset: 0x223106C VA: 0x223106C
	private void OnBtnConfirmClick() { }

	// RVA: 0x22314C0 Offset: 0x22314C0 VA: 0x22314C0
	private void OnBtnCancelClick() { }

	// RVA: 0x223153C Offset: 0x223153C VA: 0x223153C
	public void .ctor() { }

	// RVA: 0x22315F4 Offset: 0x22315F4 VA: 0x22315F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22315FC Offset: 0x22315FC VA: 0x22315FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
