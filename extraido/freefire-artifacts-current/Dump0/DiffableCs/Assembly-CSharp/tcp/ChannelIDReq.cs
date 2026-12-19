// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ChannelIDReq // TypeDefIndex: 1629
{

	// Fields
	[ProtoMember(1)]
	public ulong channel_id; // 0x10
	[ProtoMember(2)]
	public uint channel_type; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string channel_lang; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string channel_secret; // 0x28
	[ProtoMember(5)]
	public ulong message_id; // 0x30
	[ProtoMember(6)]
	public ChannelNewbieProfile profile; // 0x38

	// Methods

	// RVA: 0x2200EB4 Offset: 0x2200EB4 VA: 0x2200EB4
	public void .ctor() { }
}
