// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation // TypeDefIndex: 40376
{

	// Fields
	private static readonly SendOrPostCallback s_postCallback; // 0x0
	private static ContextCallback s_postActionCallback; // 0x8
	private readonly SynchronizationContext m_syncContext; // 0x20

	// Methods

	// RVA: 0x8C035E4 Offset: 0x8C035E4 VA: 0x8C035E4
	internal void .ctor(SynchronizationContext context, Action action, bool flowExecutionContext) { }

	// RVA: 0x8C090F0 Offset: 0x8C090F0 VA: 0x8C090F0 Slot: 4
	internal sealed override void Run(Task ignored, bool canInlineContinuationTask) { }

	// RVA: 0x8C09504 Offset: 0x8C09504 VA: 0x8C09504
	private static void PostAction(object state) { }

	// RVA: 0x8C095B4 Offset: 0x8C095B4 VA: 0x8C095B4
	private static ContextCallback GetPostActionCallback() { }

	// RVA: 0x8C096A8 Offset: 0x8C096A8 VA: 0x8C096A8
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40375
{

	// Fields
	public static readonly SynchronizationContextAwaitTaskContinuation.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8C09774 Offset: 0x8C09774 VA: 0x8C09774
	private static void .cctor() { }

	// RVA: 0x8C097D8 Offset: 0x8C097D8 VA: 0x8C097D8
	public void .ctor() { }

	// RVA: 0x8C097E0 Offset: 0x8C097E0 VA: 0x8C097E0
	internal void <.cctor>b__7_0(object state) { }
}
