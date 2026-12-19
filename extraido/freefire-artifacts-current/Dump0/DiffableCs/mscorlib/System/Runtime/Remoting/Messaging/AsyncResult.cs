// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem // TypeDefIndex: 40680
{

	// Fields
	private object async_state; // 0x10
	private WaitHandle handle; // 0x18
	private object async_delegate; // 0x20
	private IntPtr data; // 0x28
	private object object_data; // 0x30
	private bool sync_completed; // 0x38
	private bool completed; // 0x39
	private bool endinvoke_called; // 0x3A
	private object async_callback; // 0x40
	private ExecutionContext current; // 0x48
	private ExecutionContext original; // 0x50
	private long add_time; // 0x58
	private MonoMethodMessage call_message; // 0x60
	private IMessageCtrl message_ctrl; // 0x68
	private IMessage reply_message; // 0x70
	private WaitCallback orig_cb; // 0x78

	// Properties
	public virtual object AsyncState { get; }
	public virtual WaitHandle AsyncWaitHandle { get; }
	public virtual bool CompletedSynchronously { get; }
	public virtual bool IsCompleted { get; }
	public bool EndInvokeCalled { get; set; }
	public virtual object AsyncDelegate { get; }
	public IMessageSink NextSink { get; }
	internal MonoMethodMessage CallMessage { get; set; }

	// Methods

	// RVA: 0x8A1F39C Offset: 0x8A1F39C VA: 0x8A1F39C
	internal void .ctor() { }

	// RVA: 0x8A1F3A4 Offset: 0x8A1F3A4 VA: 0x8A1F3A4 Slot: 11
	public virtual object get_AsyncState() { }

	// RVA: 0x8A1F3AC Offset: 0x8A1F3AC VA: 0x8A1F3AC Slot: 12
	public virtual WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x8A1F504 Offset: 0x8A1F504 VA: 0x8A1F504 Slot: 13
	public virtual bool get_CompletedSynchronously() { }

	// RVA: 0x8A1F50C Offset: 0x8A1F50C VA: 0x8A1F50C Slot: 14
	public virtual bool get_IsCompleted() { }

	// RVA: 0x8A1F514 Offset: 0x8A1F514 VA: 0x8A1F514
	public bool get_EndInvokeCalled() { }

	// RVA: 0x8A1F51C Offset: 0x8A1F51C VA: 0x8A1F51C
	public void set_EndInvokeCalled(bool value) { }

	// RVA: 0x8A1F524 Offset: 0x8A1F524 VA: 0x8A1F524 Slot: 15
	public virtual object get_AsyncDelegate() { }

	// RVA: 0x8A1F52C Offset: 0x8A1F52C VA: 0x8A1F52C Slot: 16
	public IMessageSink get_NextSink() { }

	// RVA: 0x8A1F534 Offset: 0x8A1F534 VA: 0x8A1F534 Slot: 17
	public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x8A1F574 Offset: 0x8A1F574 VA: 0x8A1F574 Slot: 18
	public virtual IMessage GetReplyMessage() { }

	// RVA: 0x8A1F57C Offset: 0x8A1F57C VA: 0x8A1F57C Slot: 19
	public virtual void SetMessageCtrl(IMessageCtrl mc) { }

	// RVA: 0x8A1F584 Offset: 0x8A1F584 VA: 0x8A1F584
	internal void SetCompletedSynchronously(bool completed) { }

	// RVA: 0x8A0B6C4 Offset: 0x8A0B6C4 VA: 0x8A0B6C4
	internal IMessage EndInvoke() { }

	// RVA: 0x8A1F58C Offset: 0x8A1F58C VA: 0x8A1F58C Slot: 20
	public virtual IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A1F754 Offset: 0x8A1F754 VA: 0x8A1F754
	internal MonoMethodMessage get_CallMessage() { }

	// RVA: 0x8A1F75C Offset: 0x8A1F75C VA: 0x8A1F75C
	internal void set_CallMessage(MonoMethodMessage value) { }

	// RVA: 0x8A1F764 Offset: 0x8A1F764 VA: 0x8A1F764 Slot: 9
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8A1F76C Offset: 0x8A1F76C VA: 0x8A1F76C Slot: 10
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x8A1F768 Offset: 0x8A1F768 VA: 0x8A1F768
	internal object Invoke() { }
}
