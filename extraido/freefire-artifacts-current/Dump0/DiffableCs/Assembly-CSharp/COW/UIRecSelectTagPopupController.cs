// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecSelectTagPopupController : UIPopupWindowController // TypeDefIndex: 23244
{

	// Fields
	private UIRecSelectTagPopupView m_View; // 0xF0
	private UIModelLoadout m_ModelLoadout; // 0xF8
	private int m_PlanIndex; // 0x100
	private uint m_tagLimit; // 0x104
	private Dictionary<uint, UIRecSelectTagItemController> m_TagControllerList; // 0x108
	private List<uint> m_SelectedTags; // 0x110

	// Methods

	// RVA: 0x3EB90F4 Offset: 0x3EB90F4 VA: 0x3EB90F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EB91A8 Offset: 0x3EB91A8 VA: 0x3EB91A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EB96A0 Offset: 0x3EB96A0 VA: 0x3EB96A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EB9494 Offset: 0x3EB9494 VA: 0x3EB9494
	private void InitAllTags() { }

	// RVA: 0x3EB9704 Offset: 0x3EB9704 VA: 0x3EB9704
	private void RefreshView() { }

	// RVA: 0x3EB9BA8 Offset: 0x3EB9BA8 VA: 0x3EB9BA8
	public void SetData(int planIndex) { }

	// RVA: 0x3EB9EA4 Offset: 0x3EB9EA4 VA: 0x3EB9EA4
	private void OnClickTag(uint index) { }

	// RVA: 0x3EBA068 Offset: 0x3EBA068 VA: 0x3EBA068
	private void OnClickConfirm() { }

	// RVA: 0x3EBA1AC Offset: 0x3EBA1AC VA: 0x3EBA1AC
	public void .ctor() { }

	// RVA: 0x3EBA294 Offset: 0x3EBA294 VA: 0x3EBA294
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EBA29C Offset: 0x3EBA29C VA: 0x3EBA29C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
