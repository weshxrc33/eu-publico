// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoadoutModePresetCorrelationDesc : IMessage // TypeDefIndex: 10259
{

	// Fields
	[ProtoMember(1)]
	public uint mode_id; // 0x10
	[ProtoMember(2)]
	public uint correlation_mode_id; // 0x14

	// Methods

	// RVA: 0x3DBE200 Offset: 0x3DBE200 VA: 0x3DBE200
	public void .ctor() { }

	// RVA: 0x3DBE208 Offset: 0x3DBE208 VA: 0x3DBE208 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
