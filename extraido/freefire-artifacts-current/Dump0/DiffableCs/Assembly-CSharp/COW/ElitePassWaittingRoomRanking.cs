// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ElitePassWaittingRoomRanking : MonoBehaviour // TypeDefIndex: 16608
{

	// Fields
	public UILabel m_Nickname; // 0x20
	public UILabel m_BadgeCount; // 0x28
	public UISprite m_IconSprite; // 0x30
	public GameObject m_BPCon; // 0x38
	public UISprite m_BPIconSprite; // 0x40
	public UISprite m_BPBgSprite; // 0x48
	public GameObject m_BPMaxLevelVFX; // 0x50
	public UISprite m_PinIcon; // 0x58
	public GameObject m_CelebrityEffect; // 0x60
	public bool m_FixNamePosition; // 0x68
	public Transform BRCSRankUIContianer; // 0x70
	private UIBRRankIconController m_BRRankIconController; // 0x78
	private UICSRankIconController m_CSRankIconController; // 0x80

	// Methods

	// RVA: 0x1E56A2C Offset: 0x1E56A2C VA: 0x1E56A2C
	public void SetData(string name, uint count, uint id, uint pinId = 0, bool isCelebrity = false, bool useSpriteText = false, bool isFP = true) { }

	// RVA: 0x1E57248 Offset: 0x1E57248 VA: 0x1E57248
	public void ResetMode() { }

	// RVA: 0x1E5778C Offset: 0x1E5778C VA: 0x1E5778C
	public void SetSocialModeRankData(UIBaseController parentUI, UIInGameRankBillboardController.PBCNFOFJIPL rankType, string rankIconSpriteName, string name, bool isFP, uint uintRankValue, uint rankParam1, uint rankParam2) { }

	// RVA: 0x1E5758C Offset: 0x1E5758C VA: 0x1E5758C
	private void ShowNormalIconSprite(bool isShow) { }

	// RVA: 0x1E5768C Offset: 0x1E5768C VA: 0x1E5768C
	private void ShowCount(bool isShow) { }

	// RVA: 0x1E5803C Offset: 0x1E5803C VA: 0x1E5803C
	public Transform GetPrivilegeIconTransform() { }

	// RVA: 0x1E58118 Offset: 0x1E58118 VA: 0x1E58118
	public void .ctor() { }
}
