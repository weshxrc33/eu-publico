// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEscortBossNameController : UIBaseController // TypeDefIndex: 21352
{

	// Fields
	private UIHudEscortBossNameView m_View; // 0xB0
	private Camera m_FollowCamera; // 0xB8
	private Camera m_UICamera; // 0xC0
	private StringBuilder m_Distance; // 0xC8
	private int m_PrevDistance; // 0xD0
	private float viewPortBoundary; // 0xD4
	private LevelEscortMatchBoss m_Boss; // 0xD8
	private const float ARROW_ICON_HALF_SIZE = 21;

	// Methods

	// RVA: 0x34F21B8 Offset: 0x34F21B8 VA: 0x34F21B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F2264 Offset: 0x34F2264 VA: 0x34F2264 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F292C Offset: 0x34F292C VA: 0x34F292C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34F2B90 Offset: 0x34F2B90 VA: 0x34F2B90
	private void InitCamera() { }

	// RVA: 0x34F2D84 Offset: 0x34F2D84 VA: 0x34F2D84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34F2FFC Offset: 0x34F2FFC VA: 0x34F2FFC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34F3060 Offset: 0x34F3060 VA: 0x34F3060
	private void OnWheelHPChanged(int value) { }

	// RVA: 0x34F31FC Offset: 0x34F31FC VA: 0x34F31FC
	private void OnBodyHPChanged(int value) { }

	// RVA: 0x34F3398 Offset: 0x34F3398 VA: 0x34F3398
	private void OnVehicleStateChanged() { }

	// RVA: 0x34F2818 Offset: 0x34F2818 VA: 0x34F2818
	private void UpdateRepairStatus() { }

	// RVA: 0x34F30C8 Offset: 0x34F30C8 VA: 0x34F30C8
	private void UpdateWheelHPUI() { }

	// RVA: 0x34F3264 Offset: 0x34F3264 VA: 0x34F3264
	private void UpdateBodyHPUI() { }

	// RVA: 0x34F33F8 Offset: 0x34F33F8 VA: 0x34F33F8
	private void SetContainerActive(bool active) { }

	// RVA: 0x34F3474 Offset: 0x34F3474 VA: 0x34F3474
	public void BindTarget(LevelEscortMatchBoss boss) { }

	// RVA: 0x34F34F4 Offset: 0x34F34F4 VA: 0x34F34F4
	private void LateUpdate() { }

	// RVA: 0x34F35C4 Offset: 0x34F35C4 VA: 0x34F35C4
	private void UpdateNamePosition() { }

	// RVA: 0x34F3E00 Offset: 0x34F3E00 VA: 0x34F3E00
	private void SetDistance(int distance) { }

	// RVA: 0x34F3D98 Offset: 0x34F3D98 VA: 0x34F3D98
	private Vector3 GetRefPos() { }

	// RVA: 0x34F3F40 Offset: 0x34F3F40 VA: 0x34F3F40
	private void SetViewActive(GameObject obj, bool active) { }

	// RVA: 0x34F2590 Offset: 0x34F2590 VA: 0x34F2590
	private void ShowArrow(UIHudEscortBossNameController.EArrowDirection direction) { }

	[IteratorStateMachine]
	// RVA: 0x34F4084 Offset: 0x34F4084 VA: 0x34F4084
	private IEnumerator RemoveNameInfo(float delayTime) { }

	// RVA: 0x34F4178 Offset: 0x34F4178 VA: 0x34F4178
	public void .ctor() { }

	// RVA: 0x34F4210 Offset: 0x34F4210 VA: 0x34F4210
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F4218 Offset: 0x34F4218 VA: 0x34F4218
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x34F4220 Offset: 0x34F4220 VA: 0x34F4220
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34F4228 Offset: 0x34F4228 VA: 0x34F4228
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EArrowDirection // TypeDefIndex: 21350
{

	// Fields
	public int value__; // 0x0
	public const UIHudEscortBossNameController.EArrowDirection NONE = 0;
	public const UIHudEscortBossNameController.EArrowDirection UP = 1;
	public const UIHudEscortBossNameController.EArrowDirection DOWN = 2;
	public const UIHudEscortBossNameController.EArrowDirection LEFT = 3;
	public const UIHudEscortBossNameController.EArrowDirection RIGHT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RemoveNameInfo>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21351
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UIHudEscortBossNameController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34F414C Offset: 0x34F414C VA: 0x34F414C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x34F4230 Offset: 0x34F4230 VA: 0x34F4230 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x34F4234 Offset: 0x34F4234 VA: 0x34F4234 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x34F42FC Offset: 0x34F42FC VA: 0x34F42FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x34F4304 Offset: 0x34F4304 VA: 0x34F4304 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x34F4344 Offset: 0x34F4344 VA: 0x34F4344 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
