// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PresetRecommendConfigDesc // TypeDefIndex: 11038
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint num_for_each; // 0x18
	[ProtoMember(3)]
	public bool is_show; // 0x1C
	[ProtoMember(4)]
	public bool is_delete_not_whitelist; // 0x1D

	// Methods

	// RVA: 0x40B0AA0 Offset: 0x40B0AA0 VA: 0x40B0AA0
	public void .ctor() { }
}
