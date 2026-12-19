// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TransformEmoteInfo : IMessage // TypeDefIndex: 1883
{

	// Fields
	[ProtoMember(1)]
	public uint transform_emote_id; // 0x10
	[ProtoMember(2)]
	public uint transform_level; // 0x14

	// Methods

	// RVA: 0x22095D8 Offset: 0x22095D8 VA: 0x22095D8
	public void .ctor() { }

	// RVA: 0x22095E0 Offset: 0x22095E0 VA: 0x22095E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
