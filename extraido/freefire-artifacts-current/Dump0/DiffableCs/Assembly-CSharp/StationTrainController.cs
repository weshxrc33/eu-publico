// Dll : Assembly-CSharp.dll
// Namespace: 
public class StationTrainController : MonoBehaviour // TypeDefIndex: 61
{

	// Fields
	public Animator TrainAnimator; // 0x20
	public Animator EffectAnimator; // 0x28
	public List<Renderer> TrainRenderList; // 0x30
	public Transform PortalStart; // 0x38
	public Transform PortalEnd; // 0x40
	public Transform TrainMoveRoot; // 0x48
	private List<Material> m_TrainMatList; // 0x50
	private int m_Custom_PlaneNormalID; // 0x58
	private int m_Custom_PlanePosID; // 0x5C
	private const string EnterAnim = "Enter";
	private const string LeaveAnim = "Leave";
	private const string IdleAnim = "Idle";
	public StationTrainController.EState m_State; // 0x60

	// Methods

	// RVA: 0x15447DC Offset: 0x15447DC VA: 0x15447DC
	private void Awake() { }

	// RVA: 0x1544838 Offset: 0x1544838 VA: 0x1544838
	private void Start() { }

	// RVA: 0x1544A1C Offset: 0x1544A1C VA: 0x1544A1C
	public void PlayEnterStation() { }

	// RVA: 0x1544AB8 Offset: 0x1544AB8 VA: 0x1544AB8
	public void PlayLeaveStation() { }

	// RVA: 0x1544B54 Offset: 0x1544B54 VA: 0x1544B54
	public void PlayIdle() { }

	// RVA: 0x1544D88 Offset: 0x1544D88 VA: 0x1544D88
	public void CloseTeleportEffect() { }

	// RVA: 0x1544DE4 Offset: 0x1544DE4 VA: 0x1544DE4
	private void Update() { }

	// RVA: 0x1544BD4 Offset: 0x1544BD4 VA: 0x1544BD4
	private void ProcessMatEnter() { }

	// RVA: 0x1544EFC Offset: 0x1544EFC VA: 0x1544EFC
	private void ProcessMatLeave() { }

	// RVA: 0x15450F0 Offset: 0x15450F0 VA: 0x15450F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EState // TypeDefIndex: 60
{

	// Fields
	public int value__; // 0x0
	public const StationTrainController.EState EState_None = 0;
	public const StationTrainController.EState EState_Enter = 1;
	public const StationTrainController.EState EState_Idle = 2;
	public const StationTrainController.EState EState_Leave = 3;
}
