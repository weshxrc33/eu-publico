// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowTransformEmoteNtf // TypeDefIndex: 1884
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public TransformEmoteInfo transform_emote_info; // 0x18
	[ProtoMember(3)]
	public uint transform_emote_state; // 0x20
	[ProtoMember(4)]
	public uint transform_extra_info; // 0x24

	// Methods

	// RVA: 0x220965C Offset: 0x220965C VA: 0x220965C
	public void .ctor() { }
}
