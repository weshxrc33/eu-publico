// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public struct EntityIndex : IEquatable<EntityIndex> // TypeDefIndex: 38351
{

	// Fields
	[CompilerGenerated]
	private string <ID>k__BackingField; // 0x0
	[CompilerGenerated]
	private uint <Index>k__BackingField; // 0x8

	// Properties
	public string ID { get; set; }
	private uint Index { get; set; }
	public uint UnsafeIndex { get; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x6F8323C Offset: 0x6F8323C VA: 0x6F8323C
	public string get_ID() { }

	[CompilerGenerated]
	// RVA: 0x6F8324C Offset: 0x6F8324C VA: 0x6F8324C
	public void set_ID(string value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x6F8325C Offset: 0x6F8325C VA: 0x6F8325C
	private uint get_Index() { }

	[CompilerGenerated]
	// RVA: 0x6F8326C Offset: 0x6F8326C VA: 0x6F8326C
	public void set_Index(uint value) { }

	// RVA: 0x6F8327C Offset: 0x6F8327C VA: 0x6F8327C
	public uint get_UnsafeIndex() { }

	// RVA: 0x6F8332C Offset: 0x6F8332C VA: 0x6F8332C Slot: 3
	public override string ToString() { }

	[IDTag(1)]
	// RVA: 0x6F833EC Offset: 0x6F833EC VA: 0x6F833EC Slot: 0
	public override bool Equals(object obj) { }

	[IDTag(0)]
	// RVA: 0x6F834E4 Offset: 0x6F834E4 VA: 0x6F834E4 Slot: 4
	public bool Equals(EntityIndex obj) { }

	// RVA: 0x6F835DC Offset: 0x6F835DC VA: 0x6F835DC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x6F8369C Offset: 0x6F8369C VA: 0x6F8369C
	public string <>iFixBaseProxy_ToString() { }

	// RVA: 0x6F8377C Offset: 0x6F8377C VA: 0x6F8377C
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x6F8386C Offset: 0x6F8386C VA: 0x6F8386C
	public int <>iFixBaseProxy_GetHashCode() { }
}
