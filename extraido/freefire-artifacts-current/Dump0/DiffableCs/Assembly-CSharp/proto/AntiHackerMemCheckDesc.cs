// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiHackerMemCheckDesc // TypeDefIndex: 10936
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string client_version; // 0x10
	[ProtoMember(2)]
	public uint platform_type; // 0x18
	[ProtoMember(3)]
	public uint channel_type; // 0x1C
	[ProtoMember(4)]
	public uint cpu_type; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string check_info; // 0x28
	[ProtoMember(6)]
	public uint percent; // 0x30

	// Methods

	// RVA: 0x40AC604 Offset: 0x40AC604 VA: 0x40AC604
	public void .ctor() { }
}
