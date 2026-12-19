// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/UI Event Table")]
public sealed class UIEventTable : MonoBehaviour // TypeDefIndex: 2486
{

	// Fields
	[Tooltip("The event list.")]
	[SerializeField]
	private string[] events; // 0x20
	private Dictionary<string, SignalDelegateList> m_delegateMap; // 0x28
	private Dictionary<string, LinkedList<Component>> m_componentMap; // 0x30

	// Properties
	public string[] Events { get; }

	// Methods

	// RVA: 0x231982C Offset: 0x231982C VA: 0x231982C
	public string[] get_Events() { }

	// RVA: 0x2319834 Offset: 0x2319834 VA: 0x2319834
	private Dictionary<string, SignalDelegateList> GetDelegateMap() { }

	// RVA: 0x2319A20 Offset: 0x2319A20 VA: 0x2319A20
	public void Sort() { }

	// RVA: 0x2319A74 Offset: 0x2319A74 VA: 0x2319A74
	public ICollection<Component> FindReferenced(string eventName) { }

	// RVA: 0x2319B10 Offset: 0x2319B10 VA: 0x2319B10
	public SignalHandle ListenEvent(string eventName, SignalDelegate callback) { }

	// RVA: 0x2317F78 Offset: 0x2317F78 VA: 0x2317F78
	internal LinkedListNode<Component> Add(string name, Component P_1) { }

	// RVA: 0x2317ED0 Offset: 0x2317ED0 VA: 0x2317ED0
	internal void Remove(string name, LinkedListNode<Component> P_1) { }

	// RVA: 0x2317E30 Offset: 0x2317E30 VA: 0x2317E30
	public SignalDelegateList GetDelegateByName(string name) { }

	// RVA: 0x2319C08 Offset: 0x2319C08 VA: 0x2319C08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EventDelegate : MulticastDelegate // TypeDefIndex: 2485
{

	// Methods

	// RVA: 0x2319F8C Offset: 0x2319F8C VA: 0x2319F8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x231A0B0 Offset: 0x231A0B0 VA: 0x231A0B0 Slot: 13
	public virtual void Invoke(object[] args);

	// RVA: 0x231A0C4 Offset: 0x231A0C4 VA: 0x231A0C4 Slot: 14
	public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object);

	// RVA: 0x231A114 Offset: 0x231A114 VA: 0x231A114 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
