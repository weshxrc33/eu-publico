// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SnowOwlSpineGo : WL26SYSSpineGo // TypeDefIndex: 15578
{

	// Fields
	private Transform m_AttachmentPoint; // 0xF8
	private Transform m_Child; // 0x100
	private bool isIdle; // 0x108
	private const string SNOWOWL_APPEAR_ANIMATION = "Owl_Enter";
	private const string SNOWOWL_APPEAR_FAST_ANIMATION = "Owl_Enter_Fast";
	private const string SNOWOWL_IDLE_ANIMATION = "Owl_Catch_Idle";
	private const string SNOWOWL_DISAPPEAR_ANIMATION = "Owl_Out";
	private const string SNOWOWL_DISAPPEAR_FAST_ANIMATION = "Owl_Out_Fast";
	private const int APPEAR_FRAME_COUNT = 75;
	private const int APPEAR_CATCH_FRAME = 45;
	private const int APPEAR_FAST_FRAME_COUNT = 35;
	private const int APPEAR_FAST_CATCH_FRAME = 20;
	private const int DISAPPEAR_FRAME_COUNT = 100;
	private const int DISAPPEAR_RELEASE_FRAME = 5;
	private const int DISAPPEAR_FAST_FRAME_COUNT = 50;
	private const int DISAPPEAR_FAST_RELEASE_FRAME = 3;
	private uint m_DelayKey; // 0x10C
	private uint m_DisappearDelayKey; // 0x110

	// Methods

	// RVA: 0x1A0A60C Offset: 0x1A0A60C VA: 0x1A0A60C
	public void .ctor() { }

	// RVA: 0x1A0A61C Offset: 0x1A0A61C VA: 0x1A0A61C Slot: 6
	protected override void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A0A970 Offset: 0x1A0A970 VA: 0x1A0A970 Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A0AAD4 Offset: 0x1A0AAD4 VA: 0x1A0AAD4
	public float PlayAppearAnimation(bool fast, out float catchDelay) { }

	// RVA: 0x1A0ADA0 Offset: 0x1A0ADA0 VA: 0x1A0ADA0
	public float PlayDisappearAnimation(bool fast, out float releaseDelay) { }

	// RVA: 0x1A0ACFC Offset: 0x1A0ACFC VA: 0x1A0ACFC
	private float GetFrameDelay(float duration, int frameCount, int targetFrame) { }

	// RVA: 0x1A0AFA4 Offset: 0x1A0AFA4 VA: 0x1A0AFA4
	public void PlayIdleAnimation() { }

	// RVA: 0x1A0B05C Offset: 0x1A0B05C VA: 0x1A0B05C
	public void Link(Transform child) { }

	// RVA: 0x1A0B148 Offset: 0x1A0B148 VA: 0x1A0B148
	public void Unlink(Transform parent) { }

	// RVA: 0x1A0A74C Offset: 0x1A0A74C VA: 0x1A0A74C
	private void ApplyLink() { }

	// RVA: 0x1A0B280 Offset: 0x1A0B280 VA: 0x1A0B280
	private bool IsChildAttached() { }

	// RVA: 0x1A0B46C Offset: 0x1A0B46C VA: 0x1A0B46C Slot: 9
	public override void SetPosition(Vector3 position) { }

	// RVA: 0x1A0B5E4 Offset: 0x1A0B5E4 VA: 0x1A0B5E4
	public void AddDelay(float delay, Action callback) { }

	// RVA: 0x1A0B7A4 Offset: 0x1A0B7A4 VA: 0x1A0B7A4
	public void SetDisappearDelay(float delay, Action callback) { }

	// RVA: 0x1A0A9E0 Offset: 0x1A0A9E0 VA: 0x1A0A9E0
	public void CancelDelay() { }

	// RVA: 0x1A0B964 Offset: 0x1A0B964 VA: 0x1A0B964
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(Object P0, Transform P1) { }

	// RVA: 0x1A0B968 Offset: 0x1A0B968 VA: 0x1A0B968
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x1A0B96C Offset: 0x1A0B96C VA: 0x1A0B96C
	public void <>iFixBaseProxy_SetPosition(Vector3 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 15576
{

	// Fields
	public SnowOwlSpineGo <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x1A0B79C Offset: 0x1A0B79C VA: 0x1A0B79C
	public void .ctor() { }

	// RVA: 0x1A0B970 Offset: 0x1A0B970 VA: 0x1A0B970
	internal void <AddDelay>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 15577
{

	// Fields
	public SnowOwlSpineGo <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x1A0B95C Offset: 0x1A0B95C VA: 0x1A0B95C
	public void .ctor() { }

	// RVA: 0x1A0B9A4 Offset: 0x1A0B9A4 VA: 0x1A0B9A4
	internal void <SetDisappearDelay>b__0() { }
}
