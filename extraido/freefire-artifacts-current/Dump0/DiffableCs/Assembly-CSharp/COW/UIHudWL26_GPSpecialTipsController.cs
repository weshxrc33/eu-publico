// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWL26_GPSpecialTipsController : UIBaseController, IScheduledNotification // TypeDefIndex: 24080
{

	// Fields
	private const float Type3AnimationHoldTime = 0.5;
	private UIHudWL26_GPSpecialTipsView m_View; // 0xB0
	private UIHudWL26_GPSpecialTipsViewData m_ViewData; // 0xB8
	private readonly List<VisualInstanceHolder> m_UIFXHolders; // 0xC0
	private UITimeLabelHelper m_TimeLabelHelper; // 0xC8
	private Color m_TimeLabelNormalColor; // 0xD0
	private AnimationState m_Type3AnimationHoldState; // 0xE0
	private MeshFilter m_Type3GlowMeshFilter; // 0xE8
	private Mesh m_Type3GlowOriginalMesh; // 0xF0
	private Mesh m_Type3GlowMesh; // 0xF8
	private const int m_Type2UIFXReferenceWidth = 396;
	private const int m_Type3UIFXReferenceWidth = 362;
	private const float m_Type3GlowBorderUV = 0.25;
	private const float m_Type3GlowEdgeOutset = 6;

	// Methods

	// RVA: 0x426EBDC Offset: 0x426EBDC VA: 0x426EBDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x426EC90 Offset: 0x426EC90 VA: 0x426EC90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x426EE90 Offset: 0x426EE90 VA: 0x426EE90
	private void SetupDefaultState() { }

	// RVA: 0x426F334 Offset: 0x426F334 VA: 0x426F334 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x426F3A0 Offset: 0x426F3A0 VA: 0x426F3A0
	private void Update() { }

	// RVA: 0x426F424 Offset: 0x426F424 VA: 0x426F424
	private void LateUpdate() { }

	// RVA: 0x426F50C Offset: 0x426F50C VA: 0x426F50C Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x426FC08 Offset: 0x426FC08 VA: 0x426FC08
	private static AnimationState PlayAnimation(Animation animation) { }

	// RVA: 0x426FD5C Offset: 0x426FD5C VA: 0x426FD5C
	private void PlayType3UIFX(ResourceID uiFXResID) { }

	// RVA: 0x4270024 Offset: 0x4270024 VA: 0x4270024
	private void ResizeType3Glow(GameObject instance) { }

	// RVA: 0x426FE90 Offset: 0x426FE90 VA: 0x426FE90
	private void PlayUIFX(ResourceID uiFXResID, Transform parent, VisualInstanceHolder.OnInstanceAttached callback) { }

	// RVA: 0x426F068 Offset: 0x426F068 VA: 0x426F068
	private void ReleaseUIFX() { }

	// RVA: 0x4270870 Offset: 0x4270870 VA: 0x4270870 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x42708EC Offset: 0x42708EC VA: 0x42708EC
	public void .ctor() { }

	// RVA: 0x42709A8 Offset: 0x42709A8 VA: 0x42709A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42709B0 Offset: 0x42709B0 VA: 0x42709B0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 24079
{

	// Fields
	public UIHudWL26_GPSpecialTipsController <>4__this; // 0x10
	public ResourceID uiFXResID; // 0x18

	// Methods

	// RVA: 0x427001C Offset: 0x427001C VA: 0x427001C
	public void .ctor() { }

	// RVA: 0x42709B8 Offset: 0x42709B8 VA: 0x42709B8
	internal void <PlayType3UIFX>b__0(GameObject instance) { }
}
