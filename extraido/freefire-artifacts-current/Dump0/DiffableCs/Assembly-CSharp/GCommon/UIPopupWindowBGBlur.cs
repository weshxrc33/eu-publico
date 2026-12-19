// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ImageEffectAllowedInSceneView]
[ExecuteInEditMode]
[RequireComponent]
public class UIPopupWindowBGBlur : MonoBehaviour // TypeDefIndex: 39397
{

	// Fields
	private Shader m_Shader; // 0x20
	private Material m_Material; // 0x28
	private Camera m_Camera; // 0x30
	private CommandBuffer m_CommandBuffer; // 0x38
	private RenderTexture m_blurTexture; // 0x40
	private bool m_NeedExec; // 0x48
	private int m_PendingGrabCount; // 0x4C
	private bool m_HasBlurContent; // 0x50
	private Dictionary<GameObject, Vector3> m_lastPosDic; // 0x58

	// Properties
	public bool Initialized { get; }
	private bool IsGrabPending { get; }

	// Methods

	// RVA: 0x72F2CE8 Offset: 0x72F2CE8 VA: 0x72F2CE8
	public void Cleanup() { }

	// RVA: 0x72F2DD8 Offset: 0x72F2DD8 VA: 0x72F2DD8
	public void OnEnable() { }

	// RVA: 0x72F3750 Offset: 0x72F3750 VA: 0x72F3750
	public void OnDisable() { }

	// RVA: 0x72F38B4 Offset: 0x72F38B4 VA: 0x72F38B4
	public void Refresh() { }

	// RVA: 0x72F3908 Offset: 0x72F3908 VA: 0x72F3908
	public void Refresh(object[] data) { }

	// RVA: 0x72F2DC8 Offset: 0x72F2DC8 VA: 0x72F2DC8
	public bool get_Initialized() { }

	// RVA: 0x72F305C Offset: 0x72F305C VA: 0x72F305C
	private void Initialize() { }

	// RVA: 0x72F395C Offset: 0x72F395C VA: 0x72F395C
	private void OnPostRender() { }

	// RVA: 0x72F3A14 Offset: 0x72F3A14 VA: 0x72F3A14
	public void ExecCommandBuffer(GameObject root) { }

	// RVA: 0x72F3D7C Offset: 0x72F3D7C VA: 0x72F3D7C
	public void ExecCommandBuffer(List<GameObject> roots) { }

	// RVA: 0x72F3EB4 Offset: 0x72F3EB4 VA: 0x72F3EB4
	public void ExecCommandBufferNoRoot() { }

	// RVA: 0x72F3F5C Offset: 0x72F3F5C VA: 0x72F3F5C
	public RenderTexture BackupBlurTexture() { }

	// RVA: 0x72F4180 Offset: 0x72F4180 VA: 0x72F4180
	public bool RestoreBlurTexture(RenderTexture backup) { }

	// RVA: 0x72F433C Offset: 0x72F433C VA: 0x72F433C
	public static void ReleaseBlurBackup(RenderTexture backup) { }

	// RVA: 0x72F40DC Offset: 0x72F40DC VA: 0x72F40DC
	private bool get_IsGrabPending() { }

	// RVA: 0x72F40FC Offset: 0x72F40FC VA: 0x72F40FC
	private static void BlitKeepActive(RenderTexture source, RenderTexture dest) { }

	[IteratorStateMachine]
	// RVA: 0x72F3CF0 Offset: 0x72F3CF0 VA: 0x72F3CF0
	private IEnumerator GetSomeTimeForGlassBlur(GameObject obj) { }

	[IteratorStateMachine]
	// RVA: 0x72F3E28 Offset: 0x72F3E28 VA: 0x72F3E28
	private IEnumerator GetSomeTimeForGlassBlurList(List<GameObject> objs) { }

	// RVA: 0x72F2F18 Offset: 0x72F2F18 VA: 0x72F2F18
	public static bool NeedGlassBlur() { }

	// RVA: 0x72F4478 Offset: 0x72F4478 VA: 0x72F4478
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetSomeTimeForGlassBlur>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39395
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPopupWindowBGBlur <>4__this; // 0x20
	public GameObject obj; // 0x28
	private UIPopupWindowController <ctrl>5__2; // 0x30
	private int <i>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72F4420 Offset: 0x72F4420 VA: 0x72F4420
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72F4504 Offset: 0x72F4504 VA: 0x72F4504 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72F4508 Offset: 0x72F4508 VA: 0x72F4508 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72F4968 Offset: 0x72F4968 VA: 0x72F4968 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72F4970 Offset: 0x72F4970 VA: 0x72F4970 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72F49B0 Offset: 0x72F49B0 VA: 0x72F49B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetSomeTimeForGlassBlurList>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39396
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPopupWindowBGBlur <>4__this; // 0x20
	public List<GameObject> objs; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72F444C Offset: 0x72F444C VA: 0x72F444C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72F49B8 Offset: 0x72F49B8 VA: 0x72F49B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72F49BC Offset: 0x72F49BC VA: 0x72F49BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72F4E3C Offset: 0x72F4E3C VA: 0x72F4E3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72F4E44 Offset: 0x72F4E44 VA: 0x72F4E44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72F4E84 Offset: 0x72F4E84 VA: 0x72F4E84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
