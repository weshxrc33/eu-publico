// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HyperBookInfo // TypeDefIndex: 9152
{

	// Fields
	[ProtoMember(1)]
	public uint book_id; // 0x10
	[ProtoMember(2)]
	public List<HyperBookPage> pages; // 0x18
	[ProtoMember(3)]
	public uint spin_num; // 0x20

	// Methods

	// RVA: 0x3CACFE4 Offset: 0x3CACFE4 VA: 0x3CACFE4
	public void .ctor() { }
}
