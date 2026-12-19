// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIHUDUGC_BaseLeaderboard_TeamItemController : UIBaseController // TypeDefIndex: 19555
{

	// Fields
	protected int m_TeamIndex; // 0xAC

	// Properties
	public int TeamIndex { get; }

	// Methods

	// RVA: 0x2C32250 Offset: 0x2C32250 VA: 0x2C32250
	public int get_TeamIndex() { }

	//  Slot: 56
	public abstract UIHUDUGC_BaseLeaderboard_TeammateItemController CreateTeammateItem(Player player);

	//  Slot: 57
	public abstract void DestroyAllTeammateItems(Action<HMGPJFPFGNN> action);

	// RVA: 0x2C322B0 Offset: 0x2C322B0 VA: 0x2C322B0
	public void SetTeamIndex(int teamIndex) { }

	// RVA: 0x2C32318 Offset: 0x2C32318 VA: 0x2C32318
	protected string GetInfoTitle(MDDIIONCGLL infoType) { }

	// RVA: 0x2C324E4 Offset: 0x2C324E4 VA: 0x2C324E4
	protected void .ctor() { }
}
