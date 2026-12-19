// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EighthInfiniteEffectData : CSVBaseData, IGetId // TypeDefIndex: 11445
{

	// Fields
	public string DescParam; // 0x10
	public string Params; // 0x18
	public string EffectName; // 0x20
	public string EffectDesc; // 0x28
	public string BRLandGetTipsKey; // 0x30
	public string FlyToUIName; // 0x38
	public string FlyToUIView; // 0x40
	public uint Id; // 0x48
	public uint DurationTime; // 0x4C
	public uint Type; // 0x50
	public ResourceID IconRes; // 0x54

	// Methods

	// RVA: 0x488107C Offset: 0x488107C VA: 0x488107C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x48810D8 Offset: 0x48810D8 VA: 0x48810D8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4881130 Offset: 0x4881130 VA: 0x4881130 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4881188 Offset: 0x4881188 VA: 0x4881188 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x48811E0 Offset: 0x48811E0 VA: 0x48811E0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x488144C Offset: 0x488144C VA: 0x488144C
	public void .ctor() { }

	// RVA: 0x48814D4 Offset: 0x48814D4 VA: 0x48814D4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4881520 Offset: 0x4881520 VA: 0x4881520
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4881528 Offset: 0x4881528 VA: 0x4881528
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4881530 Offset: 0x4881530 VA: 0x4881530
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
