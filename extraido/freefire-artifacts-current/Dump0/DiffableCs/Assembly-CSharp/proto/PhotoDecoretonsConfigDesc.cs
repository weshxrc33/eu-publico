// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PhotoDecoretonsConfigDesc : IMessage // TypeDefIndex: 10807
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public long show_time; // 0x18
	[ProtoMember(4)]
	public long stop_show_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string preview_icon; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string name; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] ban_operation; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string resource_name; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public float[] default_show_pos; // 0x48

	// Methods

	// RVA: 0x3FC4D5C Offset: 0x3FC4D5C VA: 0x3FC4D5C
	public void .ctor() { }

	// RVA: 0x3FC4DE0 Offset: 0x3FC4DE0 VA: 0x3FC4DE0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
