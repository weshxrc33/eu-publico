// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITipsButton : MonoBehaviour, ITipsDelegate // TypeDefIndex: 24509
{

	// Fields
	public UIButton m_Button; // 0x20
	public string m_TipsType; // 0x28
	public GameObject m_TipsObject; // 0x30
	public UILabel m_TipsNumLabel; // 0x38
	public Action m_OnTipsVisibilityChanged; // 0x40
	[HideInInspector]
	public ETipsType m_Type; // 0x48

	// Methods

	// RVA: 0x4427F18 Offset: 0x4427F18 VA: 0x4427F18
	private void Awake() { }

	// RVA: 0x4428138 Offset: 0x4428138 VA: 0x4428138
	public void SetTipsType(ETipsType type) { }

	// RVA: 0x442865C Offset: 0x442865C VA: 0x442865C Slot: 4
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x4428328 Offset: 0x4428328 VA: 0x4428328
	private void SetTipNumber(int num) { }

	// RVA: 0x44286F8 Offset: 0x44286F8 VA: 0x44286F8
	private void ClearTipsWhenClick() { }

	// RVA: 0x4428814 Offset: 0x4428814 VA: 0x4428814
	private void OnDestroy() { }

	// RVA: 0x4428954 Offset: 0x4428954 VA: 0x4428954
	public void SetOnTipsVisibilityChanged(Action func) { }

	// RVA: 0x44288EC Offset: 0x44288EC VA: 0x44288EC
	public void ResetTipsVisibilityChanged() { }

	// RVA: 0x44289CC Offset: 0x44289CC VA: 0x44289CC
	public void .ctor() { }
}
