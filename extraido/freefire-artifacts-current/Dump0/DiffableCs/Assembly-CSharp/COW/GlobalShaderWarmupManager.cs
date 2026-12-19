// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GlobalShaderWarmupManager // TypeDefIndex: 14360
{

	// Fields
	private static GlobalShaderWarmupManager.ShaderWarmupState m_CurrentWarmupState; // 0x0
	private static MonoBehaviour m_Runner; // 0x20
	private static bool m_IsInitialized; // 0x28
	private static bool m_IsProcessing; // 0x29
	private const bool m_DebugSimulateWarmup = false;

	// Methods

	// RVA: 0x15B9510 Offset: 0x15B9510 VA: 0x15B9510
	public static void Initialize(MonoBehaviour runner) { }

	// RVA: 0x15B9730 Offset: 0x15B9730 VA: 0x15B9730
	public static void Warmup(ResourceID resourceID, Action onComplete, int targetShaderLOD = -1) { }

	// RVA: 0x15BA390 Offset: 0x15BA390 VA: 0x15BA390
	public static void WarmupAsync(ResourceID resourceID, Action onComplete, int maxWarmupStep = 5, int targetShaderLOD = -1) { }

	// RVA: 0x15BA704 Offset: 0x15BA704 VA: 0x15BA704
	public static float GetCurrentWarmupProgress() { }

	// RVA: 0x15B9970 Offset: 0x15B9970 VA: 0x15B9970
	private static bool IsValidWarmupRequest(ResourceID resourceID) { }

	// RVA: 0x15B9C38 Offset: 0x15B9C38 VA: 0x15B9C38
	private static ShaderVariantCollection LoadShaderVariantCollection(ResourceID resourceID) { }

	// RVA: 0x15B9FEC Offset: 0x15B9FEC VA: 0x15B9FEC
	private static IEnumerator WarmupInstantly(ShaderVariantCollection collection, Action onComplete, int targetShaderLOD = -1) { }

	[IteratorStateMachine]
	// RVA: 0x15BA618 Offset: 0x15BA618 VA: 0x15BA618
	private static IEnumerator WarmupProgressively(ShaderVariantCollection collection, Action onComplete, int maxWarmupStep, int targetShaderLOD = -1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ShaderWarmupState // TypeDefIndex: 14358
{

	// Fields
	public float Progress; // 0x0
	public bool IsCompleted; // 0x4
	public int WarmupedVariantCount; // 0x8
	public ResourceID ResourceID; // 0xC
	public Action OnComplete; // 0x10
	public int WarmupStep; // 0x18

	// Methods

	// RVA: 0x15B9F30 Offset: 0x15B9F30 VA: 0x15B9F30
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WarmupProgressively>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14359
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ShaderVariantCollection collection; // 0x20
	public int maxWarmupStep; // 0x28
	public int targetShaderLOD; // 0x2C
	public Action onComplete; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x15BA7E0 Offset: 0x15BA7E0 VA: 0x15BA7E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x15BA90C Offset: 0x15BA90C VA: 0x15BA90C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x15BA910 Offset: 0x15BA910 VA: 0x15BA910 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x15BAE44 Offset: 0x15BAE44 VA: 0x15BAE44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x15BAE4C Offset: 0x15BAE4C VA: 0x15BAE4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x15BAE8C Offset: 0x15BAE8C VA: 0x15BAE8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
