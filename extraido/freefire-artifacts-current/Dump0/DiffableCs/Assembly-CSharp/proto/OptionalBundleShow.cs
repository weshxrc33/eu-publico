// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OptionalBundleShow : IMessage // TypeDefIndex: 7806
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public List<OptionalBundleShowData> bundles; // 0x18

	// Methods

	// RVA: 0x3B99278 Offset: 0x3B99278 VA: 0x3B99278
	public void .ctor() { }

	// RVA: 0x3B99304 Offset: 0x3B99304 VA: 0x3B99304 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
