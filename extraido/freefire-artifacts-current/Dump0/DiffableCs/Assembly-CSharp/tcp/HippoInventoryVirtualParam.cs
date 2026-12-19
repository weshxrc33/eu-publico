// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoInventoryVirtualParam : IMessage // TypeDefIndex: 2410
{

	// Fields
	[ProtoMember(1)]
	public uint type; // 0x10
	[ProtoMember(2)]
	public uint val; // 0x14

	// Methods

	// RVA: 0x2315848 Offset: 0x2315848 VA: 0x2315848
	public void .ctor() { }

	// RVA: 0x2315850 Offset: 0x2315850 VA: 0x2315850 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
