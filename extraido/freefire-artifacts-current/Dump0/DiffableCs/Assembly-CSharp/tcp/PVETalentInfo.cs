// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PVETalentInfo : IMessage // TypeDefIndex: 2351
{

	// Fields
	[ProtoMember(2, IsPacked = true)]
	public uint[] talent_ids; // 0x10

	// Methods

	// RVA: 0x22111F0 Offset: 0x22111F0 VA: 0x22111F0
	public void .ctor() { }

	// RVA: 0x22111F8 Offset: 0x22111F8 VA: 0x22111F8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
