// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UIPhysicsSceneMgr : MonoBehaviour // TypeDefIndex: 41508
{

	// Fields
	public static UIPhysicsSceneMgr instance; // 0x0
	public static bool SimulateInUpdate; // 0x8
	public static int UpdateFrameInterval; // 0xC
	private int m_LastUpdateFrame; // 0x20
	private Scene m_Scene; // 0x24
	private PhysicsScene m_PhysicsScene; // 0x28

	// Properties
	public static bool IsEnable { get; }

	// Methods

	// RVA: 0x13D2E2C Offset: 0x13D2E2C VA: 0x13D2E2C
	public static bool get_IsEnable() { }

	// RVA: 0x13D2EB0 Offset: 0x13D2EB0 VA: 0x13D2EB0
	private void Awake() { }

	// RVA: 0x13D2F0C Offset: 0x13D2F0C VA: 0x13D2F0C
	public void CreateUIScene(GameObject uiRoot) { }

	// RVA: 0x13D303C Offset: 0x13D303C VA: 0x13D303C
	public PhysicsScene GetPhysicsScene() { }

	// RVA: 0x13D3044 Offset: 0x13D3044 VA: 0x13D3044
	public void DestroyUIScene() { }

	// RVA: 0x13D30D4 Offset: 0x13D30D4 VA: 0x13D30D4
	private void Update() { }

	// RVA: 0x13D3288 Offset: 0x13D3288 VA: 0x13D3288
	private void FixedUpdate() { }

	// RVA: 0x13D31CC Offset: 0x13D31CC VA: 0x13D31CC
	private void Simulate(float deltaTime) { }

	// RVA: 0x13D337C Offset: 0x13D337C VA: 0x13D337C
	public void .ctor() { }
}
