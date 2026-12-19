// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class PresetAgentPinMarkReceiver : MonoBehaviour // TypeDefIndex: 18242
{

	// Fields
	private EPresetDragInteractableItemType m_DragInteractableItemType; // 0x20
	private Func<object> m_GetRuntimeData; // 0x28
	private Action m_OnPinHoverInAction; // 0x30
	private Action m_OnPinHoverOutAction; // 0x38

	// Properties
	public EPresetDragInteractableItemType DragInteractableItemType { get; }

	// Methods

	// RVA: 0x26C53D4 Offset: 0x26C53D4 VA: 0x26C53D4
	public static void Register(GameObject obj, EPresetDragInteractableItemType itemType, Func<object> runtimeData, Action onPinHoverInAction, Action onPinHoverOutAction) { }

	// RVA: 0x26C56E0 Offset: 0x26C56E0 VA: 0x26C56E0
	public static void UnRegister(GameObject obj) { }

	// RVA: 0x26C5EF4 Offset: 0x26C5EF4 VA: 0x26C5EF4
	public EPresetDragInteractableItemType get_DragInteractableItemType() { }

	// RVA: 0x26C6264 Offset: 0x26C6264 VA: 0x26C6264
	private void Bind(EPresetDragInteractableItemType itemType, Func<object> runtimeData, Action onPinHoverInAction, Action onPinHoverOutAction) { }

	// RVA: 0x26C61F8 Offset: 0x26C61F8 VA: 0x26C61F8
	private void UnBind() { }

	// RVA: 0x26C6328 Offset: 0x26C6328 VA: 0x26C6328
	public void OnPinMark() { }

	// RVA: 0x26C64C8 Offset: 0x26C64C8 VA: 0x26C64C8
	public object GetRuntimeData() { }

	// RVA: 0x26C65D8 Offset: 0x26C65D8 VA: 0x26C65D8
	public uint GetRuntimeDataToUint() { }

	// RVA: 0x26C66AC Offset: 0x26C66AC VA: 0x26C66AC
	public void OnPinHoverIn() { }

	// RVA: 0x26C6548 Offset: 0x26C6548 VA: 0x26C6548
	public void OnPinHoverOut() { }

	// RVA: 0x26C673C Offset: 0x26C673C VA: 0x26C673C
	public void .ctor() { }
}
