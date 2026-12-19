// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditConfirmWndController : UIPopupWindowController // TypeDefIndex: 18712
{

	// Fields
	private UIHudSceneEditConfirmWndView m_View; // 0xF0
	private SceneEditAgent agent; // 0xF8
	private Action fnApplyCallback; // 0x100
	private Action fnCancelCallback; // 0x108
	private BNOIPMIBMLF m_CurrentGame; // 0x110
	private ESceneEditConfrmWndType m_WndType; // 0x118
	private UIModelSceneEdit m_ModelSceneEdit; // 0x120
	private EWorkshop.UnlockSlotCostType m_CostType; // 0x128
	private uint m_CostCnt; // 0x12C
	private bool m_IsShareGen; // 0x130
	private EWorkshop.SlotType m_SlotType; // 0x134
	private uint m_SlotId; // 0x138
	private NDBAPALGBFN m_GameMode; // 0x13C
	private bool m_exportingData; // 0x140
	private NEFHMBFIPBK m_EntityAttributeItem; // 0x148
	private int m_EntityAttributeItemIndex; // 0x150

	// Properties
	private SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x2885AAC Offset: 0x2885AAC VA: 0x2885AAC
	private SceneEditAgent get_Agent() { }

	// RVA: 0x2885BBC Offset: 0x2885BBC VA: 0x2885BBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2885C68 Offset: 0x2885C68 VA: 0x2885C68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28860AC Offset: 0x28860AC VA: 0x28860AC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2886118 Offset: 0x2886118 VA: 0x2886118
	public void SetWndType(ESceneEditConfrmWndType type, UiHudSceneeditConfirmWndContext ctx) { }

	// RVA: 0x2886BD8 Offset: 0x2886BD8 VA: 0x2886BD8
	private void UpdateLocText(string titleKey, string mainKey, string warnKey, string btnConfirmKey, string btnCancelKey) { }

	// RVA: 0x2886E0C Offset: 0x2886E0C VA: 0x2886E0C
	private void ProcessOnUnlockSlot() { }

	// RVA: 0x2887320 Offset: 0x2887320 VA: 0x2887320
	private void OnClickCancelBtn() { }

	// RVA: 0x28874C0 Offset: 0x28874C0 VA: 0x28874C0
	private void OnClickApplyBtn() { }

	// RVA: 0x2887538 Offset: 0x2887538 VA: 0x2887538
	private void OnConfirmDelAttribute() { }

	// RVA: 0x2887680 Offset: 0x2887680 VA: 0x2887680
	private void OnConfirmSave() { }

	// RVA: 0x2887830 Offset: 0x2887830 VA: 0x2887830
	private void OnConfirmNotSave() { }

	// RVA: 0x28879F4 Offset: 0x28879F4 VA: 0x28879F4
	private void OnConfirmApply() { }

	// RVA: 0x2887B04 Offset: 0x2887B04 VA: 0x2887B04
	private void OnConfirmUpload() { }

	// RVA: 0x2887C14 Offset: 0x2887C14 VA: 0x2887C14
	private void OnConfirmUnlockSlot() { }

	// RVA: 0x2887F34 Offset: 0x2887F34 VA: 0x2887F34
	private void OnConfirmShare() { }

	// RVA: 0x2888044 Offset: 0x2888044 VA: 0x2888044
	private void OnConfirmDel() { }

	// RVA: 0x2888154 Offset: 0x2888154 VA: 0x2888154
	private void OnConfirmCleanScene() { }

	// RVA: 0x2887398 Offset: 0x2887398 VA: 0x2887398
	private void OnCloseWnd() { }

	// RVA: 0x2888274 Offset: 0x2888274 VA: 0x2888274
	public void .ctor() { }

	// RVA: 0x288827C Offset: 0x288827C VA: 0x288827C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2888284 Offset: 0x2888284 VA: 0x2888284
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 18711
{

	// Fields
	public UIHudSceneEditConfirmWndController <>4__this; // 0x10
	public uint slotId; // 0x18

	// Methods

	// RVA: 0x2887828 Offset: 0x2887828 VA: 0x2887828
	public void .ctor() { }

	// RVA: 0x288828C Offset: 0x288828C VA: 0x288828C
	internal void <OnConfirmSave>b__0(bool result) { }
}
