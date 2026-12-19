// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAvatarSkillTipsController : UIPopupWindowController // TypeDefIndex: 19771
{

	// Fields
	private UIAvatarSkillTipsView m_View; // 0xF0
	private List<AvatarSkillData> m_List; // 0xF8
	private int m_skillLength; // 0x100
	private const float m_HeightSpace = 40;
	private Vector3 m_Pos; // 0x104
	private bool m_StayInCenter; // 0x110
	private Color32 Yellow; // 0x114
	private Color32 Blue; // 0x118
	private Color32 Green; // 0x11C
	private float m_SkillNameDefaultX; // 0x120
	private float m_SkillTypeDefaultX; // 0x124
	private float m_SkillDescDefaultY; // 0x128
	private int m_BGDefaultWidth; // 0x12C
	private const float PROFILE_PADDING = 7;
	private UIModelAvatarProfile m_Model; // 0x130

	// Methods

	// RVA: 0x2D77F90 Offset: 0x2D77F90 VA: 0x2D77F90
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D7803C Offset: 0x2D7803C VA: 0x2D7803C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D784BC Offset: 0x2D784BC VA: 0x2D784BC
	private void OnMaskClick() { }

	// RVA: 0x2D78520 Offset: 0x2D78520 VA: 0x2D78520 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2D78590 Offset: 0x2D78590 VA: 0x2D78590
	public void SetDepth(int depth) { }

	// RVA: 0x2D7860C Offset: 0x2D7860C VA: 0x2D7860C Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x2D787A4 Offset: 0x2D787A4 VA: 0x2D787A4
	private void _OnClose() { }

	[IDTag(0)]
	// RVA: 0x2D78808 Offset: 0x2D78808 VA: 0x2D78808
	private void _OnClose(string data) { }

	[IDTag(1)]
	// RVA: 0x2D78874 Offset: 0x2D78874 VA: 0x2D78874
	public void RefreshData(Vector3 worldPosition, AvatarSkillData data, bool stayInCenter = false, bool detailTipsRule = false, bool showCharacterProfile = false) { }

	[IDTag(0)]
	// RVA: 0x2D79528 Offset: 0x2D79528 VA: 0x2D79528
	public void RefreshData(Vector3 worldPosition, string name, string desc) { }

	// RVA: 0x2D79680 Offset: 0x2D79680 VA: 0x2D79680
	public void RefreshDataForOnlyDesc(Vector3 worldPosition, string desc) { }

	// RVA: 0x2D78B60 Offset: 0x2D78B60 VA: 0x2D78B60
	private void RefreshCharacterProfile(uint avatarId) { }

	// RVA: 0x2D78CB8 Offset: 0x2D78CB8 VA: 0x2D78CB8
	private void AdjustLayout(bool showCharacterProfile) { }

	// RVA: 0x2D797D0 Offset: 0x2D797D0 VA: 0x2D797D0
	private void SetLocalPositionX(Transform tr, float x) { }

	// RVA: 0x2D79864 Offset: 0x2D79864 VA: 0x2D79864
	private void SetLocalPositionY(Transform tr, float y) { }

	// RVA: 0x2D798F8 Offset: 0x2D798F8 VA: 0x2D798F8
	private int GetTypeByPos(Vector3 pos) { }

	// RVA: 0x2D78EE0 Offset: 0x2D78EE0 VA: 0x2D78EE0
	private void RefreshNewState(bool detailTipsRule = false, bool isNoTitle = false) { }

	// RVA: 0x2D79A68 Offset: 0x2D79A68 VA: 0x2D79A68
	public void .ctor() { }

	// RVA: 0x2D79A88 Offset: 0x2D79A88 VA: 0x2D79A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D79A90 Offset: 0x2D79A90 VA: 0x2D79A90
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2D79A98 Offset: 0x2D79A98 VA: 0x2D79A98
	public void <>iFixBaseProxy_OnUIDestory() { }
}
