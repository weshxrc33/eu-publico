// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct ValueTaskAwaiter : ICriticalNotifyCompletion // TypeDefIndex: 40915
{

	// Fields
	internal static readonly Action<object> s_invokeActionDelegate; // 0x0
	private readonly ValueTask _value; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x8A5BC28 Offset: 0x8A5BC28 VA: 0x8A5BC28
	internal void .ctor(ValueTask value) { }

	// RVA: 0x8A5BC40 Offset: 0x8A5BC40 VA: 0x8A5BC40
	public bool get_IsCompleted() { }

	[StackTraceHidden]
	// RVA: 0x8A5BD50 Offset: 0x8A5BD50 VA: 0x8A5BD50
	public void GetResult() { }

	// RVA: 0x8A5BE60 Offset: 0x8A5BE60 VA: 0x8A5BE60 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }

	// RVA: 0x8A5C020 Offset: 0x8A5C020 VA: 0x8A5C020
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40914
{

	// Fields
	public static readonly ValueTaskAwaiter.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8A5C0EC Offset: 0x8A5C0EC VA: 0x8A5C0EC
	private static void .cctor() { }

	// RVA: 0x8A5C150 Offset: 0x8A5C150 VA: 0x8A5C150
	public void .ctor() { }

	// RVA: 0x8A5C158 Offset: 0x8A5C158 VA: 0x8A5C158
	internal void <.cctor>b__9_0(object state) { }
}
