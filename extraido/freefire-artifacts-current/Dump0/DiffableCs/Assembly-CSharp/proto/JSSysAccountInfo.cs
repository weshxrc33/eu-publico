// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class JSSysAccountInfo // TypeDefIndex: 10145
{

	// Fields
	[ProtoMember(1)]
	public bool is_claimed_collection; // 0x10
	[ProtoMember(2)]
	public List<JSSysEvent> events; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] progress_events; // 0x20

	// Methods

	// RVA: 0x3DBB074 Offset: 0x3DBB074 VA: 0x3DBB074
	public void .ctor() { }
}
