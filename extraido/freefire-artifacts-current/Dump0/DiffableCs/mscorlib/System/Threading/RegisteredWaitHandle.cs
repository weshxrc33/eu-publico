// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(true)]
public sealed class RegisteredWaitHandle : MarshalByRefObject // TypeDefIndex: 40328
{

	// Fields
	private WaitHandle _waitObject; // 0x18
	private WaitOrTimerCallback _callback; // 0x20
	private object _state; // 0x28
	private WaitHandle _finalEvent; // 0x30
	private ManualResetEvent _cancelEvent; // 0x38
	private TimeSpan _timeout; // 0x40
	private int _callsInProcess; // 0x48
	private bool _executeOnlyOnce; // 0x4C
	private bool _unregistered; // 0x4D

	// Methods

	// RVA: 0x8BF8314 Offset: 0x8BF8314 VA: 0x8BF8314
	internal void .ctor(WaitHandle waitObject, WaitOrTimerCallback callback, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	// RVA: 0x8BFA2A0 Offset: 0x8BFA2A0 VA: 0x8BFA2A0
	internal void Wait(object state) { }

	// RVA: 0x8BFA8D0 Offset: 0x8BFA8D0 VA: 0x8BFA8D0
	private void DoCallBack(object timedOut) { }
}
