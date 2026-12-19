// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChestLayoutDesc : IMessage // TypeDefIndex: 10413
{

	// Fields
	[ProtoMember(1)]
	public uint layout_id; // 0x10
	[ProtoMember(2)]
	public float layout_posx; // 0x14
	[ProtoMember(3)]
	public float layout_posy; // 0x18
	[ProtoMember(4)]
	public uint layout_type; // 0x1C

	// Methods

	// RVA: 0x3EC3190 Offset: 0x3EC3190 VA: 0x3EC3190
	public void .ctor() { }

	// RVA: 0x3EC3198 Offset: 0x3EC3198 VA: 0x3EC3198 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
