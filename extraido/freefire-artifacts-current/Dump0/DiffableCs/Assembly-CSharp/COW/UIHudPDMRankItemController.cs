// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPDMRankItemController : UIBaseController // TypeDefIndex: 21755
{

	// Fields
	private UIHudPDMRankItemView m_View; // 0xB0
	private HMGPJFPFGNN m_PlayerID; // 0xB8
	private int m_Rank; // 0xD0
	private Color m_GrayColor; // 0xD4
	private float m_EndAniTime; // 0xE4
	private uint[] m_Infos; // 0xE8
	private MutableString m_TextBuilder; // 0xF0

	// Properties
	public float EndAnimTime { get; }

	// Methods

	// RVA: 0x377E4E8 Offset: 0x377E4E8 VA: 0x377E4E8
	public float get_EndAnimTime() { }

	// RVA: 0x377F450 Offset: 0x377F450 VA: 0x377F450
	public static ResourceID GetResourceID() { }

	// RVA: 0x377F4FC Offset: 0x377F4FC VA: 0x377F4FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x377C9C0 Offset: 0x377C9C0 VA: 0x377C9C0
	public void SetPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x377E7A8 Offset: 0x377E7A8 VA: 0x377E7A8
	public void SetRank(int rank) { }

	// RVA: 0x377E814 Offset: 0x377E814 VA: 0x377E814
	public HMGPJFPFGNN GetPlayerID() { }

	// RVA: 0x377F060 Offset: 0x377F060 VA: 0x377F060
	public uint[] GetPlayerInfo() { }

	// RVA: 0x377EA80 Offset: 0x377EA80 VA: 0x377EA80
	public void SetColorWithSelfRank(int selfRank) { }

	// RVA: 0x377D648 Offset: 0x377D648 VA: 0x377D648
	public void RefreshViewData() { }

	// RVA: 0x377CBB0 Offset: 0x377CBB0 VA: 0x377CBB0
	public void SetSelf() { }

	// RVA: 0x377DCF0 Offset: 0x377DCF0 VA: 0x377DCF0
	public void StartPlaySelfAnim(bool up) { }

	// RVA: 0x377BC0C Offset: 0x377BC0C VA: 0x377BC0C
	public void StopPlaySelfAnim() { }

	// RVA: 0x377E430 Offset: 0x377E430 VA: 0x377E430
	public void PlayEndAnim() { }

	// RVA: 0x377BB70 Offset: 0x377BB70 VA: 0x377BB70
	public void PlayResetAnim() { }

	// RVA: 0x377C6A8 Offset: 0x377C6A8 VA: 0x377C6A8
	public void PlayFirstRankAnim() { }

	// RVA: 0x377F75C Offset: 0x377F75C VA: 0x377F75C
	private float GetEndAnimTime() { }

	// RVA: 0x377F868 Offset: 0x377F868 VA: 0x377F868
	public void .ctor() { }

	// RVA: 0x377F948 Offset: 0x377F948 VA: 0x377F948
	public void <>iFixBaseProxy_OnUIInit() { }
}
