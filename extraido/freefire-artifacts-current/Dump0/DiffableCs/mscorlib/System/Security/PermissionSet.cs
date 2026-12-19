// Dll : mscorlib.dll
// Namespace: System.Security
[ComVisible(true)]
[MonoTODO("CAS support is experimental (and unsupported).")]
[Serializable]
public class PermissionSet : ISecurityEncodable, ICollection, IEnumerable, IDeserializationCallback // TypeDefIndex: 40455
{

	// Fields
	private static object[] psUnrestricted; // 0x0
	private PermissionState state; // 0x10
	private ArrayList list; // 0x18
	private static object[] action; // 0x8

	// Properties
	public virtual int Count { get; }
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x89CB52C Offset: 0x89CB52C VA: 0x89CB52C
	internal void .ctor() { }

	// RVA: 0x89CB5A4 Offset: 0x89CB5A4 VA: 0x89CB5A4 Slot: 11
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x89CB748 Offset: 0x89CB748 VA: 0x89CB748 Slot: 9
	public IEnumerator GetEnumerator() { }

	// RVA: 0x89CB784 Offset: 0x89CB784 VA: 0x89CB784 Slot: 3
	public override string ToString() { }

	// RVA: 0x89CB7DC Offset: 0x89CB7DC VA: 0x89CB7DC Slot: 12
	public virtual SecurityElement ToXml() { }

	// RVA: 0x89CBF1C Offset: 0x89CBF1C VA: 0x89CBF1C Slot: 13
	public virtual int get_Count() { }

	// RVA: 0x89CBF58 Offset: 0x89CBF58 VA: 0x89CBF58 Slot: 14
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x89CBF94 Offset: 0x89CBF94 VA: 0x89CBF94 Slot: 15
	public virtual object get_SyncRoot() { }

	[MonoTODO("may not be required")]
	// RVA: 0x89CBF98 Offset: 0x89CBF98 VA: 0x89CBF98 Slot: 10
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[ComVisible(false)]
	// RVA: 0x89CBF9C Offset: 0x89CBF9C VA: 0x89CBF9C Slot: 0
	public override bool Equals(object obj) { }

	[ComVisible(false)]
	// RVA: 0x89CC198 Offset: 0x89CC198 VA: 0x89CC198 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89CC1F8 Offset: 0x89CC1F8 VA: 0x89CC1F8
	private static void .cctor() { }
}
