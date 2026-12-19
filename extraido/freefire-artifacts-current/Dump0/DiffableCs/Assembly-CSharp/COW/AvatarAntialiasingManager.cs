// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarAntialiasingManager : MonoSingleton<AvatarAntialiasingManager> // TypeDefIndex: 15902
{

	// Fields
	private HashSet<SkinnedMeshRenderer> rendererList; // 0x20
	private static bool _isValid; // 0x0
	private static readonly HashSet<object> s_suppressOwners; // 0x8
	private static readonly object s_globalSuppressOwner; // 0x10
	private static bool _suppress; // 0x18
	private static int lowAA; // 0x1C
	private static int midAA; // 0x20
	private static int highAA; // 0x24
	private static List<string> shaders; // 0x28
	private static int antialiasingSetFrame; // 0x30
	private static int bannedFrame; // 0x34

	// Properties
	public static bool isValid { get; }

	// Methods

	// RVA: 0x1B3A834 Offset: 0x1B3A834 VA: 0x1B3A834
	public static bool get_isValid() { }

	// RVA: 0x1B3A8D8 Offset: 0x1B3A8D8 VA: 0x1B3A8D8
	public static void SetValid(bool valid) { }

	[IDTag(1)]
	// RVA: 0x1B3A984 Offset: 0x1B3A984 VA: 0x1B3A984
	public static void SetSuppress(bool value) { }

	[IDTag(0)]
	// RVA: 0x1B3AA38 Offset: 0x1B3AA38 VA: 0x1B3AA38
	public static void SetSuppress(object owner, bool value) { }

	// RVA: 0x1B3B100 Offset: 0x1B3B100 VA: 0x1B3B100
	public static bool IsSafeToDrawGraphics() { }

	// RVA: 0x1B3B1A8 Offset: 0x1B3B1A8 VA: 0x1B3B1A8
	public static void DontSetAntialiasingThisFrame() { }

	// RVA: 0x1B3B258 Offset: 0x1B3B258 VA: 0x1B3B258 Slot: 5
	public override void Init() { }

	// RVA: 0x1B3B790 Offset: 0x1B3B790 VA: 0x1B3B790
	public void AddRenderer(SkinnedMeshRenderer renderer) { }

	// RVA: 0x1B3BC44 Offset: 0x1B3BC44 VA: 0x1B3BC44
	private void AddAndTrackRenderer(SkinnedMeshRenderer renderer) { }

	// RVA: 0x1B3BA40 Offset: 0x1B3BA40 VA: 0x1B3BA40
	private bool RemoveAndUntrackRenderer(SkinnedMeshRenderer renderer, bool removeFromList = true) { }

	// RVA: 0x1B3BE84 Offset: 0x1B3BE84 VA: 0x1B3BE84
	public void RemoveRenderer(SkinnedMeshRenderer renderer) { }

	// RVA: 0x1B3BFB0 Offset: 0x1B3BFB0 VA: 0x1B3BFB0 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x1B3C200 Offset: 0x1B3C200 VA: 0x1B3C200
	private void CheckOnVisibilityChange(RendererVisibilityNotifier notifier) { }

	// RVA: 0x1B3C4F8 Offset: 0x1B3C4F8 VA: 0x1B3C4F8
	private void Refresh(object[] data) { }

	[IDTag(1)]
	// RVA: 0x1B3C358 Offset: 0x1B3C358 VA: 0x1B3C358
	public void Check(SkinnedMeshRenderer renderer, bool assertInList = false) { }

	[IDTag(0)]
	// RVA: 0x1B3ADA8 Offset: 0x1B3ADA8 VA: 0x1B3ADA8
	public void Check() { }

	[IteratorStateMachine]
	// RVA: 0x1B3C66C Offset: 0x1B3C66C VA: 0x1B3C66C
	private IEnumerator DelaySetAntialiasing(int samples) { }

	// RVA: 0x1B3C558 Offset: 0x1B3C558 VA: 0x1B3C558
	private void SetAntialiasing(int samples) { }

	// RVA: 0x1B3AC60 Offset: 0x1B3AC60 VA: 0x1B3AC60
	private void SetAntialiasingImmediately(int samples, bool force = false) { }

	// RVA: 0x1B3C758 Offset: 0x1B3C758 VA: 0x1B3C758
	public void .ctor() { }

	// RVA: 0x1B3C7B0 Offset: 0x1B3C7B0 VA: 0x1B3C7B0
	private static void .cctor() { }

	// RVA: 0x1B3C898 Offset: 0x1B3C898 VA: 0x1B3C898
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x1B3C89C Offset: 0x1B3C89C VA: 0x1B3C89C
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelaySetAntialiasing>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15901
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AvatarAntialiasingManager <>4__this; // 0x20
	public int samples; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B3C72C Offset: 0x1B3C72C VA: 0x1B3C72C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B3C8A0 Offset: 0x1B3C8A0 VA: 0x1B3C8A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B3C8A4 Offset: 0x1B3C8A4 VA: 0x1B3C8A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B3C990 Offset: 0x1B3C990 VA: 0x1B3C990 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B3C998 Offset: 0x1B3C998 VA: 0x1B3C998 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B3C9D8 Offset: 0x1B3C9D8 VA: 0x1B3C9D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
