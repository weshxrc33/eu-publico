// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomBattleShareWinFriendItemView : MonoBehaviour // TypeDefIndex: 23295
{

	// Fields
	public UIButton HeadButton; // 0x20
	public UINetworkTexture HeadIcon; // 0x28
	public UISprite HeadSprite; // 0x30
	public UISprite FakeSprite; // 0x38
	public UILabel PlayerName; // 0x40
	public UISprite SelectedBG; // 0x48
	public UIEffectSprite ProfileBg; // 0x50
	public GameObject FakeProfileBg; // 0x58
	public UILabel TimesLabel; // 0x60
	public UIToggle FriendToggle; // 0x68
	public GameObject Checkmark; // 0x70
	private TeammateStats m_FriendStats; // 0x78
	private Action<TeammateStats> m_OnSelected; // 0x80
	private Action m_OnDisChoose; // 0x88
	private bool m_Selected; // 0x90
	private bool m_IgnoreToggleChange; // 0x91
	[CompilerGenerated]
	private ulong <AccountId>k__BackingField; // 0x98

	// Properties
	public ulong AccountId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3EFF8F4 Offset: 0x3EFF8F4 VA: 0x3EFF8F4
	public ulong get_AccountId() { }

	[CompilerGenerated]
	// RVA: 0x3EFF8FC Offset: 0x3EFF8FC VA: 0x3EFF8FC
	private void set_AccountId(ulong value) { }

	// RVA: 0x3EFE434 Offset: 0x3EFE434 VA: 0x3EFE434
	public void SetData(TeammateStats friendStats, uint winCount, bool selected, Action<TeammateStats> onSelected, Action onDisChoose) { }

	// RVA: 0x3EFEB34 Offset: 0x3EFEB34 VA: 0x3EFEB34
	public void SetWinCount(uint winCount) { }

	// RVA: 0x3EFEC74 Offset: 0x3EFEC74 VA: 0x3EFEC74
	public void SetSelected(bool selected) { }

	// RVA: 0x3EFFBAC Offset: 0x3EFFBAC VA: 0x3EFFBAC
	private void InitToggle() { }

	// RVA: 0x3EFFE50 Offset: 0x3EFFE50 VA: 0x3EFFE50
	private void OnToggleChanged() { }

	// RVA: 0x3EFF904 Offset: 0x3EFF904 VA: 0x3EFF904
	private void SetHeadPic(TeammateStats friendStats) { }

	// RVA: 0x3EFFD58 Offset: 0x3EFFD58 VA: 0x3EFFD58
	private void SetNodeActive(GameObject node, bool active) { }

	// RVA: 0x3EFFF8C Offset: 0x3EFFF8C VA: 0x3EFFF8C
	public void .ctor() { }
}
