// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityInfo : IMessage // TypeDefIndex: 7924
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public EActivity.State state; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] multi_state; // 0x20

	// Methods

	// RVA: 0x3BA0488 Offset: 0x3BA0488 VA: 0x3BA0488
	public void .ctor() { }

	// RVA: 0x3BA0490 Offset: 0x3BA0490 VA: 0x3BA0490 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
