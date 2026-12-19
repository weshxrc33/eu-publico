// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBundleRes : IMessage // TypeDefIndex: 7780
{

	// Fields
	[ProtoMember(1)]
	public List<BundleShow> bundle_show; // 0x10
	[ProtoMember(2)]
	public List<BundleUpdateLocalDesc> bundle_update_locals; // 0x18

	// Methods

	// RVA: 0x3A9B10C Offset: 0x3A9B10C VA: 0x3A9B10C
	public void .ctor() { }

	// RVA: 0x3A9B1EC Offset: 0x3A9B1EC VA: 0x3A9B1EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
