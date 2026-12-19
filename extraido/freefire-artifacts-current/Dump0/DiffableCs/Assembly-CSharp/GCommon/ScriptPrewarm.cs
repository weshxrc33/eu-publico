// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class ScriptPrewarm // TypeDefIndex: 38975
{

	// Fields
	private static string[] s_Names; // 0x0
	private static bool s_LoadAttempted; // 0x8
	private static bool s_Finished; // 0x9
	private static int s_Cursor; // 0xC
	private static int s_Warmed; // 0x10
	private static int s_NotFound; // 0x14

	// Properties
	public static bool IsDone { get; }

	// Methods

	// RVA: 0x71A5C88 Offset: 0x71A5C88 VA: 0x71A5C88
	private static void EnsureLoaded() { }

	// RVA: 0x71A5FB4 Offset: 0x71A5FB4 VA: 0x71A5FB4
	private static string[] ParseConfig(string configContent) { }

	// RVA: 0x71A6288 Offset: 0x71A6288 VA: 0x71A6288
	public static bool get_IsDone() { }

	// RVA: 0x71A62D4 Offset: 0x71A62D4 VA: 0x71A62D4
	public static void Release() { }

	[IteratorStateMachine]
	// RVA: 0x71A63C0 Offset: 0x71A63C0 VA: 0x71A63C0
	public static IEnumerator Run(float budgetMs = 5) { }

	// RVA: 0x71A6458 Offset: 0x71A6458 VA: 0x71A6458
	private static void Finish() { }

	// RVA: 0x71A66A4 Offset: 0x71A66A4 VA: 0x71A66A4
	private static void Warm(string fullName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Run>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38974
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float budgetMs; // 0x20
	private Stopwatch <watch>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71A642C Offset: 0x71A642C VA: 0x71A642C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71A6778 Offset: 0x71A6778 VA: 0x71A6778 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71A677C Offset: 0x71A677C VA: 0x71A677C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71A6A74 Offset: 0x71A6A74 VA: 0x71A6A74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71A6A7C Offset: 0x71A6A7C VA: 0x71A6A7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71A6ABC Offset: 0x71A6ABC VA: 0x71A6ABC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
