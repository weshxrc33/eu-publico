// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LivePopupDesc : IMessage // TypeDefIndex: 10614
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string tips; // 0x10
	[ProtoMember(2)]
	public uint tips_start_time; // 0x18
	[ProtoMember(3)]
	public uint tips_end_time; // 0x1C
	[ProtoMember(4)]
	public ECDN.LivePopupTipsType tips_type; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string tips_cdn; // 0x28

	// Methods

	// RVA: 0x3FBACC8 Offset: 0x3FBACC8 VA: 0x3FBACC8
	public void .ctor() { }

	// RVA: 0x3FBAD3C Offset: 0x3FBAD3C VA: 0x3FBAD3C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
