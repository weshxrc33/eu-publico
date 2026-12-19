// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseTask : MonoBehaviour // TypeDefIndex: 32022
{

	// Fields
	public GameObject SuccessObj; // 0x20
	public GameObject FailureObj; // 0x28
	public Animation[] animations; // 0x30
	public float SuccessShowTime; // 0x38
	public float FailureShowTime; // 0x3C
	public string successSound; // 0x40
	public string FailSound; // 0x48
	public string loopSound; // 0x50
	private BaseTask.CompleteCallBack callBack; // 0x58
	private BaseTask.CompleteCallBack postCallBack; // 0x60
	private ResourceID m_resSuccessSound; // 0x68
	private ResourceID m_resFailSound; // 0x6C
	private ResourceID m_loopSound; // 0x70
	private AudioResource m_loopAudio; // 0x78
	private bool m_IsShowedSuccess; // 0x80

	// Methods

	// RVA: 0x54B7678 Offset: 0x54B7678 VA: 0x54B7678 Slot: 4
	public virtual void OnStart() { }

	// RVA: 0x54B78E4 Offset: 0x54B78E4 VA: 0x54B78E4
	public void ShowSuccess() { }

	[IteratorStateMachine]
	// RVA: 0x54B7A40 Offset: 0x54B7A40 VA: 0x54B7A40
	private IEnumerator SuccessCoroutine() { }

	// RVA: 0x54B7B1C Offset: 0x54B7B1C VA: 0x54B7B1C
	private void OnDisable() { }

	// RVA: 0x54B7BA4 Offset: 0x54B7BA4 VA: 0x54B7BA4 Slot: 5
	public virtual void OnSuccess() { }

	// RVA: 0x54B7C20 Offset: 0x54B7C20 VA: 0x54B7C20
	public void ShowFailure() { }

	[IteratorStateMachine]
	// RVA: 0x54B7D5C Offset: 0x54B7D5C VA: 0x54B7D5C
	private IEnumerator FailureCoroutine() { }

	// RVA: 0x54B7E38 Offset: 0x54B7E38 VA: 0x54B7E38 Slot: 6
	public virtual void OnFailure() { }

	// RVA: 0x54B7E94 Offset: 0x54B7E94 VA: 0x54B7E94
	public void SetCompleteCallBack(BaseTask.CompleteCallBack value, BaseTask.CompleteCallBack post) { }

	// RVA: 0x54B7F28 Offset: 0x54B7F28 VA: 0x54B7F28 Slot: 7
	public virtual void OnPostSuccess() { }

	// RVA: 0x54B7FA4 Offset: 0x54B7FA4 VA: 0x54B7FA4
	protected void PlayAnimation() { }

	// RVA: 0x54B8048 Offset: 0x54B8048 VA: 0x54B8048
	protected void StopAnimation() { }

	// RVA: 0x54B80EC Offset: 0x54B80EC VA: 0x54B80EC
	protected void PlayLoopSound() { }

	// RVA: 0x54B81CC Offset: 0x54B81CC VA: 0x54B81CC
	protected void StopLoopSound() { }

	// RVA: 0x54B82A8 Offset: 0x54B82A8 VA: 0x54B82A8 Slot: 8
	public virtual void Pause() { }

	// RVA: 0x54B8304 Offset: 0x54B8304 VA: 0x54B8304 Slot: 9
	public virtual void Resume() { }

	// RVA: 0x54B8360 Offset: 0x54B8360 VA: 0x54B8360
	private void OnDestroy() { }

	// RVA: 0x54B83C0 Offset: 0x54B83C0 VA: 0x54B83C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CompleteCallBack : MulticastDelegate // TypeDefIndex: 32019
{

	// Methods

	// RVA: 0x54B8494 Offset: 0x54B8494 VA: 0x54B8494
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x54B8534 Offset: 0x54B8534 VA: 0x54B8534 Slot: 13
	public virtual void Invoke();

	// RVA: 0x54B8548 Offset: 0x54B8548 VA: 0x54B8548 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x54B85A0 Offset: 0x54B85A0 VA: 0x54B85A0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FailureCoroutine>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32020
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseTask <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54B7E0C Offset: 0x54B7E0C VA: 0x54B7E0C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54B85AC Offset: 0x54B85AC VA: 0x54B85AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54B85B0 Offset: 0x54B85B0 VA: 0x54B85B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54B868C Offset: 0x54B868C VA: 0x54B868C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54B8694 Offset: 0x54B8694 VA: 0x54B8694 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54B86D4 Offset: 0x54B86D4 VA: 0x54B86D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SuccessCoroutine>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32021
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseTask <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54B7AF0 Offset: 0x54B7AF0 VA: 0x54B7AF0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54B86DC Offset: 0x54B86DC VA: 0x54B86DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54B86E0 Offset: 0x54B86E0 VA: 0x54B86E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54B87BC Offset: 0x54B87BC VA: 0x54B87BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54B87C4 Offset: 0x54B87C4 VA: 0x54B87C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54B8804 Offset: 0x54B8804 VA: 0x54B8804 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
