// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCEffectEntity : MonoBehaviour // TypeDefIndex: 32986
{

	// Fields
	private GameObject m_effectObject; // 0x20
	private UGCEntityRepItem m_entityComm; // 0x28
	private UGCPresentEffectRepItem m_presentEffectComm; // 0x30
	private string m_entityID; // 0x38
	private string TrackEntityID; // 0x40
	private Vector3 OffsetPosition; // 0x48
	private Color32 Color; // 0x54
	private Dictionary<ParticleSystem, float> oriParticleSpeed; // 0x58
	private Texture mCurrentTex; // 0x60
	private Renderer[] CacheRenders; // 0x68
	private static string[] ms_typeid2Name; // 0x0
	public Transform TrackObject; // 0x70

	// Methods

	// RVA: 0x57D9CD0 Offset: 0x57D9CD0 VA: 0x57D9CD0
	private bool IsChangeColor() { }

	// RVA: 0x57D9D8C Offset: 0x57D9D8C VA: 0x57D9D8C
	private void OnColorChanged(int valueNew) { }

	// RVA: 0x57D9DFC Offset: 0x57D9DFC VA: 0x57D9DFC
	private void ApplyColor() { }

	// RVA: 0x57DA560 Offset: 0x57DA560 VA: 0x57DA560
	public static void ChangeAnyObjectColor(GameObject go, int colorValue) { }

	// RVA: 0x57DA79C Offset: 0x57DA79C VA: 0x57DA79C
	private void OnScaleChanged(float valueNew) { }

	// RVA: 0x57DA82C Offset: 0x57DA82C VA: 0x57DA82C
	public void OnOffsetChanged(Vector3 valueNew) { }

	// RVA: 0x57DA8DC Offset: 0x57DA8DC VA: 0x57DA8DC
	private void OnFollowTargetChanged(string valueNew) { }

	// RVA: 0x57DA95C Offset: 0x57DA95C VA: 0x57DA95C
	public void OnEffectTypeChanged(string valueNew) { }

	// RVA: 0x57DB1D8 Offset: 0x57DB1D8 VA: 0x57DB1D8
	private void OnSpeedChanged(int valueNew) { }

	// RVA: 0x57DB494 Offset: 0x57DB494 VA: 0x57DB494
	private void OnTexChanged(string valueNew) { }

	// RVA: 0x57DB798 Offset: 0x57DB798 VA: 0x57DB798
	private void ApplyTexture() { }

	// RVA: 0x57DAF6C Offset: 0x57DAF6C VA: 0x57DAF6C
	private void OnRotatorChanged(Vector3 valueNew) { }

	// RVA: 0x57DB0B0 Offset: 0x57DB0B0 VA: 0x57DB0B0
	private void OnScaleVectorChanged(Vector3 valueNew) { }

	// RVA: 0x57DB9E8 Offset: 0x57DB9E8 VA: 0x57DB9E8
	private void OnEnableChanged(bool valueNew) { }

	// RVA: 0x57DBA64 Offset: 0x57DBA64 VA: 0x57DBA64
	private void Update() { }

	// RVA: 0x57DBAC4 Offset: 0x57DBAC4 VA: 0x57DBAC4
	private void UpdatePosition() { }

	// RVA: 0x57D3ED4 Offset: 0x57D3ED4 VA: 0x57D3ED4
	public static UGCEffectEntity Create(string entityID) { }

	// RVA: 0x57DBDD0 Offset: 0x57DBDD0 VA: 0x57DBDD0
	private void OnDestroy() { }

	// RVA: 0x57DC5FC Offset: 0x57DC5FC VA: 0x57DC5FC
	public void .ctor() { }

	// RVA: 0x57DC690 Offset: 0x57DC690 VA: 0x57DC690
	private static void .cctor() { }
}
