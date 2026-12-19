// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankingTipsLobby : CSVBaseData, IGetId // TypeDefIndex: 11818
{

	// Fields
	public uint IndexId; // 0x10
	public uint GroupId; // 0x14
	public uint TipsId; // 0x18
	public string TeamIcon; // 0x20
	public uint Frequency; // 0x28
	public uint BROrderId; // 0x2C
	public uint[] BRRank; // 0x30
	public string BRTips; // 0x38
	public string BRSecTips; // 0x40
	public string BRTeamTips; // 0x48
	public uint BRLowerLimit1; // 0x50
	public uint BRLowerLimit2; // 0x54
	public uint[] CSRank; // 0x58
	public uint CSOrderId; // 0x60
	public string CSTips; // 0x68
	public string CSSecTips; // 0x70
	public string CSTeamTips; // 0x78
	public uint CSLowerLimit1; // 0x80
	public uint CSLowerLimit2; // 0x84

	// Methods

	// RVA: 0x4F31934 Offset: 0x4F31934 VA: 0x4F31934 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F31990 Offset: 0x4F31990 VA: 0x4F31990 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F319E8 Offset: 0x4F319E8 VA: 0x4F319E8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F31A40 Offset: 0x4F31A40 VA: 0x4F31A40 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F31A98 Offset: 0x4F31A98 VA: 0x4F31A98 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F31DAC Offset: 0x4F31DAC VA: 0x4F31DAC
	public void .ctor() { }

	// RVA: 0x4F31E34 Offset: 0x4F31E34 VA: 0x4F31E34
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F31E80 Offset: 0x4F31E80 VA: 0x4F31E80
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F31E88 Offset: 0x4F31E88 VA: 0x4F31E88
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F31E90 Offset: 0x4F31E90 VA: 0x4F31E90
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
