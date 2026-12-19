// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCombatCounterController : UIBaseController // TypeDefIndex: 15061
{

	// Fields
	private UINB2RESYSCombatCounterView m_View; // 0xB0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xB8
	public Action OnQTEButtonClick; // 0xC0

	// Methods

	// RVA: 0x1838C5C Offset: 0x1838C5C VA: 0x1838C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1838D08 Offset: 0x1838D08 VA: 0x1838D08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1838F8C Offset: 0x1838F8C VA: 0x1838F8C
	private void OnQTEButton() { }

	// RVA: 0x18351FC Offset: 0x18351FC VA: 0x18351FC
	public void OnCounterReady(int role) { }

	// RVA: 0x18381F8 Offset: 0x18381F8 VA: 0x18381F8
	public List<int> GetQTEAnimStep() { }

	// RVA: 0x18385D0 Offset: 0x18385D0 VA: 0x18385D0
	public void PlayQTEAnimFromFrame(int frame) { }

	// RVA: 0x183518C Offset: 0x183518C VA: 0x183518C
	public void SetCounterButtonActive(bool active) { }

	// RVA: 0x1838900 Offset: 0x1838900 VA: 0x1838900
	public void PlayCounterAnimFromBeginning() { }

	// RVA: 0x18382DC Offset: 0x18382DC VA: 0x18382DC
	public void StopCounterAnim() { }

	// RVA: 0x1838344 Offset: 0x1838344 VA: 0x1838344
	public void SampleCounterAnim(int frame) { }

	// RVA: 0x1839000 Offset: 0x1839000 VA: 0x1839000
	public void .ctor() { }

	// RVA: 0x1839088 Offset: 0x1839088 VA: 0x1839088
	public void <>iFixBaseProxy_OnUIInit() { }
}
