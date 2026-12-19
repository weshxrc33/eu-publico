// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudActiveSkillPerksChooseItem : MonoBehaviour // TypeDefIndex: 21082
{

	// Fields
	[Header("Summary")]
	[SerializeField]
	private GameObject SkillSummary; // 0x20
	[SerializeField]
	private UISprite SkillSummarySkillIcon; // 0x28
	[SerializeField]
	private UILabel SkillSummarySkillName; // 0x30
	[SerializeField]
	private UILabel SkillSummarySkillContent; // 0x38
	[Header("Detail")]
	[SerializeField]
	private GameObject SkillDetail; // 0x40
	[SerializeField]
	private UISprite SkillDetailSkillIcon; // 0x48
	[SerializeField]
	private UILabel SkillDetailSkillName; // 0x50
	[SerializeField]
	private UILabel SkillDetailSkillContent; // 0x58
	[Header("Button")]
	[SerializeField]
	private UIButton SwitchViewBtn; // 0x60
	[SerializeField]
	private UIButton SelectBtn; // 0x68
	[SerializeField]
	private GameObject SelectBtnDefaultView; // 0x70
	[SerializeField]
	private Transform SelectBtnActivityPos; // 0x78
	private int m_PerksIdx; // 0x80
	private Action<int> m_ChooseIndexAction; // 0x88
	private string m_Style; // 0x90
	private VisualInstanceHolder m_StyledBtnHolder; // 0x98

	// Methods

	// RVA: 0x33DB038 Offset: 0x33DB038 VA: 0x33DB038
	private void Awake() { }

	// RVA: 0x33D942C Offset: 0x33D942C VA: 0x33D942C
	public void SetData(int perksIdx, uint skillId, Action<int> chooseIndexAction, string style) { }

	// RVA: 0x33DB1E0 Offset: 0x33DB1E0 VA: 0x33DB1E0
	private void TryChangeStyle(string style) { }

	// RVA: 0x33DB3D0 Offset: 0x33DB3D0 VA: 0x33DB3D0
	private void OnSelectClick() { }

	// RVA: 0x33DB460 Offset: 0x33DB460 VA: 0x33DB460
	private void OnSwitchViewClick() { }

	// RVA: 0x33DB514 Offset: 0x33DB514 VA: 0x33DB514
	public void .ctor() { }
}
