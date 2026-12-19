// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigHeadData : CSVBaseData // TypeDefIndex: 11290
{

	// Fields
	public uint Lv; // 0x10
	public float HeadScale; // 0x14
	public float HeadShotDamageScale; // 0x18
	public int KillScore; // 0x1C
	public int HeadKillScore; // 0x20
	public int BoostKillScore; // 0x24
	public uint HeadAvatar; // 0x28
	public int NeedKillCount; // 0x2C
	public List<uint> BuffIDs; // 0x30
	public ResourceID EffectID; // 0x38
	public ResourceID HeadIcon; // 0x3C
	public ResourceID LightHeadIcon; // 0x40
	public ResourceID LightOffHeadIcon; // 0x44
	public string Name; // 0x48

	// Methods

	// RVA: 0x4511EB4 Offset: 0x4511EB4 VA: 0x4511EB4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4511F10 Offset: 0x4511F10 VA: 0x4511F10 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45125A4 Offset: 0x45125A4 VA: 0x45125A4
	public void .ctor() { }

	// RVA: 0x451265C Offset: 0x451265C VA: 0x451265C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x45126A8 Offset: 0x45126A8 VA: 0x45126A8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
