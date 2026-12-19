// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameTriggerMaskData : CSVBaseData // TypeDefIndex: 11587
{

	// Fields
	public uint ID; // 0x10
	public uint Priority; // 0x14
	public ResourceID IconRes; // 0x18
	public uint FollowType; // 0x1C
	public uint MarkType; // 0x20
	public int Deviation; // 0x24
	public float Duration; // 0x28
	public float CoolDown; // 0x2C
	public uint IsBlinkOn; // 0x30
	public uint ShowTime; // 0x34
	public int Zoom; // 0x38
	public uint ProgressColor; // 0x3C

	// Methods

	// RVA: 0x4B41D2C Offset: 0x4B41D2C VA: 0x4B41D2C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B41DE0 Offset: 0x4B41DE0 VA: 0x4B41DE0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B42148 Offset: 0x4B42148 VA: 0x4B42148
	public void .ctor() { }

	// RVA: 0x4B421D0 Offset: 0x4B421D0 VA: 0x4B421D0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B4221C Offset: 0x4B4221C VA: 0x4B4221C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
