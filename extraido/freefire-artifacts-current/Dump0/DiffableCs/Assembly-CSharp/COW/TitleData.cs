// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TitleData : CSVBaseData, IGetId // TypeDefIndex: 11363
{

	// Fields
	public uint iID; // 0x10
	public uint class_type; // 0x14
	public uint sortId; // 0x18
	public string TitleKey; // 0x20
	public string RimResString; // 0x28
	public ResourceID RimRes; // 0x30
	public ResourceID EffectRes; // 0x34
	public float TimeLimit; // 0x38
	public bool IsShow; // 0x3C
	public ResourceID TitleFrameRes; // 0x40
	public float GroupTitleBubbleTime; // 0x44

	// Methods

	// RVA: 0x4637A58 Offset: 0x4637A58 VA: 0x4637A58 Slot: 14
	public uint GetId() { }

	// RVA: 0x4637AB0 Offset: 0x4637AB0 VA: 0x4637AB0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4637B0C Offset: 0x4637B0C VA: 0x4637B0C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4637E50 Offset: 0x4637E50 VA: 0x4637E50
	public void RegisterIconCDNRes() { }

	// RVA: 0x4637F14 Offset: 0x4637F14 VA: 0x4637F14
	public void .ctor() { }

	// RVA: 0x4637FF8 Offset: 0x4637FF8 VA: 0x4637FF8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4638044 Offset: 0x4638044 VA: 0x4638044
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
