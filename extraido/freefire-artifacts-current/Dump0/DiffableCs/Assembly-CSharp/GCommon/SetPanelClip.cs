// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class SetPanelClip : MonoBehaviour, IOnWillRenderObjectInterface // TypeDefIndex: 39304
{

	// Fields
	private UIPanel panel; // 0x20
	private Shader originalShader; // 0x28
	private Renderer CachedRenderer; // 0x30
	private bool isParticle; // 0x38
	private bool isLineRenderer; // 0x39
	private Shader originalTrailShader; // 0x40
	private static int[] LocalToPanelMatrix; // 0x0
	private static int[] ClipRange; // 0x8
	private static int[] ClipArgs; // 0x10
	public bool NeedSetClip; // 0x48
	public bool SetClipOnEnable; // 0x49

	// Methods

	// RVA: 0x72BF754 Offset: 0x72BF754 VA: 0x72BF754
	private void Start() { }

	// RVA: 0x72BF758 Offset: 0x72BF758 VA: 0x72BF758
	public void SetClipping() { }

	// RVA: 0x72BFF40 Offset: 0x72BFF40 VA: 0x72BFF40
	private void RemoveClipping() { }

	// RVA: 0x72C06B4 Offset: 0x72C06B4 VA: 0x72C06B4
	private void OnEnable() { }

	// RVA: 0x72C08C0 Offset: 0x72C08C0 VA: 0x72C08C0
	private void OnDisable() { }

	// RVA: 0x72C0A2C Offset: 0x72C0A2C VA: 0x72C0A2C Slot: 4
	private void IOnWillRenderObjectInterface.OnWillRenderObject() { }

	// RVA: 0x72C0A30 Offset: 0x72C0A30 VA: 0x72C0A30
	private void OnWillRenderObject() { }

	// RVA: 0x72C1084 Offset: 0x72C1084 VA: 0x72C1084
	public void .ctor() { }
}
