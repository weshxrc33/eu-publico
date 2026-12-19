// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWorkshopMapFeedbackController : UIPopupWindowController // TypeDefIndex: 23921
{

	// Fields
	private readonly List<UIToggleButton> m_TypeOptions; // 0xF0
	private readonly Dictionary<UIToggleButton, MapFeedbackTypeViewData> m_TypeDataMap; // 0xF8
	private UIWorkshopMapFeedbackView m_View; // 0x100
	private UIModelSceneEdit m_Model; // 0x108
	private SceneEditSlotInfo m_Info; // 0x110
	private MapFeedbackTypeViewData m_SelectedType; // 0x118
	private EUGCScene m_Source; // 0x120
	private Color m_SubmitEnabledColor; // 0x124
	private bool m_CanSubmit; // 0x134
	private bool m_IsSubmitting; // 0x135
	private Action m_OnSubmitSuccess; // 0x138

	// Methods

	// RVA: 0x41DAED8 Offset: 0x41DAED8 VA: 0x41DAED8
	public static ResourceID GetResourceID() { }

	// RVA: 0x41DAF84 Offset: 0x41DAF84 VA: 0x41DAF84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41DBE3C Offset: 0x41DBE3C VA: 0x41DBE3C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x41DC184 Offset: 0x41DC184 VA: 0x41DC184
	public void SetInfoData(SceneEditSlotInfo info, EUGCScene source, Action onSubmitSuccess) { }

	// RVA: 0x41DB5EC Offset: 0x41DB5EC VA: 0x41DB5EC
	private void RebuildTypeOptions() { }

	// RVA: 0x41DC7D0 Offset: 0x41DC7D0 VA: 0x41DC7D0
	private void OnTypeOptionSelected(UIToggleButton selectedOption) { }

	// RVA: 0x41DC524 Offset: 0x41DC524 VA: 0x41DC524
	private void SelectTypeOption(UIToggleButton selectedOption) { }

	// RVA: 0x41DC83C Offset: 0x41DC83C VA: 0x41DC83C
	private void OnDescriptionChanged() { }

	// RVA: 0x41DC8A4 Offset: 0x41DC8A4 VA: 0x41DC8A4
	private void OnDescriptionLostFocus() { }

	// RVA: 0x41DC904 Offset: 0x41DC904 VA: 0x41DC904
	private void ApplyEmojiFilterToDescription() { }

	// RVA: 0x41DC9D0 Offset: 0x41DC9D0 VA: 0x41DC9D0
	private static string SanitizeDescription(string text) { }

	// RVA: 0x41DB46C Offset: 0x41DB46C VA: 0x41DB46C
	private void RefreshCharacterCount() { }

	// RVA: 0x41DC290 Offset: 0x41DC290 VA: 0x41DC290
	private void RefreshSubmitState() { }

	// RVA: 0x41DCAB8 Offset: 0x41DCAB8 VA: 0x41DCAB8
	private void OnSubmitClick() { }

	// RVA: 0x41DD0B8 Offset: 0x41DD0B8 VA: 0x41DD0B8
	private void OnSubmitFinished(MapFeedbackSubmitResult result, Action successCallback) { }

	// RVA: 0x41DD040 Offset: 0x41DD040 VA: 0x41DD040
	private static void NotifySubmitSuccess(Action successCallback) { }

	// RVA: 0x41DD29C Offset: 0x41DD29C VA: 0x41DD29C
	public void .ctor() { }

	// RVA: 0x41DD37C Offset: 0x41DD37C VA: 0x41DD37C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41DD384 Offset: 0x41DD384 VA: 0x41DD384
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 23920
{

	// Fields
	public UIWorkshopMapFeedbackController <>4__this; // 0x10
	public Action successCallback; // 0x18

	// Methods

	// RVA: 0x41DD038 Offset: 0x41DD038 VA: 0x41DD038
	public void .ctor() { }

	// RVA: 0x41DD38C Offset: 0x41DD38C VA: 0x41DD38C
	internal void <OnSubmitClick>b__0(MapFeedbackSubmitResult result) { }
}
