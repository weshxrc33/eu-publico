// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WishlistOutItemChannelInfo // TypeDefIndex: 1917
{

	// Fields
	[ProtoMember(1)]
	public uint channel_type; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string back_fields; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string back_fields2; // 0x30

	// Methods

	// RVA: 0x2209CB0 Offset: 0x2209CB0 VA: 0x2209CB0
	public void .ctor() { }
}
