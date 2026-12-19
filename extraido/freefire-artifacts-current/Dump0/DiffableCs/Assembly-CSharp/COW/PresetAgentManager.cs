// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentManager : SingletonModule<PresetAgentManager> // TypeDefIndex: 18240
{

	// Fields
	public bool TriggerAutoPrompt; // 0x12

	// Methods

	// RVA: 0x26C5134 Offset: 0x26C5134 VA: 0x26C5134 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x26C51E0 Offset: 0x26C51E0 VA: 0x26C51E0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x26C5240 Offset: 0x26C5240 VA: 0x26C5240 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x26C52A0 Offset: 0x26C52A0 VA: 0x26C52A0
	public void RegisterPresetAgentPinReceiver(GameObject obj, EPresetDragInteractableItemType itemType, Func<object> runtimeData, Action onPinHoverInAction, Action onPinHoverOutAction) { }

	// RVA: 0x26C55FC Offset: 0x26C55FC VA: 0x26C55FC
	public void UnRegisterPresetAgentPinReceiver(GameObject obj) { }

	// RVA: 0x26C5880 Offset: 0x26C5880 VA: 0x26C5880
	public void RegisterPresetAgentUIHighLightReceiver(GameObject obj, EPresetAgentUIHighLightType itemType, UIWidget widget, Func<object> runtimeData) { }

	// RVA: 0x26C5B54 Offset: 0x26C5B54 VA: 0x26C5B54
	public void UnRegisterPresetAgentUIHighLightReceiver(GameObject obj) { }

	// RVA: 0x26C5D9C Offset: 0x26C5D9C VA: 0x26C5D9C
	public int GetPresetAgentPinReceiverPriority(PresetAgentPinMarkReceiver receiver) { }

	[IDTag(1)]
	// RVA: 0x26C5F54 Offset: 0x26C5F54 VA: 0x26C5F54
	public bool CheckIsScrollRegion(PresetAgentPinMarkReceiver receiver) { }

	[IDTag(0)]
	// RVA: 0x26C60D0 Offset: 0x26C60D0 VA: 0x26C60D0
	public bool CheckIsScrollRegion(EPresetDragInteractableItemType itemType) { }

	// RVA: 0x26C6140 Offset: 0x26C6140 VA: 0x26C6140
	public void .ctor() { }

	// RVA: 0x26C6198 Offset: 0x26C6198 VA: 0x26C6198
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
