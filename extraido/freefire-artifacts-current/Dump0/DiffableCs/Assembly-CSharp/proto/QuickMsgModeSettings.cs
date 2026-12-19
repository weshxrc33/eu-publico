// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class QuickMsgModeSettings : IMessage // TypeDefIndex: 6822
{

	// Fields
	[ProtoMember(1)]
	public uint mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] roulette; // 0x20

	// Methods

	// RVA: 0x3A87EDC Offset: 0x3A87EDC VA: 0x3A87EDC
	public void .ctor() { }

	// RVA: 0x3A87EE4 Offset: 0x3A87EE4 VA: 0x3A87EE4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
