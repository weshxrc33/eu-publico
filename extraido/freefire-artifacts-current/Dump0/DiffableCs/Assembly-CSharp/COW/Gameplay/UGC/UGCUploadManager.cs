// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCUploadManager : SingletonModule<UGCUploadManager> // TypeDefIndex: 32849
{

	// Fields
	public MonoBehaviour CoroutineRoot; // 0x18
	private Dictionary<int, SceneEditUploadTask> m_UploadTaskDictionary; // 0x20
	private static int m_NextTaskId; // 0x0

	// Methods

	// RVA: 0x5769548 Offset: 0x5769548 VA: 0x5769548 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x576960C Offset: 0x576960C VA: 0x576960C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5769668 Offset: 0x5769668 VA: 0x5769668
	public void Init(MonoBehaviour coroutineRoot) { }

	// RVA: 0x57696D8 Offset: 0x57696D8 VA: 0x57696D8
	public bool StartUploadTask(List<UploadInfo> data, Action<int> onSuccess, Action<int> onFailure, out int taskId) { }

	// RVA: 0x5769A44 Offset: 0x5769A44 VA: 0x5769A44
	public void .ctor() { }
}
