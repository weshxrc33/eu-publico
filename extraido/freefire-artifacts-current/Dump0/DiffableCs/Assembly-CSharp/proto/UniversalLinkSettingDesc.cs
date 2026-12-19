// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UniversalLinkSettingDesc : IMessage // TypeDefIndex: 10399
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string universal_link; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string deep_link; // 0x18
	[ProtoMember(3)]
	public uint start_time; // 0x20
	[ProtoMember(4)]
	public uint end_time; // 0x24

	// Methods

	// RVA: 0x3EC1354 Offset: 0x3EC1354 VA: 0x3EC1354
	public void .ctor() { }

	// RVA: 0x3EC13C8 Offset: 0x3EC13C8 VA: 0x3EC13C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
