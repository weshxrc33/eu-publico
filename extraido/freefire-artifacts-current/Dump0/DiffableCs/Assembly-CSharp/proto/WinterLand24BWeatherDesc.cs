// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterLand24BWeatherDesc // TypeDefIndex: 10927
{

	// Fields
	[ProtoMember(1)]
	public uint weather_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string weather_icon; // 0x18
	[ProtoMember(3)]
	public uint cdn_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string title; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string br_desc; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string cs_desc; // 0x38

	// Methods

	// RVA: 0x40ABE54 Offset: 0x40ABE54 VA: 0x40ABE54
	public void .ctor() { }
}
