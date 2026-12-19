// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EventMissionDesc : IMessage // TypeDefIndex: 10268
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string mission_name; // 0x10
	[ProtoMember(2)]
	public EActivity.EventMissionType mission_type; // 0x18
	[ProtoMember(3)]
	public uint mission_id; // 0x1C

	// Methods

	// RVA: 0x3DBF3F8 Offset: 0x3DBF3F8 VA: 0x3DBF3F8
	public void .ctor() { }

	// RVA: 0x3DBF45C Offset: 0x3DBF45C VA: 0x3DBF45C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
