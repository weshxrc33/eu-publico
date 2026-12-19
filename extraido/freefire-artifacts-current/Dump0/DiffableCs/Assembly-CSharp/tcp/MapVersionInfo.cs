// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MapVersionInfo : IMessage // TypeDefIndex: 2420
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint map_version; // 0x14
	[ProtoMember(3)]
	public bool resource_released; // 0x18

	// Methods

	// RVA: 0x23167E4 Offset: 0x23167E4 VA: 0x23167E4
	public void .ctor() { }

	// RVA: 0x23167EC Offset: 0x23167EC VA: 0x23167EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
