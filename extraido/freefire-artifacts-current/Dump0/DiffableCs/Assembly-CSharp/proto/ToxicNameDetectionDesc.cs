// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ToxicNameDetectionDesc // TypeDefIndex: 11132
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool switch; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string api_url; // 0x20
	[ProtoMember(4)]
	public double threshold; // 0x28
	[ProtoMember(5)]
	public uint timeout; // 0x30

	// Methods

	// RVA: 0x41B2A54 Offset: 0x41B2A54 VA: 0x41B2A54
	public void .ctor() { }
}
