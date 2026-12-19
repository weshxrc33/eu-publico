// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RankingTipsPlayAgain : CSVBaseData, IGetId // TypeDefIndex: 11819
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
	public uint BRLowerLimit1; // 0x48
	public uint BRLowerLimit2; // 0x4C
	public uint[] CSRank; // 0x50
	public uint CSOrderId; // 0x58
	public string CSTips; // 0x60
	public string CSSecTips; // 0x68
	public uint CSLowerLimit1; // 0x70
	public uint CSLowerLimit2; // 0x74

	// Methods

	// RVA: 0x4F31E98 Offset: 0x4F31E98 VA: 0x4F31E98 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F31EF4 Offset: 0x4F31EF4 VA: 0x4F31EF4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F31F4C Offset: 0x4F31F4C VA: 0x4F31F4C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F31FA4 Offset: 0x4F31FA4 VA: 0x4F31FA4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F31FFC Offset: 0x4F31FFC VA: 0x4F31FFC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F322B8 Offset: 0x4F322B8 VA: 0x4F322B8
	public void .ctor() { }

	// RVA: 0x4F32340 Offset: 0x4F32340 VA: 0x4F32340
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F3238C Offset: 0x4F3238C VA: 0x4F3238C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F32394 Offset: 0x4F32394 VA: 0x4F32394
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F3239C Offset: 0x4F3239C VA: 0x4F3239C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
