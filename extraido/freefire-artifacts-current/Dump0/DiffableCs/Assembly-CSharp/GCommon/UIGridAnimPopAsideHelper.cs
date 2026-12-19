// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIGridAnimPopAsideHelper : UIGrid // TypeDefIndex: 39373
{

	// Fields
	[SerializeField]
	public float PlayInterval; // 0x78
	[SerializeField]
	public AsideStyle asideStyle; // 0x7C
	private List<Vector3> PosChangeList; // 0x80
	private List<Transform> m_aniamtions; // 0x88
	private float m_LastPlayTime; // 0x90
	private int m_TotalItemCnt; // 0x94
	private int m_LastPlayIndex; // 0x98
	private Coroutine m_ScrollCor; // 0xA0
	public UIGridAnimPopAsideHelper.OnItemShow onItemShow; // 0xA8
	public UIGridAnimPopAsideHelper.OnItemFinish onItemFinish; // 0xB0
	public Vector3 OutOffPos; // 0xB8
	public EvenStyle evenStyle; // 0xC4
	private bool needAnimation; // 0xC8

	// Methods

	// RVA: 0x72E8EB0 Offset: 0x72E8EB0 VA: 0x72E8EB0 Slot: 9
	public override void ResetPosition(List<Transform> list) { }

	// RVA: 0x72E9374 Offset: 0x72E9374 VA: 0x72E9374
	private void StartAnimation(int step) { }

	// RVA: 0x72E9550 Offset: 0x72E9550 VA: 0x72E9550
	private void SetItemPosition(int step, bool forcePos = false) { }

	[IteratorStateMachine]
	// RVA: 0x72E9954 Offset: 0x72E9954 VA: 0x72E9954
	private IEnumerator MoveAfterDelay(Transform t, Vector3 pos) { }

	// RVA: 0x72E9A04 Offset: 0x72E9A04 VA: 0x72E9A04
	private void ApplyOriginOffset(Transform t, Vector3 pos) { }

	// RVA: 0x72E9B7C Offset: 0x72E9B7C VA: 0x72E9B7C Slot: 8
	public override void Reposition() { }

	// RVA: 0x72E9B84 Offset: 0x72E9B84 VA: 0x72E9B84 Slot: 5
	protected override void Start() { }

	// RVA: 0x72E9BE4 Offset: 0x72E9BE4 VA: 0x72E9BE4 Slot: 6
	protected override void Update() { }

	// RVA: 0x72E9D2C Offset: 0x72E9D2C VA: 0x72E9D2C
	public void PlayListItemAnimQueue(UIGridAnimPopAsideItem[] itemCtrls) { }

	// RVA: 0x72E9E94 Offset: 0x72E9E94 VA: 0x72E9E94
	private void OnEnable() { }

	// RVA: 0x72E9E38 Offset: 0x72E9E38 VA: 0x72E9E38
	private void BeforeAnimReset(int totalItemCnt, int realIndex) { }

	// RVA: 0x72E9EC8 Offset: 0x72E9EC8 VA: 0x72E9EC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemShow : MulticastDelegate // TypeDefIndex: 39370
{

	// Methods

	// RVA: 0x72EA078 Offset: 0x72EA078 VA: 0x72EA078
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72EA11C Offset: 0x72EA11C VA: 0x72EA11C Slot: 13
	public virtual void Invoke(int index);

	// RVA: 0x72EA130 Offset: 0x72EA130 VA: 0x72EA130 Slot: 14
	public virtual IAsyncResult BeginInvoke(int index, AsyncCallback callback, object object);

	// RVA: 0x72EA1EC Offset: 0x72EA1EC VA: 0x72EA1EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemFinish : MulticastDelegate // TypeDefIndex: 39371
{

	// Methods

	// RVA: 0x72EA250 Offset: 0x72EA250 VA: 0x72EA250
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72EA2F0 Offset: 0x72EA2F0 VA: 0x72EA2F0 Slot: 13
	public virtual void Invoke();

	// RVA: 0x72EA304 Offset: 0x72EA304 VA: 0x72EA304 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72EA35C Offset: 0x72EA35C VA: 0x72EA35C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveAfterDelay>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39372
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGridAnimPopAsideHelper <>4__this; // 0x20
	public Transform t; // 0x28
	public Vector3 pos; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72E9B40 Offset: 0x72E9B40 VA: 0x72E9B40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72EA368 Offset: 0x72EA368 VA: 0x72EA368 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72EA36C Offset: 0x72EA36C VA: 0x72EA36C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72EA46C Offset: 0x72EA46C VA: 0x72EA46C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72EA474 Offset: 0x72EA474 VA: 0x72EA474 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72EA4B4 Offset: 0x72EA4B4 VA: 0x72EA4B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
