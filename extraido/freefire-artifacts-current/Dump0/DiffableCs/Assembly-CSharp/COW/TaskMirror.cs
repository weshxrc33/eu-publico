// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskMirror : BaseTask // TypeDefIndex: 32033
{

	// Fields
	public Camera camera; // 0x88
	public UITexture texture; // 0x90
	public float radius; // 0x98
	public float successRate; // 0x9C
	private Color32[] m_TarColor; // 0xA0
	private bool[] m_BMask; // 0xA8
	private bool m_IsDirty; // 0xB0
	private float m_Radius2; // 0xB4
	private int m_Count; // 0xB8
	private bool m_IsComplete; // 0xBC
	private Texture2D m_mask; // 0xC0
	private Material m_MaskMaterial; // 0xC8
	private Color32[] m_CacheMaskColor; // 0xD0

	// Methods

	// RVA: 0x54BB8B8 Offset: 0x54BB8B8 VA: 0x54BB8B8
	private void Awake() { }

	// RVA: 0x54BBCEC Offset: 0x54BBCEC VA: 0x54BBCEC
	private void OnEnable() { }

	// RVA: 0x54BBF34 Offset: 0x54BBF34 VA: 0x54BBF34
	private void OnDisable() { }

	// RVA: 0x54BC208 Offset: 0x54BC208 VA: 0x54BC208
	private void OnDestroy() { }

	// RVA: 0x54BC4B4 Offset: 0x54BC4B4 VA: 0x54BC4B4
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x54BC7C0 Offset: 0x54BC7C0 VA: 0x54BC7C0
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x54BC52C Offset: 0x54BC52C VA: 0x54BC52C
	private void MaskDrawLine(Vector2 pos1, Vector2 pos2, float radius) { }

	// RVA: 0x54BC874 Offset: 0x54BC874 VA: 0x54BC874
	private void MaskDrawCircle(Vector2 localPos, float radius) { }

	// RVA: 0x54BCA9C Offset: 0x54BCA9C VA: 0x54BCA9C
	private void LateUpdate() { }

	// RVA: 0x54BCCE4 Offset: 0x54BCCE4 VA: 0x54BCCE4
	private void CheckComplete() { }

	// RVA: 0x54BCD88 Offset: 0x54BCD88 VA: 0x54BCD88
	public void .ctor() { }
}
