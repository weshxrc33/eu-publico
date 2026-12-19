// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentUIHighLightReceiver : MonoBehaviour // TypeDefIndex: 18244
{

	// Fields
	private EPresetAgentUIHighLightType m_ItemType; // 0x20
	private UIWidget m_Widget; // 0x28
	private Func<object> m_RuntimeData; // 0x30
	private UIPresetAgentUIHighLightController m_HighLight; // 0x38

	// Properties
	private UIPresetAgentUIHighLightController FetchHightLight { get; }

	// Methods

	// RVA: 0x26C5998 Offset: 0x26C5998 VA: 0x26C5998
	public static void Register(GameObject obj, EPresetAgentUIHighLightType type, UIWidget widget, Func<object> runtimeData) { }

	// RVA: 0x26C5C38 Offset: 0x26C5C38 VA: 0x26C5C38
	public static void UnRegister(GameObject obj) { }

	// RVA: 0x26C6BF0 Offset: 0x26C6BF0 VA: 0x26C6BF0
	private UIPresetAgentUIHighLightController get_FetchHightLight() { }

	// RVA: 0x26C69B8 Offset: 0x26C69B8 VA: 0x26C69B8
	private void Bind(EPresetAgentUIHighLightType itemType, UIWidget widget, Func<object> runtimeData) { }

	// RVA: 0x26C6744 Offset: 0x26C6744 VA: 0x26C6744
	private void UnBind() { }

	// RVA: 0x26C6F00 Offset: 0x26C6F00 VA: 0x26C6F00
	private void OnPresetAgentUIHighLightStateChanged(ChangePresetAgentPinStateContext ctx) { }

	// RVA: 0x26C737C Offset: 0x26C737C VA: 0x26C737C
	private void OnPresetAgentPinMark(PresetAgentPinMarkContext ctx) { }

	// RVA: 0x26C7628 Offset: 0x26C7628 VA: 0x26C7628
	private bool CheckPinMarkValid(EPresetDragInteractableItemType itemType) { }

	// RVA: 0x26C76FC Offset: 0x26C76FC VA: 0x26C76FC
	private bool CheckPinMarkDataValid(uint itemData) { }

	// RVA: 0x26C7954 Offset: 0x26C7954 VA: 0x26C7954
	private object GetRuntimeData() { }

	// RVA: 0x26C7264 Offset: 0x26C7264 VA: 0x26C7264
	private uint GetRuntimeDataToUint() { }

	// RVA: 0x26C79D4 Offset: 0x26C79D4 VA: 0x26C79D4
	public void .ctor() { }
}
