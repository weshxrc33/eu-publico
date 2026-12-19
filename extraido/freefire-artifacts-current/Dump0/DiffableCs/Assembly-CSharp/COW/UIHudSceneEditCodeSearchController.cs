// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditCodeSearchController : UIPopupWindowController // TypeDefIndex: 18709
{

	// Fields
	private UIHudSceneEditCodeSearchView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private SceneEditSlotInfo m_SlotInfo; // 0x100
	private uint m_SlotID; // 0x108

	// Methods

	// RVA: 0x2884DD8 Offset: 0x2884DD8 VA: 0x2884DD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2884E84 Offset: 0x2884E84 VA: 0x2884E84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28852C0 Offset: 0x28852C0 VA: 0x28852C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2885408 Offset: 0x2885408 VA: 0x2885408
	private void OnReportBtnClick() { }

	// RVA: 0x2885584 Offset: 0x2885584 VA: 0x2885584
	private void OnPreviewBtnClick() { }

	// RVA: 0x288560C Offset: 0x288560C VA: 0x288560C
	private void OnSubscribeBtnClick() { }

	// RVA: 0x2885688 Offset: 0x2885688 VA: 0x2885688
	private void OnEnterPreviewMode(bool enter) { }

	// RVA: 0x28856F8 Offset: 0x28856F8 VA: 0x28856F8
	public void SetUIData(SceneEditSlotInfo info, uint id, bool gmMode = false) { }

	// RVA: 0x28859A0 Offset: 0x28859A0 VA: 0x28859A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28859A8 Offset: 0x28859A8 VA: 0x28859A8
	private void <SetUIData>b__11_0() { }

	// RVA: 0x2885A9C Offset: 0x2885A9C VA: 0x2885A9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2885AA4 Offset: 0x2885AA4 VA: 0x2885AA4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
