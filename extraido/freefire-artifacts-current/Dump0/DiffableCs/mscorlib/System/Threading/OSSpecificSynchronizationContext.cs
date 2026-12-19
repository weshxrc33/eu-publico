// Dll : mscorlib.dll
// Namespace: System.Threading
internal class OSSpecificSynchronizationContext : SynchronizationContext // TypeDefIndex: 40303
{

	// Fields
	private object m_OSSynchronizationContext; // 0x18
	private static readonly ConditionalWeakTable<object, OSSpecificSynchronizationContext> s_ContextCache; // 0x0

	// Methods

	// RVA: 0x8BF2FE4 Offset: 0x8BF2FE4 VA: 0x8BF2FE4
	private void .ctor(object osContext) { }

	// RVA: 0x8BF2C08 Offset: 0x8BF2C08 VA: 0x8BF2C08
	public static OSSpecificSynchronizationContext Get() { }

	// RVA: 0x8BF301C Offset: 0x8BF301C VA: 0x8BF301C Slot: 7
	public override SynchronizationContext CreateCopy() { }

	// RVA: 0x8BF3094 Offset: 0x8BF3094 VA: 0x8BF3094 Slot: 4
	public override void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x8BF30D4 Offset: 0x8BF30D4 VA: 0x8BF30D4 Slot: 5
	public override void Post(SendOrPostCallback d, object state) { }

	[MonoPInvokeCallback]
	// RVA: 0x8BF2E58 Offset: 0x8BF2E58 VA: 0x8BF2E58
	private static void InvocationEntry(IntPtr arg) { }

	// RVA: 0x8BF3018 Offset: 0x8BF3018 VA: 0x8BF3018
	private static object GetOSContext() { }

	// RVA: 0x8BF33A0 Offset: 0x8BF33A0 VA: 0x8BF33A0
	private static void PostInternal(object osSynchronizationContext, IntPtr callback, IntPtr arg) { }

	// RVA: 0x8BF33CC Offset: 0x8BF33CC VA: 0x8BF33CC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class InvocationEntryDelegate : MulticastDelegate // TypeDefIndex: 40300
{

	// Methods

	// RVA: 0x8BF32AC Offset: 0x8BF32AC VA: 0x8BF32AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8BF34D0 Offset: 0x8BF34D0 VA: 0x8BF34D0 Slot: 13
	public virtual void Invoke(IntPtr arg);
}

// Dll : mscorlib.dll
// Namespace: 
private class InvocationContext // TypeDefIndex: 40301
{

	// Fields
	private SendOrPostCallback m_Delegate; // 0x10
	private object m_State; // 0x18

	// Methods

	// RVA: 0x8BF3350 Offset: 0x8BF3350 VA: 0x8BF3350
	public void .ctor(SendOrPostCallback d, object state) { }

	// RVA: 0x8BF33A4 Offset: 0x8BF33A4 VA: 0x8BF33A4
	public void Invoke() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40302
{

	// Fields
	public static readonly OSSpecificSynchronizationContext.<>c <>9; // 0x0
	public static ConditionalWeakTable.CreateValueCallback<object, OSSpecificSynchronizationContext> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x8BF34E4 Offset: 0x8BF34E4 VA: 0x8BF34E4
	private static void .cctor() { }

	// RVA: 0x8BF3548 Offset: 0x8BF3548 VA: 0x8BF3548
	public void .ctor() { }

	// RVA: 0x8BF3550 Offset: 0x8BF3550 VA: 0x8BF3550
	internal OSSpecificSynchronizationContext <Get>b__3_0(object _osContext) { }
}
