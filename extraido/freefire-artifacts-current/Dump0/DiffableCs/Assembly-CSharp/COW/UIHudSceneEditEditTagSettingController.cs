// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditEditTagSettingController : UIPopupWindowController // TypeDefIndex: 18717
{

	// Fields
	private UIHudSceneEditTagSettingView m_View; // 0xF0
	private Dictionary<string, UIHudSceneEditTagItemController> m_LibraryDic; // 0xF8
	private Dictionary<string, UIHudSceneEditTagItemController> m_SelectedTagDic; // 0x100
	private List<string> oldSelectedTags; // 0x108
	public OnUpdateTagsDelegate OnUpdateTags; // 0x110
	public const int MAX_SELECTED_TAGS_COUNT = 8;

	// Methods

	// RVA: 0x288974C Offset: 0x288974C VA: 0x288974C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28897F8 Offset: 0x28897F8 VA: 0x28897F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2889A2C Offset: 0x2889A2C VA: 0x2889A2C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2889F8C Offset: 0x2889F8C VA: 0x2889F8C
	public void SetCurrentSelectedTags(List<string> selectedTags) { }

	// RVA: 0x288A530 Offset: 0x288A530 VA: 0x288A530
	public void OnAddTag(SceneEditTagData tag) { }

	// RVA: 0x288A7EC Offset: 0x288A7EC VA: 0x288A7EC
	public void OnRemoveTag(SceneEditTagData tag) { }

	// RVA: 0x288A45C Offset: 0x288A45C VA: 0x288A45C
	private void RefreshEmptyUI() { }

	// RVA: 0x288A9E8 Offset: 0x288A9E8 VA: 0x288A9E8
	private void OnConfirmClick() { }

	// RVA: 0x288AD30 Offset: 0x288AD30 VA: 0x288AD30
	public void .ctor() { }

	// RVA: 0x288AE34 Offset: 0x288AE34 VA: 0x288AE34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x288AE3C Offset: 0x288AE3C VA: 0x288AE3C
	public void <>iFixBaseProxy_OnUIOpen() { }
}
