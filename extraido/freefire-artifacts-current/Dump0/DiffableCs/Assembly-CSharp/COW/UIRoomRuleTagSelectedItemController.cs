// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomRuleTagSelectedItemController : UIBaseController // TypeDefIndex: 23369
{

	// Fields
	private UIRoomRuleTagSelectedItemView m_View; // 0xB0
	private UIInput m_Input; // 0xB8
	private UIWidget m_RemoveWidget; // 0xC0
	private BoxCollider m_TagCollider; // 0xC8
	private Action m_OnRemove; // 0xD0
	private Action m_OnEdit; // 0xD8
	private Action m_OnSubmit; // 0xE0
	private Action m_OnChange; // 0xE8
	private string m_SystemTagText; // 0xF0

	// Properties
	public string InputValue { get; }

	// Methods

	// RVA: 0x3F3A558 Offset: 0x3F3A558 VA: 0x3F3A558
	public string get_InputValue() { }

	// RVA: 0x3F439E8 Offset: 0x3F439E8 VA: 0x3F439E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F43A9C Offset: 0x3F43A9C VA: 0x3F43A9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F391EC Offset: 0x3F391EC VA: 0x3F391EC
	public void SetData(string text, ERoomPresetTagColor color, Action onRemove, Action onEdit) { }

	// RVA: 0x3F39D84 Offset: 0x3F39D84 VA: 0x3F39D84
	public void BeginEdit(string text, Action onSubmit, Action onChange, bool isSystemTag = false) { }

	// RVA: 0x3F39D18 Offset: 0x3F39D18 VA: 0x3F39D18
	public void FocusInput() { }

	// RVA: 0x3F3A4A4 Offset: 0x3F3A4A4 VA: 0x3F3A4A4
	public void EndEdit() { }

	// RVA: 0x3F43E98 Offset: 0x3F43E98 VA: 0x3F43E98
	public void RefreshLayout() { }

	// RVA: 0x3F440A4 Offset: 0x3F440A4 VA: 0x3F440A4
	private void OnBtnTag() { }

	// RVA: 0x3F44150 Offset: 0x3F44150 VA: 0x3F44150
	private void OnInputSubmit() { }

	// RVA: 0x3F441C4 Offset: 0x3F441C4 VA: 0x3F441C4
	private void OnInputChange() { }

	// RVA: 0x3F4433C Offset: 0x3F4433C VA: 0x3F4433C
	private void OnBtnRemove() { }

	// RVA: 0x3F443B8 Offset: 0x3F443B8 VA: 0x3F443B8
	public void .ctor() { }

	// RVA: 0x3F44440 Offset: 0x3F44440 VA: 0x3F44440
	public void <>iFixBaseProxy_OnUIInit() { }
}
