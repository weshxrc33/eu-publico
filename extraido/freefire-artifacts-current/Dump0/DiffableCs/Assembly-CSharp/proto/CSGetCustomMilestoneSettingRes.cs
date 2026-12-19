// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomMilestoneSettingRes // TypeDefIndex: 9323
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public List<CustomMilestoneProgressDesc> progress; // 0x18
	[ProtoMember(3)]
	public CustomMilestoneSettingDesc setting; // 0x20
	[ProtoMember(4)]
	public List<CustomMilestoneShareDesc> shares; // 0x28

	// Methods

	// RVA: 0x3CB16A0 Offset: 0x3CB16A0 VA: 0x3CB16A0
	public void .ctor() { }
}
