// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class AdminAbusePlayerBuffIcons // TypeDefIndex: 15811
{

	// Fields
	private readonly UIGrid m_Grid; // 0x10
	private readonly GameObject m_IconTemplate; // 0x18
	private readonly int m_FirstBuffSiblingIndex; // 0x20
	private readonly UISprite[] m_Icons; // 0x28
	private readonly uint[] m_Tickets; // 0x30
	private readonly uint[] m_RenderedBuffIDs; // 0x38

	// Methods

	// RVA: 0x1AED19C Offset: 0x1AED19C VA: 0x1AED19C
	public void .ctor(UIGrid grid, GameObject knockDownIcon, GameObject bountyIcon, GameObject adminHuntIcon) { }

	// RVA: 0x1AED6FC Offset: 0x1AED6FC VA: 0x1AED6FC
	public void Refresh(bool isDead, bool isKnockDown, bool isBounty, bool isAdminHunt, IList<uint> buffIDs) { }

	// RVA: 0x1AED39C Offset: 0x1AED39C VA: 0x1AED39C
	public void Clear() { }
}
