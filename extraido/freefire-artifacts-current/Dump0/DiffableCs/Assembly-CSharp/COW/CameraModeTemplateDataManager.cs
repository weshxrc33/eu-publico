// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CameraModeTemplateDataManager : SingletonModule<CameraModeTemplateDataManager> // TypeDefIndex: 11305
{

	// Fields
	public List<CameraTemplateData> m_CameraTemplateDataList; // 0x18
	public List<VideoTemplateData> m_VideoTemplateDataList; // 0x20

	// Methods

	// RVA: 0x4515510 Offset: 0x4515510 VA: 0x4515510 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4515AF8 Offset: 0x4515AF8 VA: 0x4515AF8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4515BA4 Offset: 0x4515BA4 VA: 0x4515BA4
	public CameraTemplateData GetVerticalDefaultCameraTemplateData() { }

	// RVA: 0x4515D08 Offset: 0x4515D08 VA: 0x4515D08
	public List<CameraTemplateData> GetAllCameraTemplateData() { }

	// RVA: 0x4515D60 Offset: 0x4515D60 VA: 0x4515D60
	public List<VideoTemplateData> GetAllVideoTemplateData() { }

	// RVA: 0x4515DB8 Offset: 0x4515DB8 VA: 0x4515DB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11304
{

	// Fields
	public static readonly CameraModeTemplateDataManager.<>c <>9; // 0x0
	public static Predicate<CameraTemplateData> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x4515E10 Offset: 0x4515E10 VA: 0x4515E10
	private static void .cctor() { }

	// RVA: 0x4515E74 Offset: 0x4515E74 VA: 0x4515E74
	public void .ctor() { }

	// RVA: 0x4515E7C Offset: 0x4515E7C VA: 0x4515E7C
	internal bool <GetVerticalDefaultCameraTemplateData>b__4_0(CameraTemplateData data) { }
}
