// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudPetRacingBillboardController : UIBaseController // TypeDefIndex: 18163
{

	// Fields
	private UIHudPetRacingBillboardView m_View; // 0xB0
	private UITimeLabelHelper m_PrepareCountDownLabel; // 0xB8
	private UITimeLabelHelper m_NewRoundContDownLabel; // 0xC0
	private List<UIHudPetRacerView> racerList; // 0xC8
	private Dictionary<int, uint> racerIDs; // 0xD0
	private int votedIndex; // 0xD8

	// Methods

	// RVA: 0x2668708 Offset: 0x2668708 VA: 0x2668708
	public static ResourceID GetResourceID() { }

	// RVA: 0x26687B4 Offset: 0x26687B4 VA: 0x26687B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2668E2C Offset: 0x2668E2C VA: 0x2668E2C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2669158 Offset: 0x2669158 VA: 0x2669158
	private void OnPhaseChange(uint newPhase, uint phaseEndTime) { }

	// RVA: 0x2669C34 Offset: 0x2669C34 VA: 0x2669C34
	private void Update() { }

	// RVA: 0x2669D18 Offset: 0x2669D18 VA: 0x2669D18
	private void OnAddPetRacer(OnPetracerAddContext ctx) { }

	// RVA: 0x2669EF0 Offset: 0x2669EF0 VA: 0x2669EF0
	private void OnPetVoted(sbyte petIndex) { }

	// RVA: 0x266A064 Offset: 0x266A064 VA: 0x266A064
	private void OnEnterVoteTrigger(int petIndex, bool isTriggerIn) { }

	// RVA: 0x266A2AC Offset: 0x266A2AC VA: 0x266A2AC
	private void OnRacingResult(byte petIndex) { }

	// RVA: 0x266A420 Offset: 0x266A420 VA: 0x266A420
	public void .ctor() { }

	// RVA: 0x266A4E4 Offset: 0x266A4E4 VA: 0x266A4E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x266A4EC Offset: 0x266A4EC VA: 0x266A4EC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
