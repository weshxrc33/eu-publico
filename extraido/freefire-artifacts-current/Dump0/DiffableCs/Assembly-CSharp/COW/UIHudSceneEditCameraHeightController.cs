// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditCameraHeightController : UIHudUGCTutorialRestrictionBaseController // TypeDefIndex: 18707
{

	// Fields
	private const uint VISIBILITY_STATE_TUTORIAL_RESTRICTION = 268435456;
	private UIHudSceneEditCameraHeightView m_View; // 0xB8
	private SceneEditAgent m_Agent; // 0xC0
	private uint m_DelayCall; // 0xC8
	private bool m_HasChanged; // 0xCC
	private bool m_ItemPanelPopped; // 0xCD

	// Properties
	public SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x2882C60 Offset: 0x2882C60 VA: 0x2882C60
	public static ResourceID GetResourceID() { }

	// RVA: 0x2882D0C Offset: 0x2882D0C VA: 0x2882D0C
	public SceneEditAgent get_Agent() { }

	// RVA: 0x2882E1C Offset: 0x2882E1C VA: 0x2882E1C
	public void Update() { }

	// RVA: 0x2882FE4 Offset: 0x2882FE4 VA: 0x2882FE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2883420 Offset: 0x2883420 VA: 0x2883420 Slot: 39
	public override void Show() { }

	// RVA: 0x28834C0 Offset: 0x28834C0 VA: 0x28834C0 Slot: 40
	public override void Hide() { }

	// RVA: 0x2883560 Offset: 0x2883560 VA: 0x2883560 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2882E7C Offset: 0x2882E7C VA: 0x2882E7C
	private void UpdateHeightSlider() { }

	// RVA: 0x288362C Offset: 0x288362C VA: 0x288362C
	private void OnHeightSliderChange() { }

	// RVA: 0x28837C0 Offset: 0x28837C0 VA: 0x28837C0
	private void UpdateCamSlider() { }

	// RVA: 0x2883820 Offset: 0x2883820 VA: 0x2883820
	private void OnItemPanelChanged(bool show, bool fold) { }

	// RVA: 0x2883A4C Offset: 0x2883A4C VA: 0x2883A4C
	private void OnHandleSliderDragFinish() { }

	// RVA: 0x2883B70 Offset: 0x2883B70 VA: 0x2883B70
	private void TutorialSlider() { }

	// RVA: 0x2883E78 Offset: 0x2883E78 VA: 0x2883E78
	private void OnItemGenPanelAppear() { }

	// RVA: 0x2883EDC Offset: 0x2883EDC VA: 0x2883EDC
	private void OnItemGenPanelDispear(bool showToggle) { }

	// RVA: 0x288393C Offset: 0x288393C VA: 0x288393C
	private void SetViewState(UIHudSceneEditCameraHeightController.EState state) { }

	// RVA: 0x2883F64 Offset: 0x2883F64 VA: 0x2883F64
	public void .ctor() { }

	// RVA: 0x2883F6C Offset: 0x2883F6C VA: 0x2883F6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2883F74 Offset: 0x2883F74 VA: 0x2883F74
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2883F7C Offset: 0x2883F7C VA: 0x2883F7C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2883F84 Offset: 0x2883F84 VA: 0x2883F84
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 18705
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditCameraHeightController.EState Original = 0;
	public const UIHudSceneEditCameraHeightController.EState ItemPanel = 1;
	public const UIHudSceneEditCameraHeightController.EState ItemGenPanel = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18706
{

	// Fields
	public static readonly UIHudSceneEditCameraHeightController.<>c <>9; // 0x0
	public static Action <>9__20_0; // 0x8

	// Methods

	// RVA: 0x2883F8C Offset: 0x2883F8C VA: 0x2883F8C
	private static void .cctor() { }

	// RVA: 0x2883FF0 Offset: 0x2883FF0 VA: 0x2883FF0
	public void .ctor() { }

	// RVA: 0x2883FF8 Offset: 0x2883FF8 VA: 0x2883FF8
	internal void <TutorialSlider>b__20_0() { }
}
