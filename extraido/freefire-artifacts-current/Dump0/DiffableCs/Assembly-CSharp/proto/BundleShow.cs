// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BundleShow : IMessage // TypeDefIndex: 7805
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public List<BundleShowData> bundles; // 0x18

	// Methods

	// RVA: 0x3B98FE8 Offset: 0x3B98FE8 VA: 0x3B98FE8
	public void .ctor() { }

	// RVA: 0x3B99074 Offset: 0x3B99074 VA: 0x3B99074 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
