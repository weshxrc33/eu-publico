// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SoundTipsView : MonoBehaviour // TypeDefIndex: 24473
{

	// Fields
	public UISprite SpriteVehicleSoundTip; // 0x20
	public UISprite SpriteFootStepSoundTip; // 0x28
	public UISprite SpriteFireSoundTip; // 0x30
	public TweenAlpha SoundTipTween; // 0x38
	public Color WarningTipColor; // 0x40
	public Color DangerTipColor; // 0x50
	private UISprite m_SoundTipSprite; // 0x60
	private Timer m_DelayStopTimer; // 0x68

	// Properties
	public bool IsInDelayStop { get; }

	// Methods

	// RVA: 0x43D7918 Offset: 0x43D7918 VA: 0x43D7918
	public bool get_IsInDelayStop() { }

	// RVA: 0x43D7980 Offset: 0x43D7980 VA: 0x43D7980
	public void SoundTipInit(ESoundTipsType type) { }

	// RVA: 0x43D7C10 Offset: 0x43D7C10 VA: 0x43D7C10
	public void StartSoundTip() { }

	// RVA: 0x43D7CB8 Offset: 0x43D7CB8 VA: 0x43D7CB8
	public void DelayStopSoundTip(float waitTime) { }

	// RVA: 0x43D7DDC Offset: 0x43D7DDC VA: 0x43D7DDC
	public void SetSoundTipColor(Color _color) { }

	// RVA: 0x43D7F04 Offset: 0x43D7F04 VA: 0x43D7F04
	public void StopSoundTip() { }

	// RVA: 0x43D7F9C Offset: 0x43D7F9C VA: 0x43D7F9C
	private void LateUpdate() { }

	// RVA: 0x43D8084 Offset: 0x43D8084 VA: 0x43D8084
	public void .ctor() { }
}
