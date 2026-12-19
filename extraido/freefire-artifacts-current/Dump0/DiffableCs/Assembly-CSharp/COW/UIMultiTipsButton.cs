// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMultiTipsButton : MonoBehaviour, ITipsDelegate // TypeDefIndex: 24508
{

	// Fields
	public UIButton m_Button; // 0x20
	public GameObject m_TipsObject; // 0x28
	public UILabel m_TipsNumLabel; // 0x30
	public string[] m_TipsTypes; // 0x38
	private List<int> m_Types; // 0x40
	private Dictionary<int, int> m_TipNums; // 0x48
	private bool m_IsClearing; // 0x50

	// Methods

	// RVA: 0x4427084 Offset: 0x4427084 VA: 0x4427084
	private void Awake() { }

	// RVA: 0x44277A0 Offset: 0x44277A0 VA: 0x44277A0 Slot: 4
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x4427500 Offset: 0x4427500 VA: 0x4427500
	private void SetTipNumber(int num) { }

	// RVA: 0x44279F4 Offset: 0x44279F4 VA: 0x44279F4
	private void ClearTipsWhenClick() { }

	// RVA: 0x4427CFC Offset: 0x4427CFC VA: 0x4427CFC
	private void OnDestroy() { }

	// RVA: 0x4427F10 Offset: 0x4427F10 VA: 0x4427F10
	public void .ctor() { }
}
