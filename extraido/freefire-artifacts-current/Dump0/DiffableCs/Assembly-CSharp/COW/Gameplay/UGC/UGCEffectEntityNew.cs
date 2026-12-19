// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCEffectEntityNew : MonoBehaviour, JEIKKKFPCIO // TypeDefIndex: 32988
{

	// Fields
	private GameObject m_effectObject; // 0x20
	private UGCEntityRepItem m_entityComm; // 0x28
	private UGCEffectEntityRepItem m_EffectEntityRep; // 0x30
	private UGCTransformRepItem m_TransRep; // 0x38
	private UGCPlayableRepItem m_PlayableRep; // 0x40
	private UGCVisibilityRepItem m_VisibilityRep; // 0x48
	private UGCLoopableRepItem m_LoopableRep; // 0x50
	private string TrackEntityID; // 0x58
	private Vector3 OffsetPosition; // 0x60
	private Color32 Color; // 0x6C
	private Dictionary<ParticleSystem, float> oriParticleSpeed; // 0x70
	private Dictionary<ParticleSystem, bool> oriParticleLoop; // 0x78
	private List<ParticleSystem> m_Particles; // 0x80
	private Texture2D mCurrentTex; // 0x88
	private Renderer[] CacheRenders; // 0x90

	// Properties
	private OCFCHPGPLOO CurrentUGCGame { get; }

	// Methods

	// RVA: 0x57DC840 Offset: 0x57DC840 VA: 0x57DC840
	private OCFCHPGPLOO get_CurrentUGCGame() { }

	// RVA: 0x57DC8FC Offset: 0x57DC8FC VA: 0x57DC8FC
	private bool IsChangeColor() { }

	// RVA: 0x57DC9B8 Offset: 0x57DC9B8 VA: 0x57DC9B8
	private void OnColorChanged(int valueNew) { }

	// RVA: 0x57DCA28 Offset: 0x57DCA28 VA: 0x57DCA28
	private void ApplyColor() { }

	// RVA: 0x57DD14C Offset: 0x57DD14C VA: 0x57DD14C
	public void OnLocalPosChanged(Vector3 valueNew) { }

	// RVA: 0x57DD1F8 Offset: 0x57DD1F8 VA: 0x57DD1F8
	public void OnParentChange(string parentEntityID) { }

	// RVA: 0x57DD730 Offset: 0x57DD730 VA: 0x57DD730
	public void OnVisibleChange(bool valueNew) { }

	// RVA: 0x57DD7EC Offset: 0x57DD7EC VA: 0x57DD7EC Slot: 4
	public void OnCameraCullingMaskChanged() { }

	// RVA: 0x57DD8A0 Offset: 0x57DD8A0 VA: 0x57DD8A0
	public void OnVisibilityLayerChange(int valueNew) { }

	// RVA: 0x57DD95C Offset: 0x57DD95C VA: 0x57DD95C
	public void OnEffectTypeChanged(string valueNew) { }

	// RVA: 0x57DE384 Offset: 0x57DE384 VA: 0x57DE384
	private void OnSpeedChanged(int valueNew) { }

	// RVA: 0x57DE640 Offset: 0x57DE640 VA: 0x57DE640
	private void OnTexChanged(string valueNew) { }

	// RVA: 0x57DED24 Offset: 0x57DED24 VA: 0x57DED24
	private void ApplyTexture() { }

	// RVA: 0x57DE118 Offset: 0x57DE118 VA: 0x57DE118
	private void OnRotatorChanged(Quaternion valueNew) { }

	// RVA: 0x57DE254 Offset: 0x57DE254 VA: 0x57DE254
	private void OnScaleVectorChanged(Vector3 valueNew) { }

	// RVA: 0x57DEFB4 Offset: 0x57DEFB4 VA: 0x57DEFB4
	private void OnEnableChanged(bool valueNew) { }

	// RVA: 0x57DEAAC Offset: 0x57DEAAC VA: 0x57DEAAC
	private void OnLoopTypeChange(int value) { }

	// RVA: 0x57DE800 Offset: 0x57DE800 VA: 0x57DE800
	private void OnPlayingChange(bool value) { }

	// RVA: 0x57DF0B0 Offset: 0x57DF0B0 VA: 0x57DF0B0
	private void OnFlagChange(int value) { }

	// RVA: 0x57D49A0 Offset: 0x57D49A0 VA: 0x57D49A0
	public static UGCEffectEntityNew Create(string entityID) { }

	// RVA: 0x57DF40C Offset: 0x57DF40C VA: 0x57DF40C
	private void OnDestroy() { }

	// RVA: 0x57DFEC4 Offset: 0x57DFEC4 VA: 0x57DFEC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 32987
{

	// Fields
	public UGCEffectEntityNew <>4__this; // 0x10
	public string valueNew; // 0x18

	// Methods

	// RVA: 0x57DED1C Offset: 0x57DED1C VA: 0x57DED1C
	public void .ctor() { }

	// RVA: 0x57E0000 Offset: 0x57E0000 VA: 0x57E0000
	internal void <OnTexChanged>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}
