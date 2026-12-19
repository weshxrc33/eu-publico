// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFFWSFlameBigMapInfoController : UIBaseController // TypeDefIndex: 20464
{

	// Fields
	private UIFFWSFlameBigMapInfoView m_View; // 0xB0
	private Dictionary<HMGPJFPFGNN, UIBigmapFFWSFlagTeammateView> m_BigmapFFWSFlagTeammateViews; // 0xB8

	// Methods

	// RVA: 0x30ABF2C Offset: 0x30ABF2C VA: 0x30ABF2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x30ABFE0 Offset: 0x30ABFE0 VA: 0x30ABFE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30AC6F0 Offset: 0x30AC6F0 VA: 0x30AC6F0
	private void OnPlayerFFWSFlagChange(Player ctx) { }

	// RVA: 0x30AC36C Offset: 0x30AC36C VA: 0x30AC36C
	private void ShowFFWSFlag() { }

	// RVA: 0x30ACBB8 Offset: 0x30ACBB8 VA: 0x30ACBB8
	private void OnTeamKillCountChange(int teamId, int count) { }

	// RVA: 0x30ACFF0 Offset: 0x30ACFF0 VA: 0x30ACFF0
	public void ShowTeammateInfo() { }

	// RVA: 0x30ACD40 Offset: 0x30ACD40 VA: 0x30ACD40
	private void UpdateTeamKillCount() { }

	// RVA: 0x30AD514 Offset: 0x30AD514 VA: 0x30AD514
	private UIBigmapFFWSFlagTeammateView CreateTeammateView() { }

	// RVA: 0x30AD6A0 Offset: 0x30AD6A0 VA: 0x30AD6A0
	private int OnItemSort(Transform x, Transform y) { }

	// RVA: 0x30AD848 Offset: 0x30AD848 VA: 0x30AD848 Slot: 56
	public virtual void OnAddPlayer(GEvent param) { }

	// RVA: 0x30AC7FC Offset: 0x30AC7FC VA: 0x30AC7FC
	private Player GetLocalOrFriendTrackPlayer() { }

	// RVA: 0x30ADA6C Offset: 0x30ADA6C VA: 0x30ADA6C
	public void .ctor() { }

	// RVA: 0x30ADAF4 Offset: 0x30ADAF4 VA: 0x30ADAF4
	public void <>iFixBaseProxy_OnUIInit() { }
}
