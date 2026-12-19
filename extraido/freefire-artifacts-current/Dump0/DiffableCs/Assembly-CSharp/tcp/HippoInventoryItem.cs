// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoInventoryItem : IMessage // TypeDefIndex: 2408
{

	// Fields
	[ProtoMember(1)]
	public ulong inst_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x18
	[ProtoMember(3)]
	public uint amount; // 0x1C
	[ProtoMember(4)]
	public List<HippoInventoryItem.AttachmentInfo> attachments; // 0x20
	[ProtoMember(5)]
	public HippoInventoryItem.AttrInfo attr; // 0x28

	// Methods

	// RVA: 0x231518C Offset: 0x231518C VA: 0x231518C
	public void .ctor() { }

	// RVA: 0x2315218 Offset: 0x2315218 VA: 0x2315218 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AttachmentInfo : IMessage // TypeDefIndex: 2406
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public ulong inst_id; // 0x18

	// Methods

	// RVA: 0x2315560 Offset: 0x2315560 VA: 0x2315560
	public void .ctor() { }

	// RVA: 0x2315568 Offset: 0x2315568 VA: 0x2315568 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AttrInfo : IMessage // TypeDefIndex: 2407
{

	// Fields
	[ProtoMember(1)]
	public uint durability; // 0x10

	// Methods

	// RVA: 0x2315604 Offset: 0x2315604 VA: 0x2315604
	public void .ctor() { }

	// RVA: 0x231560C Offset: 0x231560C VA: 0x231560C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
