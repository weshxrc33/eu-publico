// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureTeamCreatePopupWindowTypeItemController : UIBaseController // TypeDefIndex: 16824
{

	// Fields
	private UIPaymentSquadTreasureTeamCreatePopupWindowTypeItemView m_View; // 0xB0
	private ESquadTreasureTeamState m_TeamState; // 0xB8
	private const string m_SelectedColorStr = "#FFBA00";
	private const string m_UnSelectedColorStr = "#959595";

	// Methods

	// RVA: 0x1F55794 Offset: 0x1F55794 VA: 0x1F55794
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F55848 Offset: 0x1F55848 VA: 0x1F55848 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F55A7C Offset: 0x1F55A7C VA: 0x1F55A7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F541FC Offset: 0x1F541FC VA: 0x1F541FC
	public void SetData(ESquadTreasureTeamState type) { }

	// RVA: 0x1F5452C Offset: 0x1F5452C VA: 0x1F5452C
	public ESquadTreasureTeamState GetTeamState() { }

	// RVA: 0x1F55AE0 Offset: 0x1F55AE0 VA: 0x1F55AE0
	private string GetLabelText(ESquadTreasureTeamState state) { }

	// RVA: 0x1F55C64 Offset: 0x1F55C64 VA: 0x1F55C64
	private string GetDetailText(ESquadTreasureTeamState state) { }

	// RVA: 0x1F5458C Offset: 0x1F5458C VA: 0x1F5458C
	public void SetSelected(bool isSelected) { }

	// RVA: 0x1F55DE8 Offset: 0x1F55DE8 VA: 0x1F55DE8
	private void RefreshDetailLabelColor(bool isSelected) { }

	// RVA: 0x1F55EE0 Offset: 0x1F55EE0 VA: 0x1F55EE0
	private void OnBtnClick() { }

	// RVA: 0x1F55FA8 Offset: 0x1F55FA8 VA: 0x1F55FA8
	public void .ctor() { }

	// RVA: 0x1F56030 Offset: 0x1F56030 VA: 0x1F56030
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F56038 Offset: 0x1F56038 VA: 0x1F56038
	public void <>iFixBaseProxy_OnUIDestory() { }
}
