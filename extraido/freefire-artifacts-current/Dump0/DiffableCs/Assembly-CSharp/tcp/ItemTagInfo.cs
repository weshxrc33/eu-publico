// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ItemTagInfo : IMessage // TypeDefIndex: 2404
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint series_id; // 0x14
	[ProtoMember(3)]
	public uint num_id; // 0x18

	// Methods

	// RVA: 0x2314FC4 Offset: 0x2314FC4 VA: 0x2314FC4
	public void .ctor() { }

	// RVA: 0x2314FCC Offset: 0x2314FCC VA: 0x2314FCC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
