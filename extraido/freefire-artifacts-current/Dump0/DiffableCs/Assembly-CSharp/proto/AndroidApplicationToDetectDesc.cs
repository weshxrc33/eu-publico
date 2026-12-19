// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AndroidApplicationToDetectDesc : IMessage // TypeDefIndex: 10619
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string bundle_identifier; // 0x18

	// Methods

	// RVA: 0x3FBB374 Offset: 0x3FBB374 VA: 0x3FBB374
	public void .ctor() { }

	// RVA: 0x3FBB3D8 Offset: 0x3FBB3D8 VA: 0x3FBB3D8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
