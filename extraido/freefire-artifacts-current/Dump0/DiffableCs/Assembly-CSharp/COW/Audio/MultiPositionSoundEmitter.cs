// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[AddComponentMenu("GAudio/Ambience/MultiPositionSound")]
public class MultiPositionSoundEmitter : GAudioEmitterBase // TypeDefIndex: 32677
{

	// Fields
	[Tooltip("Max volume roll off distance")]
	public float maxAttenuation; // 0x38
	[Tooltip("The ID of AudioMixerGroup where sound will be played")]
	public int mixerGroupID; // 0x3C
	[Tooltip("How ofter the position of sound will update")]
	public float updateInterval; // 0x40
	[CompilerGenerated]
	private uint <PlayingID>k__BackingField; // 0x44

	// Properties
	public uint PlayingID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x56D3024 Offset: 0x56D3024 VA: 0x56D3024
	public uint get_PlayingID() { }

	[CompilerGenerated]
	// RVA: 0x56D302C Offset: 0x56D302C VA: 0x56D302C
	private void set_PlayingID(uint value) { }

	// RVA: 0x56D3034 Offset: 0x56D3034 VA: 0x56D3034 Slot: 6
	public override void PlaySound() { }

	// RVA: 0x56D3120 Offset: 0x56D3120 VA: 0x56D3120 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x56D323C Offset: 0x56D323C VA: 0x56D323C
	public void .ctor() { }

	// RVA: 0x56D3258 Offset: 0x56D3258 VA: 0x56D3258
	public void <>iFixBaseProxy_OnDisable() { }
}
