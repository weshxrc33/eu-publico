// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClientReissueItemData // TypeDefIndex: 26628
{

	// Fields
	public EClientReissueItemType ClientReissueItemType; // 0x10
	public DateTime DateTime; // 0x18
	public uint ClaimTime; // 0x20
	public Dictionary<uint, uint> AwardStatusDic; // 0x28
	public List<ClientReissueAward> Awards; // 0x30
	public Dictionary<uint, List<ClientReissueAward>> AwardsDic; // 0x38

	// Methods

	// RVA: 0x4ADF2E4 Offset: 0x4ADF2E4 VA: 0x4ADF2E4
	public EClientReissueAwardStatus GetAwardStatus() { }

	// RVA: 0x4ADF480 Offset: 0x4ADF480 VA: 0x4ADF480
	public List<ClientReissueAward> GetShowAwards() { }

	// RVA: 0x4ADF7A4 Offset: 0x4ADF7A4 VA: 0x4ADF7A4
	public void .ctor() { }
}
