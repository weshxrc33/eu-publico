// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_MatchInfoTitle_MoreTeamItemController : UIBaseController // TypeDefIndex: 19618
{

	// Fields
	private UIHUDUGC_MatchInfoTitle_MoreTeamItemView m_View; // 0xB0
	private UIHUDUGC_MatchInfoTitleController.MatchInfoTitleData m_ViewData; // 0xB8
	private uint m_TeamIndex; // 0xC0
	private Color m_DefaultColor; // 0xC4

	// Properties
	public uint TeamIndex { get; }

	// Methods

	// RVA: 0x2C78968 Offset: 0x2C78968 VA: 0x2C78968
	public uint get_TeamIndex() { }

	// RVA: 0x2C79048 Offset: 0x2C79048 VA: 0x2C79048
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C790F4 Offset: 0x2C790F4 VA: 0x2C790F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C78A08 Offset: 0x2C78A08 VA: 0x2C78A08
	public void SetViewData(UIHUDUGC_MatchInfoTitleController.MatchInfoTitleData viewData) { }

	// RVA: 0x2C7836C Offset: 0x2C7836C VA: 0x2C7836C
	public void SetData(int rank, MatchTeam team, bool isSelf) { }

	// RVA: 0x2C78648 Offset: 0x2C78648 VA: 0x2C78648
	public void SetFinishTeammateNum(int num) { }

	// RVA: 0x2C78740 Offset: 0x2C78740 VA: 0x2C78740
	public void SetTeamTargetScore(int num, int max) { }

	// RVA: 0x2C79290 Offset: 0x2C79290 VA: 0x2C79290
	public void .ctor() { }

	// RVA: 0x2C79330 Offset: 0x2C79330 VA: 0x2C79330
	public void <>iFixBaseProxy_OnUIInit() { }
}
