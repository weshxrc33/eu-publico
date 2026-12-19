// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomEventMatchNPCSettingRes // TypeDefIndex: 9205
{

	// Fields
	[ProtoMember(1)]
	public List<CustomEventMatchNPCStoryDesc> story_descs; // 0x10
	[ProtoMember(2)]
	public List<CustomEventMatchNPCProcessDesc> process_descs; // 0x18
	[ProtoMember(3)]
	public CustomEventMatchNPCSettingDesc setting_desc; // 0x20

	// Methods

	// RVA: 0x3CAF568 Offset: 0x3CAF568 VA: 0x3CAF568
	public void .ctor() { }
}
