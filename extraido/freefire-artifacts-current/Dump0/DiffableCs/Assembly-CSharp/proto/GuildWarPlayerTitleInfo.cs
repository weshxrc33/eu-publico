// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarPlayerTitleInfo // TypeDefIndex: 8031
{

	// Fields
	[ProtoMember(1)]
	public GuildWarTitleInfo info; // 0x10
	[ProtoMember(2)]
	public uint title_id; // 0x18
	public bool is_selected; // 0x1C

	// Methods

	// RVA: 0x3BA47F4 Offset: 0x3BA47F4 VA: 0x3BA47F4
	public void .ctor() { }

	// RVA: 0x3BA481C Offset: 0x3BA481C VA: 0x3BA481C
	private void OnConstructor() { }
}
