// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ClimbingTrigger : MonoBehaviour // TypeDefIndex: 35265
{

	// Fields
	public bool NeedDrawCustomGizmo; // 0x20
	private BoxCollider HKBIKDJLIND; // 0x28
	private float OIALEEKGHNH; // 0x30
	public IMFMDPEEOCC TriggerType; // 0x34
	public float AngleRange; // 0x38
	public float CrossLength; // 0x3C
	public float CrossHeight; // 0x40
	public string TriggerTag; // 0x48
	private float COLEOMBMGMF; // 0x50
	private bool ALJHDPGLCGG; // 0x54
	private Vector3 DLLGADMCBPL; // 0x58
	public uint TriggerUniqueID; // 0x64
	public bool TriggerEnable; // 0x68
	private LevelClimbingTrigger AKMEEDLDABC; // 0x70

	// Properties
	public BoxCollider EIOAPLIGBCP { get; }
	public Vector3 INMLFKKHPNG { get; }
	public float KOHLAKEDPCL { get; }
	public Vector3 LPHMKOGCIEO { get; }

	// Methods

	// RVA: 0x61F1184 Offset: 0x61F1184 VA: 0x61F1184
	public BoxCollider get_TriggerCollider() { }

	// RVA: 0x61F1294 Offset: 0x61F1294 VA: 0x61F1294
	public Vector3 get_TriggerDirection() { }

	// RVA: 0x61F12FC Offset: 0x61F12FC VA: 0x61F12FC
	public float get_TriggerMaxLength() { }

	// RVA: 0x61F1354 Offset: 0x61F1354 VA: 0x61F1354
	public Vector3 get_TargetPosition() { }

	// RVA: 0x61F1544 Offset: 0x61F1544 VA: 0x61F1544
	private void Start() { }

	// RVA: 0x61F13C4 Offset: 0x61F13C4 VA: 0x61F13C4
	public void ReCaculateTargetPosition() { }

	// RVA: 0x61F1774 Offset: 0x61F1774 VA: 0x61F1774
	public float GetCrossHeight() { }

	// RVA: 0x61F1840 Offset: 0x61F1840 VA: 0x61F1840
	public void CalcFixCrossHeight() { }

	// RVA: 0x61F1AF8 Offset: 0x61F1AF8 VA: 0x61F1AF8
	internal bool BHAAJGJDOHN(Player CPPADHGBCEG) { }

	// RVA: 0x61F1E04 Offset: 0x61F1E04 VA: 0x61F1E04
	public void .ctor() { }
}
