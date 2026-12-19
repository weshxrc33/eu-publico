// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskHeat : BaseTask // TypeDefIndex: 32031
{

	// Fields
	public UIProgressBar progressBar; // 0x88
	public UIProgressBar targetBarLeft; // 0x90
	public UIProgressBar targetBarRight; // 0x98
	public UICustomHoverButton pressButton; // 0xA0
	public bool clickStop; // 0xA8
	public bool pingpong; // 0xA9
	public float leftRange; // 0xAC
	public float targetRange; // 0xB0
	public float completeTime; // 0xB4
	private float m_CurTime; // 0xB8
	private float m_TargetValue; // 0xBC
	private bool m_IsRun; // 0xC0
	private int m_Dir; // 0xC4

	// Methods

	// RVA: 0x54BADF8 Offset: 0x54BADF8 VA: 0x54BADF8
	private void Awake() { }

	// RVA: 0x54BAF74 Offset: 0x54BAF74 VA: 0x54BAF74 Slot: 4
	public override void OnStart() { }

	// RVA: 0x54BB07C Offset: 0x54BB07C VA: 0x54BB07C
	private void OnPress(bool isPress) { }

	// RVA: 0x54BB1B4 Offset: 0x54BB1B4 VA: 0x54BB1B4
	private void OnClick() { }

	// RVA: 0x54BB100 Offset: 0x54BB100 VA: 0x54BB100
	private void CheckComplete() { }

	// RVA: 0x54BB218 Offset: 0x54BB218 VA: 0x54BB218 Slot: 6
	public override void OnFailure() { }

	// RVA: 0x54BB2BC Offset: 0x54BB2BC VA: 0x54BB2BC Slot: 9
	public override void Resume() { }

	// RVA: 0x54BB350 Offset: 0x54BB350 VA: 0x54BB350 Slot: 8
	public override void Pause() { }

	// RVA: 0x54BB3E4 Offset: 0x54BB3E4 VA: 0x54BB3E4
	private void Update() { }

	// RVA: 0x54BB4E8 Offset: 0x54BB4E8 VA: 0x54BB4E8
	public void .ctor() { }

	// RVA: 0x54BB57C Offset: 0x54BB57C VA: 0x54BB57C
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x54BB580 Offset: 0x54BB580 VA: 0x54BB580
	public void <>iFixBaseProxy_OnFailure() { }

	// RVA: 0x54BB5DC Offset: 0x54BB5DC VA: 0x54BB5DC
	public void <>iFixBaseProxy_Resume() { }

	// RVA: 0x54BB638 Offset: 0x54BB638 VA: 0x54BB638
	public void <>iFixBaseProxy_Pause() { }
}
