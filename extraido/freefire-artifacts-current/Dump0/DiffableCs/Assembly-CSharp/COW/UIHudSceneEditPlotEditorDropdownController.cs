// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorDropdownController : UIBaseController // TypeDefIndex: 18780
{

	// Fields
	private UIHudSceneEditPlotEditorDropdownView m_View; // 0xB0
	private List<UIHudSceneEditPlotEditorDropdownController.OptionItem> m_Options; // 0xB8
	private List<UIHudSceneEditPlotEditorDropdownItemController> m_Controllers; // 0xC0
	private EventDelegate.Callback m_OnRefreshOptions; // 0xC8
	private bool m_NeedModifyWidth; // 0xD0
	private float m_ModifyWidth; // 0xD4
	private UIHudSceneEditPlotEditorDropdownController.EState m_State; // 0xD8

	// Methods

	// RVA: 0x28DF238 Offset: 0x28DF238 VA: 0x28DF238
	public static ResourceID GetResourceID() { }

	// RVA: 0x28DF2E4 Offset: 0x28DF2E4 VA: 0x28DF2E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28DF61C Offset: 0x28DF61C VA: 0x28DF61C
	public void ClearOptions() { }

	// RVA: 0x28DF6CC Offset: 0x28DF6CC VA: 0x28DF6CC
	public void AddOption(string content, EventDelegate.Callback callback, UIHudSceneEditPlotEditorDropdownItemController.EOptionType optionType = 0) { }

	// RVA: 0x28DF858 Offset: 0x28DF858 VA: 0x28DF858
	public void SelectOption(string option) { }

	// RVA: 0x28DFA00 Offset: 0x28DFA00 VA: 0x28DFA00
	public void ShowLabel(string text) { }

	// RVA: 0x28DFA7C Offset: 0x28DFA7C VA: 0x28DFA7C
	public void SetOnRefreshOptions(EventDelegate.Callback callback) { }

	// RVA: 0x28DFAEC Offset: 0x28DFAEC VA: 0x28DFAEC
	public void ModifyWidth(float width) { }

	// RVA: 0x28DFD3C Offset: 0x28DFD3C VA: 0x28DFD3C
	public void Unexpand() { }

	// RVA: 0x28E04E0 Offset: 0x28E04E0 VA: 0x28E04E0
	private void OnBtnClick() { }

	// RVA: 0x28DFDB4 Offset: 0x28DFDB4 VA: 0x28DFDB4
	private void ChangeState() { }

	// RVA: 0x28E0B70 Offset: 0x28E0B70 VA: 0x28E0B70
	public void .ctor() { }

	// RVA: 0x28E0C7C Offset: 0x28E0C7C VA: 0x28E0C7C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class OptionItem // TypeDefIndex: 18777
{

	// Fields
	public string Content; // 0x10
	public EventDelegate.Callback Callback; // 0x18
	public UIHudSceneEditPlotEditorDropdownItemController.EOptionType OptionType; // 0x20

	// Methods

	// RVA: 0x28DF850 Offset: 0x28DF850 VA: 0x28DF850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 18778
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorDropdownController.EState Unexpand = 0;
	public const UIHudSceneEditPlotEditorDropdownController.EState Expand = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 18779
{

	// Fields
	public UIHudSceneEditPlotEditorDropdownController.OptionItem option; // 0x10
	public UIHudSceneEditPlotEditorDropdownController <>4__this; // 0x18

	// Methods

	// RVA: 0x28E0540 Offset: 0x28E0540 VA: 0x28E0540
	public void .ctor() { }

	// RVA: 0x28E0C84 Offset: 0x28E0C84 VA: 0x28E0C84
	internal void <ChangeState>b__0() { }
}
