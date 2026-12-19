// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2TeamLimitTipsController : UIPopupWindowController // TypeDefIndex: 17591
{

	// Fields
	private UILobbyV2TeamLimitTipsView m_View; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private readonly Color SoftIsolationIconColor; // 0x100
	private readonly Color HardIsolationIconColor; // 0x110

	// Methods

	// RVA: 0x236C69C Offset: 0x236C69C VA: 0x236C69C
	public static ResourceID GetResourceID() { }

	// RVA: 0x236C750 Offset: 0x236C750 VA: 0x236C750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x236CA20 Offset: 0x236CA20 VA: 0x236CA20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x236CA84 Offset: 0x236CA84 VA: 0x236CA84 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x236CAE4 Offset: 0x236CAE4 VA: 0x236CAE4 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x236CB50 Offset: 0x236CB50 VA: 0x236CB50
	public void SetViewData() { }

	// RVA: 0x236CFE0 Offset: 0x236CFE0 VA: 0x236CFE0
	public void SetPosition(Vector3 worldPosition) { }

	// RVA: 0x236D098 Offset: 0x236D098 VA: 0x236D098
	public void SetLocalPosition(Vector3 localPositionOffset) { }

	// RVA: 0x236CC40 Offset: 0x236CC40 VA: 0x236CC40
	private void RefreshText() { }

	// RVA: 0x236D18C Offset: 0x236D18C VA: 0x236D18C
	private string GetTeamRankLimitRuleTipDesc() { }

	// RVA: 0x236CD8C Offset: 0x236CD8C VA: 0x236CD8C
	private void RefreshRankIcons() { }

	// RVA: 0x236CEE4 Offset: 0x236CEE4 VA: 0x236CEE4
	private void RefreshIconColor() { }

	// RVA: 0x236D56C Offset: 0x236D56C VA: 0x236D56C
	private void GetTeamRankRangeMembers(out GroupMemberInfo lowRankMember, out GroupMemberInfo highRankMember) { }

	// RVA: 0x236D92C Offset: 0x236D92C VA: 0x236D92C
	private uint GetMemberRankByMatchMode(GroupMemberInfo member) { }

	// RVA: 0x236D724 Offset: 0x236D724 VA: 0x236D724
	private ResourceID GetMemberRankIconByMatchMode(GroupMemberInfo member, uint matchMode) { }

	// RVA: 0x236D9FC Offset: 0x236D9FC VA: 0x236D9FC
	public void .ctor() { }

	// RVA: 0x236DA18 Offset: 0x236DA18 VA: 0x236DA18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x236DA20 Offset: 0x236DA20 VA: 0x236DA20
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x236DA28 Offset: 0x236DA28 VA: 0x236DA28
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x236DA30 Offset: 0x236DA30 VA: 0x236DA30
	public int <>iFixBaseProxy_MinGroupDepth() { }
}
