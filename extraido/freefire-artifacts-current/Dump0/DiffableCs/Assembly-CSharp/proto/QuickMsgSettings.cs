// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class QuickMsgSettings : IMessage // TypeDefIndex: 6821
{

	// Fields
	[ProtoMember(1)]
	public uint voice; // 0x10
	[ProtoMember(2)]
	public List<QuickMsgModeSettings> mode_settings; // 0x18

	// Methods

	// RVA: 0x3A87C4C Offset: 0x3A87C4C VA: 0x3A87C4C
	public void .ctor() { }

	// RVA: 0x3A87CD8 Offset: 0x3A87CD8 VA: 0x3A87CD8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
