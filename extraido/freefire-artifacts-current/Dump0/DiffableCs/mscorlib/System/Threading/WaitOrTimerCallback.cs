// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(true)]
public sealed class WaitOrTimerCallback : MulticastDelegate // TypeDefIndex: 40311
{

	// Methods

	// RVA: 0x8BF5608 Offset: 0x8BF5608 VA: 0x8BF5608
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8BF571C Offset: 0x8BF571C VA: 0x8BF571C Slot: 13
	public virtual void Invoke(object state, bool timedOut);
}
