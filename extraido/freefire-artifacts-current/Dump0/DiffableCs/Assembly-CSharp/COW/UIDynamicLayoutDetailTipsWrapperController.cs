// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDynamicLayoutDetailTipsWrapperController : UIPopupWindowController // TypeDefIndex: 16471
{

	// Fields
	private UIRoot m_CachedRootInCurrentScene; // 0xF0
	private UIDynamicLayoutDetailTipsWrapperView m_View; // 0xF8
	private IDynamicLayoutDetailTipsContent m_Content; // 0x100

	// Properties
	private UIRoot RootInCurrentScene { get; }

	// Methods

	// RVA: 0x1DB0D84 Offset: 0x1DB0D84 VA: 0x1DB0D84
	private UIRoot get_RootInCurrentScene() { }

	// RVA: 0x1DB0EB0 Offset: 0x1DB0EB0 VA: 0x1DB0EB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DB0F54 Offset: 0x1DB0F54 VA: 0x1DB0F54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DB11D8 Offset: 0x1DB11D8 VA: 0x1DB11D8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1DB1230 Offset: 0x1DB1230 VA: 0x1DB1230
	private static void ContentTypeCheck(Type contentControllerType) { }

	// RVA: 0x1DB13D0 Offset: 0x1DB13D0 VA: 0x1DB13D0
	private void OpenContentController(Type contentControllerType) { }

	// RVA: 0x1DB1504 Offset: 0x1DB1504 VA: 0x1DB1504
	private void PopulateContent(object contentViewData) { }

	// RVA: 0x1DB1600 Offset: 0x1DB1600 VA: 0x1DB1600
	private void RebuildLayout() { }

	// RVA: 0x1DB1708 Offset: 0x1DB1708 VA: 0x1DB1708
	private void SetTweenToEnd() { }

	// RVA: 0x1DB1788 Offset: 0x1DB1788 VA: 0x1DB1788
	private void PlayTween() { }

	// RVA: 0x1DB1810 Offset: 0x1DB1810 VA: 0x1DB1810
	private void ResetPosition(Vector3 targetWorldPosition, bool screenClippingCheck) { }

	// RVA: 0x1DB1AB0 Offset: 0x1DB1AB0 VA: 0x1DB1AB0
	private void OnMaskClicked() { }

	// RVA: 0x1DB10DC Offset: 0x1DB10DC VA: 0x1DB10DC
	private void AddEventDelegates() { }

	// RVA: 0x1DB1B0C Offset: 0x1DB1B0C VA: 0x1DB1B0C
	public void LoadWrappedContent(Type contentControllerType) { }

	// RVA: -1 Offset: -1
	public void LoadWrappedContent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF228 Offset: 0x79CF228 VA: 0x79CF228
	|-UIDynamicLayoutDetailTipsWrapperController.LoadWrappedContent<object>
	*/

	// RVA: 0x1DB1BC8 Offset: 0x1DB1BC8 VA: 0x1DB1BC8
	public void Populate(Vector3 targetWorldPosition, object contentViewData, bool screenClippingCheck) { }

	// RVA: 0x1DB1CF0 Offset: 0x1DB1CF0 VA: 0x1DB1CF0
	public void .ctor() { }

	// RVA: 0x1DB1CF8 Offset: 0x1DB1CF8 VA: 0x1DB1CF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DB1D00 Offset: 0x1DB1D00 VA: 0x1DB1D00
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
