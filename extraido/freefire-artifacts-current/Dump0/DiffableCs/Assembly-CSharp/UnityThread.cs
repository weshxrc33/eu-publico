// Dll : Assembly-CSharp.dll
// Namespace: 
public class UnityThread : MonoBehaviour // TypeDefIndex: 856
{

	// Fields
	private static UnityThread _I; // 0x0
	private static List<Action> _UpdateActionsPending; // 0x8
	private List<Action> _UpdateActionsExecuting; // 0x20
	private static bool _HasUpdateActions; // 0x10
	private static int _UnityMainThreadId; // 0x14

	// Properties
	public static bool IsUnityMainThread { get; }

	// Methods

	// RVA: 0x157A358 Offset: 0x157A358 VA: 0x157A358
	public static void Init(bool visible = false) { }

	// RVA: 0x157A568 Offset: 0x157A568 VA: 0x157A568
	private void Awake() { }

	// RVA: 0x157A60C Offset: 0x157A60C VA: 0x157A60C
	public static void RunInUpdate(Action action) { }

	// RVA: 0x157A7E0 Offset: 0x157A7E0 VA: 0x157A7E0
	public static void ActionUpdate() { }

	// RVA: 0x157A8EC Offset: 0x157A8EC VA: 0x157A8EC
	private void Update() { }

	// RVA: 0x157ACBC Offset: 0x157ACBC VA: 0x157ACBC
	private void OnApplicationQuit() { }

	// RVA: 0x157AD50 Offset: 0x157AD50 VA: 0x157AD50
	public static bool get_IsUnityMainThread() { }

	// RVA: 0x157ADD0 Offset: 0x157ADD0 VA: 0x157ADD0
	public static void RunOnUnityMainThread(Action action) { }

	// RVA: 0x157AF08 Offset: 0x157AF08 VA: 0x157AF08
	public void .ctor() { }

	// RVA: 0x157AF94 Offset: 0x157AF94 VA: 0x157AF94
	private static void .cctor() { }
}
