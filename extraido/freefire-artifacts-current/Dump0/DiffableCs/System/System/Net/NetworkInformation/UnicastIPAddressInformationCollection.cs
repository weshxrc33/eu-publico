// Dll : System.dll
// Namespace: System.Net.NetworkInformation
[DefaultMember("Item")]
public class UnicastIPAddressInformationCollection : ICollection<UnicastIPAddressInformation>, IEnumerable<UnicastIPAddressInformation>, IEnumerable // TypeDefIndex: 43347
{

	// Fields
	private Collection<UnicastIPAddressInformation> addresses; // 0x10

	// Properties
	public virtual int Count { get; }
	public virtual bool IsReadOnly { get; }

	// Methods

	// RVA: 0x8CC2F58 Offset: 0x8CC2F58 VA: 0x8CC2F58
	protected internal void .ctor() { }

	// RVA: 0x8CC2FE4 Offset: 0x8CC2FE4 VA: 0x8CC2FE4 Slot: 13
	public virtual void CopyTo(UnicastIPAddressInformation[] array, int offset) { }

	// RVA: 0x8CC3050 Offset: 0x8CC3050 VA: 0x8CC3050 Slot: 14
	public virtual int get_Count() { }

	// RVA: 0x8CC30A4 Offset: 0x8CC30A4 VA: 0x8CC30A4 Slot: 15
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x8CC30AC Offset: 0x8CC30AC VA: 0x8CC30AC Slot: 16
	public virtual void Add(UnicastIPAddressInformation address) { }

	// RVA: 0x8CC3108 Offset: 0x8CC3108 VA: 0x8CC3108
	internal void InternalAdd(UnicastIPAddressInformation address) { }

	// RVA: 0x8CC316C Offset: 0x8CC316C VA: 0x8CC316C Slot: 17
	public virtual bool Contains(UnicastIPAddressInformation address) { }

	// RVA: 0x8CC31D0 Offset: 0x8CC31D0 VA: 0x8CC31D0 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8CC3204 Offset: 0x8CC3204 VA: 0x8CC3204 Slot: 18
	public virtual IEnumerator<UnicastIPAddressInformation> GetEnumerator() { }

	// RVA: 0x8CC3258 Offset: 0x8CC3258 VA: 0x8CC3258 Slot: 19
	public virtual bool Remove(UnicastIPAddressInformation address) { }

	// RVA: 0x8CC32B4 Offset: 0x8CC32B4 VA: 0x8CC32B4 Slot: 20
	public virtual void Clear() { }
}
