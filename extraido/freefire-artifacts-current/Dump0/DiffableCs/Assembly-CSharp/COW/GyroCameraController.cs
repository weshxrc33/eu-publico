// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GyroCameraController : MonoBehaviour // TypeDefIndex: 16848
{

	// Fields
	private const string GyroSettingKey = "GyroSetting_{0}";
	[SerializeField]
	private Camera cam1; // 0x20
	[SerializeField]
	private Camera cam2; // 0x28
	[SerializeField]
	private float vertRotateRateScale; // 0x30
	[SerializeField]
	private float horiRotateRateScale; // 0x34
	[SerializeField]
	private bool restoreCamera; // 0x38
	[SerializeField]
	private float cameraRestoreRate; // 0x3C
	[SerializeField]
	private bool restoreSwingPivot; // 0x40
	[SerializeField]
	private float swingPivotRestoreRate; // 0x44
	[SerializeField]
	private bool restoreTexture; // 0x48
	[SerializeField]
	private float textureRestoreRate; // 0x4C
	[SerializeField]
	private float maxRotateAngleXSwingPlus; // 0x50
	[SerializeField]
	private float maxRotateAngleYSwingPlus; // 0x54
	[SerializeField]
	private MeshRenderer[] meshRenderers; // 0x58
	[SerializeField]
	private float materialSpeed; // 0x60
	[SerializeField]
	private GameObject[] SwingPivots; // 0x68
	[SerializeField]
	private GyroCameraController.ESwingType swingType; // 0x70
	[SerializeField]
	private GyroStandard gyroStandard; // 0x78
	private Material[] mats; // 0x80
	private Quaternion initRotationCam1; // 0x88
	private Quaternion initRotationCam2; // 0x98
	private Quaternion[] initRotationSwings; // 0xA8
	private int m_matoffsetXID; // 0xB0
	private int m_matoffsetYID; // 0xB4
	private float maxRotateAngleX; // 0xB8
	private float maxRotateAngleY; // 0xBC
	private float offsetX; // 0xC0
	private float offsetY; // 0xC4
	private float vertRotateRate; // 0xC8
	private float horiRotateRate; // 0xCC
	private bool m_GyroEnabled; // 0xD0
	private bool m_Inited; // 0xD1

	// Properties
	public float VertRotateRateScale { get; set; }
	public float HoriRotateRateScale { get; set; }
	public bool RestoreCamera { get; set; }
	public float CameraRestoreRate { get; set; }
	public bool RestoreSwingPivot { get; set; }
	public float SwingPivotRestoreRate { get; set; }
	public bool RestoreTexture { get; set; }
	public float TextureRestoreRate { get; set; }
	public float MaxRotateAngleXSwingPlus { get; set; }
	public float MaxRotateAngleYSwingPlus { get; set; }
	public float MaterialSpeed { get; set; }
	public GyroCameraController.ESwingType SwingType { get; set; }
	public float GyroStandardWidth { get; set; }
	public float GyroStandardHeight { get; set; }
	public bool Inited { get; }

	// Methods

	// RVA: 0x1F66878 Offset: 0x1F66878 VA: 0x1F66878
	public float get_VertRotateRateScale() { }

	// RVA: 0x1F668D8 Offset: 0x1F668D8 VA: 0x1F668D8
	public void set_VertRotateRateScale(float value) { }

	// RVA: 0x1F6694C Offset: 0x1F6694C VA: 0x1F6694C
	public float get_HoriRotateRateScale() { }

	// RVA: 0x1F669AC Offset: 0x1F669AC VA: 0x1F669AC
	public void set_HoriRotateRateScale(float value) { }

	// RVA: 0x1F66A20 Offset: 0x1F66A20 VA: 0x1F66A20
	public bool get_RestoreCamera() { }

	// RVA: 0x1F66A80 Offset: 0x1F66A80 VA: 0x1F66A80
	public void set_RestoreCamera(bool value) { }

	// RVA: 0x1F66AE8 Offset: 0x1F66AE8 VA: 0x1F66AE8
	public float get_CameraRestoreRate() { }

	// RVA: 0x1F66B48 Offset: 0x1F66B48 VA: 0x1F66B48
	public void set_CameraRestoreRate(float value) { }

	// RVA: 0x1F66BBC Offset: 0x1F66BBC VA: 0x1F66BBC
	public bool get_RestoreSwingPivot() { }

	// RVA: 0x1F66C1C Offset: 0x1F66C1C VA: 0x1F66C1C
	public void set_RestoreSwingPivot(bool value) { }

	// RVA: 0x1F66C84 Offset: 0x1F66C84 VA: 0x1F66C84
	public float get_SwingPivotRestoreRate() { }

	// RVA: 0x1F66CE4 Offset: 0x1F66CE4 VA: 0x1F66CE4
	public void set_SwingPivotRestoreRate(float value) { }

	// RVA: 0x1F66D58 Offset: 0x1F66D58 VA: 0x1F66D58
	public bool get_RestoreTexture() { }

	// RVA: 0x1F66DB8 Offset: 0x1F66DB8 VA: 0x1F66DB8
	public void set_RestoreTexture(bool value) { }

	// RVA: 0x1F66E20 Offset: 0x1F66E20 VA: 0x1F66E20
	public float get_TextureRestoreRate() { }

	// RVA: 0x1F66E80 Offset: 0x1F66E80 VA: 0x1F66E80
	public void set_TextureRestoreRate(float value) { }

	// RVA: 0x1F66EF4 Offset: 0x1F66EF4 VA: 0x1F66EF4
	public float get_MaxRotateAngleXSwingPlus() { }

	// RVA: 0x1F66F54 Offset: 0x1F66F54 VA: 0x1F66F54
	public void set_MaxRotateAngleXSwingPlus(float value) { }

	// RVA: 0x1F66FC8 Offset: 0x1F66FC8 VA: 0x1F66FC8
	public float get_MaxRotateAngleYSwingPlus() { }

	// RVA: 0x1F67028 Offset: 0x1F67028 VA: 0x1F67028
	public void set_MaxRotateAngleYSwingPlus(float value) { }

	// RVA: 0x1F6709C Offset: 0x1F6709C VA: 0x1F6709C
	public float get_MaterialSpeed() { }

	// RVA: 0x1F670FC Offset: 0x1F670FC VA: 0x1F670FC
	public void set_MaterialSpeed(float value) { }

	// RVA: 0x1F67170 Offset: 0x1F67170 VA: 0x1F67170
	public GyroCameraController.ESwingType get_SwingType() { }

	// RVA: 0x1F671D0 Offset: 0x1F671D0 VA: 0x1F671D0
	public void set_SwingType(GyroCameraController.ESwingType value) { }

	// RVA: 0x1F67238 Offset: 0x1F67238 VA: 0x1F67238
	public float get_GyroStandardWidth() { }

	// RVA: 0x1F672A0 Offset: 0x1F672A0 VA: 0x1F672A0
	public void set_GyroStandardWidth(float value) { }

	// RVA: 0x1F67320 Offset: 0x1F67320 VA: 0x1F67320
	public float get_GyroStandardHeight() { }

	// RVA: 0x1F67388 Offset: 0x1F67388 VA: 0x1F67388
	public void set_GyroStandardHeight(float value) { }

	// RVA: 0x1F67408 Offset: 0x1F67408 VA: 0x1F67408
	public bool get_Inited() { }

	// RVA: 0x1F67468 Offset: 0x1F67468 VA: 0x1F67468
	private void Update() { }

	// RVA: 0x1F682B8 Offset: 0x1F682B8 VA: 0x1F682B8
	public void Init(Camera c1, Camera c2) { }

	// RVA: 0x1F685E0 Offset: 0x1F685E0 VA: 0x1F685E0
	private void ApplyGyroStandard() { }

	// RVA: 0x1F674C8 Offset: 0x1F674C8 VA: 0x1F674C8
	private void CameraRotateControl() { }

	// RVA: 0x1F68774 Offset: 0x1F68774 VA: 0x1F68774
	private void OnDestroy() { }

	// RVA: 0x1F688D0 Offset: 0x1F688D0 VA: 0x1F688D0
	public void PauseGyroCam() { }

	[IDTag(1)]
	// RVA: 0x1F68928 Offset: 0x1F68928 VA: 0x1F68928
	public void ResumeGyroCam(Camera c1, Camera c2) { }

	[IDTag(0)]
	// RVA: 0x1F689C0 Offset: 0x1F689C0 VA: 0x1F689C0
	private void ResumeGyroCam() { }

	[ContextMenu("ResetCamera")]
	// RVA: 0x1F68A90 Offset: 0x1F68A90 VA: 0x1F68A90
	public void ResetCamRotation() { }

	// RVA: 0x1F68D8C Offset: 0x1F68D8C VA: 0x1F68D8C
	public void ResetGyroStandard() { }

	// RVA: 0x1F68DEC Offset: 0x1F68DEC VA: 0x1F68DEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESwingType // TypeDefIndex: 16847
{

	// Fields
	public int value__; // 0x0
	public const GyroCameraController.ESwingType Smooth = 0;
	public const GyroCameraController.ESwingType Abrupt = 1;
}
