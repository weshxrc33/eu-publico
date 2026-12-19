// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCloseFriendSharedSkill : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 25656
{

	// Fields
	public const uint PropID_RequestSharedSkillsSuccess = 1;
	private Action<HttpErrorCode, object> m_ResponseDelegate; // 0x20
	private HashSet<uint> m_SharedSkills; // 0x28
	private ulong m_LastRequestTimeStamp; // 0x30
	private const int RequestCoolDown = 10;
	private bool m_FeatureSwitch; // 0x38
	private Nullable<UIModelCloseFriendSharedSkill.RequestParams> m_RequestParamsCache; // 0x3C
	public bool HasGetSharedSkills; // 0x48

	// Properties
	public HashSet<uint> SharedSkills { get; }

	// Methods

	// RVA: 0x47796B4 Offset: 0x47796B4 VA: 0x47796B4
	public HashSet<uint> get_SharedSkills() { }

	// RVA: 0x4779834 Offset: 0x4779834 VA: 0x4779834 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4779894 Offset: 0x4779894 VA: 0x4779894 Slot: 4
	public override void Init() { }

	// RVA: 0x4779958 Offset: 0x4779958 VA: 0x4779958
	public void SetFeatureSwitch(BuddySkillSettingDesc buddySkillSettingDesc) { }

	// RVA: 0x47799CC Offset: 0x47799CC VA: 0x47799CC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4779A88 Offset: 0x4779A88 VA: 0x4779A88
	public void RequestSharedSkills(bool force = false, uint httpOp = 0) { }

	// RVA: 0x4779C28 Offset: 0x4779C28 VA: 0x4779C28
	private void RequestSharedSkillsInternal(bool force = false, uint httpOp = 0) { }

	// RVA: 0x477A148 Offset: 0x477A148 VA: 0x477A148
	private void RequestSharedSkillsResponse(HttpErrorCode errorCode, object res) { }

	// RVA: 0x477A060 Offset: 0x477A060 VA: 0x477A060
	private void RequestCloseFriendName() { }

	// RVA: 0x4779750 Offset: 0x4779750 VA: 0x4779750
	public bool CloseFriendCanShareSkill() { }

	// RVA: 0x4779F3C Offset: 0x4779F3C VA: 0x4779F3C
	public string GetCloseFriendName() { }

	// RVA: 0x477A378 Offset: 0x477A378 VA: 0x477A378 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x477A5F4 Offset: 0x477A5F4 VA: 0x477A5F4 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x477A680 Offset: 0x477A680 VA: 0x477A680
	public void .ctor() { }

	// RVA: 0x477A688 Offset: 0x477A688 VA: 0x477A688
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x477A690 Offset: 0x477A690 VA: 0x477A690
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct RequestParams // TypeDefIndex: 25655
{

	// Fields
	public bool Force; // 0x0
	public uint HttpOp; // 0x4
}
