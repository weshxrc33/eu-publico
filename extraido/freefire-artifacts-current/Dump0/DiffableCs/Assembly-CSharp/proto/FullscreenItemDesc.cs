// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FullscreenItemDesc : IMessage // TypeDefIndex: 10245
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x14

	// Methods

	// RVA: 0x3DBD2F0 Offset: 0x3DBD2F0 VA: 0x3DBD2F0
	public void .ctor() { }

	// RVA: 0x3DBD2F8 Offset: 0x3DBD2F8 VA: 0x3DBD2F8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
