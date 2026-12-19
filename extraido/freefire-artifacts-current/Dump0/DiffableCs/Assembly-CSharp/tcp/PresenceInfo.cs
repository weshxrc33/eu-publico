// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PresenceInfo : IMessage // TypeDefIndex: 2059
{

	// Fields
	[ProtoMember(1)]
	public ulong i; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string r; // 0x18
	[ProtoMember(3)]
	public uint p; // 0x20
	[ProtoMember(4)]
	public long update_time; // 0x28
	[ProtoMember(5)]
	public uint m; // 0x30
	[ProtoMember(6)]
	public uint g; // 0x34
	[ProtoMember(7)]
	public uint a; // 0x38
	[ProtoMember(8)]
	public ulong gi; // 0x40
	[ProtoMember(9)]
	public uint gmc; // 0x48
	[ProtoMember(10)]
	public uint grm; // 0x4C
	[ProtoMember(11)]
	public uint ss; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string wsc; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string wsn; // 0x60
	[ProtoMember(14)]
	public uint sp; // 0x68
	[ProtoMember(15)]
	public ulong ri; // 0x70
	[ProtoMember(16)]
	public uint rt; // 0x78
	[ProtoMember(17)]
	public uint rmc; // 0x7C
	[ProtoMember(18)]
	public uint rmmc; // 0x80
	[ProtoMember(19)]
	public uint es; // 0x84
	[ProtoMember(20)]
	public bool hj; // 0x88

	// Methods

	// RVA: 0x220BB00 Offset: 0x220BB00 VA: 0x220BB00
	public void .ctor() { }

	// RVA: 0x220BB84 Offset: 0x220BB84 VA: 0x220BB84 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
