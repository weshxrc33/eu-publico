// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoInventoryItem : IMessage // TypeDefIndex: 7348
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

	// RVA: 0x3A90AC8 Offset: 0x3A90AC8 VA: 0x3A90AC8
	public void .ctor() { }

	// RVA: 0x3A90B54 Offset: 0x3A90B54 VA: 0x3A90B54 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AttachmentInfo : IMessage // TypeDefIndex: 7346
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public ulong inst_id; // 0x18

	// Methods

	// RVA: 0x3A90E9C Offset: 0x3A90E9C VA: 0x3A90E9C
	public void .ctor() { }

	// RVA: 0x3A90EA4 Offset: 0x3A90EA4 VA: 0x3A90EA4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AttrInfo : IMessage // TypeDefIndex: 7347
{

	// Fields
	[ProtoMember(1)]
	public uint durability; // 0x10

	// Methods

	// RVA: 0x3A90F40 Offset: 0x3A90F40 VA: 0x3A90F40
	public void .ctor() { }

	// RVA: 0x3A90F48 Offset: 0x3A90F48 VA: 0x3A90F48 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
