// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventMovieDesc : IMessage // TypeDefIndex: 10537
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.EventID event_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string movie_url; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string frame_image_cdn; // 0x20

	// Methods

	// RVA: 0x3FB85A8 Offset: 0x3FB85A8 VA: 0x3FB85A8
	public void .ctor() { }

	// RVA: 0x3FB861C Offset: 0x3FB861C VA: 0x3FB861C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
