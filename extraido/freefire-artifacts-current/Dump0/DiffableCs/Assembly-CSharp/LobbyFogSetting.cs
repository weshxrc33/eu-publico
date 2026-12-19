// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class LobbyFogSetting : MonoBehaviour // TypeDefIndex: 793
{

	// Fields
	public bool updateEveryFrame; // 0x20
	public Color fogColor; // 0x24
	public bool useCustomStart; // 0x34
	public float fogStartDistance; // 0x38
	public float fogEndDistance; // 0x3C
	private bool _fogEnabled; // 0x40
	private FogMode _fogMode; // 0x44
	private float _originalStartDistance; // 0x48
	private float _originalEndDistance; // 0x4C
	private Color _orginalColor; // 0x50

	// Methods

	// RVA: 0x6FB8338 Offset: 0x6FB8338 VA: 0x6FB8338
	private void OnValidate() { }

	// RVA: 0x6FB8350 Offset: 0x6FB8350 VA: 0x6FB8350
	private void OnEnable() { }

	// RVA: 0x6FB8404 Offset: 0x6FB8404 VA: 0x6FB8404
	private void Update() { }

	// RVA: 0x6FB8464 Offset: 0x6FB8464 VA: 0x6FB8464
	private void OnDisable() { }

	// RVA: 0x6FB84BC Offset: 0x6FB84BC VA: 0x6FB84BC
	public void .ctor() { }
}
