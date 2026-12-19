// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class PoolCreationScheduler // TypeDefIndex: 39231
{

	// Fields
	internal PoolCreationScheduler.UIResourceLoadHandler UIResourceLoader; // 0x10
	private readonly int m_StartsPerFrame; // 0x18
	private readonly int m_MaxInFlight; // 0x1C
	private readonly List<PoolCreationScheduler.Work> m_Waiting; // 0x20
	private int m_InFlight; // 0x28
	private bool m_Closed; // 0x2C
	private int m_Frame; // 0x30
	private int m_Started; // 0x34

	// Methods

	// RVA: 0x72907CC Offset: 0x72907CC VA: 0x72907CC
	public void .ctor(int startsPerFrame, int maxInFlight) { }

	// RVA: 0x72908BC Offset: 0x72908BC VA: 0x72908BC
	public void Enqueue(Action<Action> start, Func<bool> valid, int priority = 0, Func<float> deadline, Action discarded) { }

	// RVA: 0x7290A70 Offset: 0x7290A70 VA: 0x7290A70
	public void Tick() { }

	// RVA: 0x7290F38 Offset: 0x7290F38 VA: 0x7290F38
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class UIResourceLoadHandler : MulticastDelegate // TypeDefIndex: 39228
{

	// Methods

	// RVA: 0x7291128 Offset: 0x7291128 VA: 0x7291128
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72911CC Offset: 0x72911CC VA: 0x72911CC Slot: 13
	public virtual Action Invoke(ResourceID resource, Action<bool, Object> completed);

	// RVA: 0x72911E4 Offset: 0x72911E4 VA: 0x72911E4 Slot: 14
	public virtual IAsyncResult BeginInvoke(ResourceID resource, Action<bool, Object> completed, AsyncCallback callback, object object);

	// RVA: 0x72912A4 Offset: 0x72912A4 VA: 0x72912A4 Slot: 15
	public virtual Action EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Work // TypeDefIndex: 39229
{

	// Fields
	public Action<Action> Start; // 0x10
	public Func<bool> Valid; // 0x18
	public int Priority; // 0x20
	public Func<float> Deadline; // 0x28
	public Action Discarded; // 0x30

	// Methods

	// RVA: 0x7290A68 Offset: 0x7290A68 VA: 0x7290A68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 39230
{

	// Fields
	public bool finished; // 0x10
	public PoolCreationScheduler <>4__this; // 0x18

	// Methods

	// RVA: 0x7290F30 Offset: 0x7290F30 VA: 0x7290F30
	public void .ctor() { }

	// RVA: 0x72912B0 Offset: 0x72912B0 VA: 0x72912B0
	internal void <Tick>b__0() { }
}
