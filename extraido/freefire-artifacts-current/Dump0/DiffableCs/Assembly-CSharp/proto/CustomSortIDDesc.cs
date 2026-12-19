// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomSortIDDesc : IMessage // TypeDefIndex: 11091
{

	// Fields
	[ProtoMember(1)]
	public uint sort_id; // 0x10
	[ProtoMember(2)]
	public uint sort_type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string resource_name; // 0x18

	// Methods

	// RVA: 0x41B0AEC Offset: 0x41B0AEC VA: 0x41B0AEC
	public void .ctor() { }

	// RVA: 0x41B0B50 Offset: 0x41B0B50 VA: 0x41B0B50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
