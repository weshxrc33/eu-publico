// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCTutorialTaskHintController : UIBaseController // TypeDefIndex: 22205
{

	// Fields
	private UIHudUGCTutorialTaskHintView m_View; // 0xB0
	private string m_CurrentHint; // 0xB8
	private UIGroupWaitingDropItem m_DragDropItem; // 0xC0
	private const float COLLIDER_SIZE_EPSILON = 0.5;
	private const float UI_EFFECT_INSET_X = 10;
	private const float UI_EFFECT_INSET_Y = 6;
	private static readonly Vector2 DEFAULT_HINT_POSITION; // 0x0
	public const int TASK_HINT_PANEL_DEPTH = 995;

	// Properties
	public UIHudUGCTutorialTaskHintView View { get; }
	public string CurrentHint { get; }

	// Methods

	// RVA: 0x39B4058 Offset: 0x39B4058 VA: 0x39B4058
	public static ResourceID GetResourceID() { }

	// RVA: 0x39B410C Offset: 0x39B410C VA: 0x39B410C
	public UIHudUGCTutorialTaskHintView get_View() { }

	// RVA: 0x39B416C Offset: 0x39B416C VA: 0x39B416C
	public string get_CurrentHint() { }

	// RVA: 0x39B41CC Offset: 0x39B41CC VA: 0x39B41CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39B50DC Offset: 0x39B50DC VA: 0x39B50DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39B5170 Offset: 0x39B5170 VA: 0x39B5170
	private void Update() { }

	// RVA: 0x39B57D4 Offset: 0x39B57D4 VA: 0x39B57D4
	public void SetHint(string hint) { }

	// RVA: 0x39B5844 Offset: 0x39B5844 VA: 0x39B5844
	private void OnTaskHintChanged(string hint, bool isTaskComplete) { }

	// RVA: 0x39B48D0 Offset: 0x39B48D0 VA: 0x39B48D0
	private void ApplyHint(string hint, bool isTaskComplete) { }

	// RVA: 0x39B5064 Offset: 0x39B5064 VA: 0x39B5064
	private void SetTaskCompleteVisualVisible(bool visible) { }

	// RVA: 0x39B5AD0 Offset: 0x39B5AD0 VA: 0x39B5AD0
	private void SetUIEffectVisible(bool visible) { }

	// RVA: 0x39B5BF8 Offset: 0x39B5BF8 VA: 0x39B5BF8
	private void SetBGMaskVisible(bool visible) { }

	// RVA: 0x39B46A8 Offset: 0x39B46A8 VA: 0x39B46A8
	private void ApplyPanelDepth(int depth) { }

	// RVA: 0x39B58C8 Offset: 0x39B58C8 VA: 0x39B58C8
	private void SetHintPanelVisible(bool visible) { }

	// RVA: 0x39B5D64 Offset: 0x39B5D64 VA: 0x39B5D64 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x39B4BB8 Offset: 0x39B4BB8 VA: 0x39B4BB8
	private void ApplyDefaultPosition() { }

	// RVA: 0x39B4E28 Offset: 0x39B4E28 VA: 0x39B4E28
	private void InitDrag() { }

	// RVA: 0x39B5E20 Offset: 0x39B5E20 VA: 0x39B5E20
	private Vector2 GetBound() { }

	// RVA: 0x39B54F8 Offset: 0x39B54F8 VA: 0x39B54F8
	private void RefreshUIEffectScale() { }

	// RVA: 0x39B51D8 Offset: 0x39B51D8 VA: 0x39B51D8
	private void RefreshDragColliderAndBound() { }

	// RVA: 0x39B5F60 Offset: 0x39B5F60 VA: 0x39B5F60
	public void .ctor() { }

	// RVA: 0x39B5FE8 Offset: 0x39B5FE8 VA: 0x39B5FE8
	private static void .cctor() { }

	// RVA: 0x39B603C Offset: 0x39B603C VA: 0x39B603C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39B6044 Offset: 0x39B6044 VA: 0x39B6044
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x39B604C Offset: 0x39B604C VA: 0x39B604C
	public ResourceID <>iFixBaseProxy_GetResID() { }
}
