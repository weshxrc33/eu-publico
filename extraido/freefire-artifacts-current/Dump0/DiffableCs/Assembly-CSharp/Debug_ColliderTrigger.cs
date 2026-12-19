// Dll : Assembly-CSharp.dll
// Namespace: 
public class Debug_ColliderTrigger : MonoBehaviour // TypeDefIndex: 902
{

	// Fields
	public Mesh BoxMesh; // 0x20
	public Mesh SphereMesh; // 0x28
	public Mesh CapsuleMesh; // 0x30
	public Shader DebugColliderShader; // 0x38
	[HideInInspector]
	public bool activateDebugCollider; // 0x40
	private Material _DebugColliderMat; // 0x48
	private Material _DebugTriggerMat; // 0x50
	private bool ShowColliderFlag; // 0x58
	private bool ShowTriggerFlag; // 0x59
	private Material _DebugServerColliderMat; // 0x60
	private GameObject _tmpCollider_TriggerObj; // 0x68
	private GameObject _tmpColliderObj; // 0x70
	private GameObject _tmpTriggerObj; // 0x78
	private GameObject _tmpServerColliderObj; // 0x80
	private bool m_showCollider; // 0x88
	private bool m_showTrigger; // 0x89
	private bool m_showServerCollider; // 0x8A
	private bool m_showClientOnlyCollider; // 0x8B
	private GameObject _tmpBoxColliderObj; // 0x90
	private GameObject _tmpBoxTriggerObj; // 0x98
	private GameObject _tmpSphereColliderObj; // 0xA0
	private GameObject _tmpSphereTriggerObj; // 0xA8
	private GameObject _tmpCapsuleColliderObj; // 0xB0
	private GameObject _tmpCapsuleTriggerObj; // 0xB8
	private GameObject _tmpMeshColliderObj; // 0xC0
	private GameObject _tmpMeshTriggerObj; // 0xC8
	private GameObject _tmpServerBoxObj; // 0xD0
	private GameObject _tmpServerSphereObj; // 0xD8
	private GameObject _tmpServerCapsuleObj; // 0xE0
	private Dictionary<string, List<GameObject>> debugMeshRendererDic; // 0xE8
	[CompilerGenerated]
	private static Debug_ColliderTrigger <instance>k__BackingField; // 0x0

	// Properties
	public static Debug_ColliderTrigger instance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1581C24 Offset: 0x1581C24 VA: 0x1581C24
	public static Debug_ColliderTrigger get_instance() { }

	[CompilerGenerated]
	// RVA: 0x1581C70 Offset: 0x1581C70 VA: 0x1581C70
	private static void set_instance(Debug_ColliderTrigger value) { }

	// RVA: 0x1581CCC Offset: 0x1581CCC VA: 0x1581CCC
	private void Awake() { }

	// RVA: 0x15821DC Offset: 0x15821DC VA: 0x15821DC
	public void Init() { }

	// RVA: 0x15824AC Offset: 0x15824AC VA: 0x15824AC
	private void OnDestroy() { }

	// RVA: 0x1582A1C Offset: 0x1582A1C VA: 0x1582A1C
	public void UnloadGameObject(string sceneName) { }

	// RVA: 0x1582BD4 Offset: 0x1582BD4 VA: 0x1582BD4
	private void AddMeshColShow() { }

	// RVA: 0x1582EA8 Offset: 0x1582EA8 VA: 0x1582EA8
	private void OnShowCollider() { }

	// RVA: 0x15831C8 Offset: 0x15831C8 VA: 0x15831C8
	private void OnShowTrigger() { }

	// RVA: 0x1583354 Offset: 0x1583354 VA: 0x1583354
	private void OnShowClientCollider() { }

	// RVA: 0x15835B4 Offset: 0x15835B4 VA: 0x15835B4
	private void OnShowServerCollider() { }

	// RVA: -1 Offset: -1
	private static T[] FilterClientOnlyNonTrigger<T>(T[] colliders) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F7F3C Offset: 0x78F7F3C VA: 0x78F7F3C
	|-Debug_ColliderTrigger.FilterClientOnlyNonTrigger<object>
	*/

	// RVA: 0x1583834 Offset: 0x1583834 VA: 0x1583834
	public static bool IsClientOnlyCollider(Component c) { }

	// RVA: 0x158399C Offset: 0x158399C VA: 0x158399C
	private void OnRebuildCollider() { }

	// RVA: 0x15839E4 Offset: 0x15839E4 VA: 0x15839E4
	private void OnDestroyCollider() { }

	// RVA: 0x1582834 Offset: 0x1582834 VA: 0x1582834
	private void DestroyAllAssets() { }

	// RVA: 0x1581E44 Offset: 0x1581E44 VA: 0x1581E44
	private void InitColliderMats() { }

	// RVA: 0x1582050 Offset: 0x1582050 VA: 0x1582050
	private void InitAllMesh() { }

	// RVA: 0x1583B24 Offset: 0x1583B24 VA: 0x1583B24
	private void CreateColliderMesh() { }

	// RVA: 0x15850A4 Offset: 0x15850A4 VA: 0x15850A4
	private void CreateServerSubRoots(GameObject root) { }

	// RVA: 0x1583098 Offset: 0x1583098 VA: 0x1583098
	public void PaintCollider(BoxCollider[] boxColliders, SphereCollider[] sphereColliders, CapsuleCollider[] capsuleColliders, MeshCollider[] meshColliders, string sceneName) { }

	// RVA: 0x158726C Offset: 0x158726C VA: 0x158726C
	private bool CheckRequireName(string name) { }

	// RVA: 0x1587374 Offset: 0x1587374 VA: 0x1587374
	private Transform FindStreamAnchor(Transform trans) { }

	// RVA: 0x1587430 Offset: 0x1587430 VA: 0x1587430
	private string GetRootNode(Transform colliderTrans) { }

	// RVA: 0x1584308 Offset: 0x1584308 VA: 0x1584308
	private void CreateBoxMesh(GameObject _tmpColliderObj, GameObject _tmpTriggerObj) { }

	// RVA: 0x1587534 Offset: 0x1587534 VA: 0x1587534
	private void ProcessClimbingTrigger(ClimbingTrigger climbingTrigger) { }

	// RVA: 0x1585694 Offset: 0x1585694 VA: 0x1585694
	private void PaintBoxCollider(BoxCollider[] boxColliders, string sceneName) { }

	// RVA: 0x1584674 Offset: 0x1584674 VA: 0x1584674
	private void CreateSphereMesh(GameObject _tmpColliderObj, GameObject _tmpTriggerObj) { }

	// RVA: 0x1585DF0 Offset: 0x1585DF0 VA: 0x1585DF0
	public void PaintSphereCollider(SphereCollider[] sphereColliders, string sceneName) { }

	// RVA: 0x15849E0 Offset: 0x15849E0 VA: 0x15849E0
	private void CreateCapsuleMesh(GameObject _tmpColliderObj, GameObject _tmpTriggerObj) { }

	// RVA: 0x15864E8 Offset: 0x15864E8 VA: 0x15864E8
	public void PaintCapsuleCollider(CapsuleCollider[] capsuleColliders, string sceneName) { }

	// RVA: 0x1584D4C Offset: 0x1584D4C VA: 0x1584D4C
	private void CreateMeshMesh(GameObject _tmpColliderObj, GameObject _tmpTriggerObj) { }

	// RVA: 0x1586BB0 Offset: 0x1586BB0 VA: 0x1586BB0
	public void PaintMeshCollider(MeshCollider[] meshColliders, string sceneName) { }

	// RVA: 0x15839C0 Offset: 0x15839C0 VA: 0x15839C0
	public void RebuildAllMesh() { }

	// RVA: 0x15839E8 Offset: 0x15839E8 VA: 0x15839E8
	public void DestroyAllMesh() { }

	// RVA: 0x1583108 Offset: 0x1583108 VA: 0x1583108
	public void ShowColliders(bool isShow = true) { }

	// RVA: 0x1583294 Offset: 0x1583294 VA: 0x1583294
	public void ShowTriggers(bool isShow = true) { }

	// RVA: 0x1583774 Offset: 0x1583774 VA: 0x1583774
	public void ShowServerColliders(bool isShow = true) { }

	// RVA: 0x1583744 Offset: 0x1583744 VA: 0x1583744
	public void ClearServerColliderObjects() { }

	// RVA: 0x158783C Offset: 0x158783C VA: 0x158783C
	private void ClearChildren(GameObject go) { }

	// RVA: 0x158795C Offset: 0x158795C VA: 0x158795C
	public void PaintServerColliders(IList<Debug_ColliderTrigger.ServerColliderShape> shapes) { }

	// RVA: 0x1587B48 Offset: 0x1587B48 VA: 0x1587B48
	private void PaintOneServerCollider(Debug_ColliderTrigger.ServerColliderShape s) { }

	// RVA: 0x1587760 Offset: 0x1587760 VA: 0x1587760
	private Color GetColorByLayer(bool isTrigger, uint layer) { }

	// RVA: 0x1587FA0 Offset: 0x1587FA0 VA: 0x1587FA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ServerColliderShape // TypeDefIndex: 901
{

	// Fields
	public byte ShapeType; // 0x10
	public byte Layer; // 0x11
	public bool IsTrigger; // 0x12
	public Vector3 Position; // 0x14
	public Quaternion Rotation; // 0x20
	public Vector3 Scale; // 0x30
	public Vector3 Extent; // 0x3C

	// Methods

	// RVA: 0x1587FA8 Offset: 0x1587FA8 VA: 0x1587FA8
	public void .ctor() { }
}
