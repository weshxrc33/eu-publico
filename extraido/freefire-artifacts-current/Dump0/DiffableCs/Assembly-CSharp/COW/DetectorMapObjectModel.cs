// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DetectorMapObjectModel : IEventContext // TypeDefIndex: 24464
{

	// Fields
	private PEALMNKIBOD m_Detector; // 0x10
	private Player m_LocalPlayer; // 0x18
	private float m_Range; // 0x20
	private float m_Interval; // 0x24
	private float m_ShowPointTime; // 0x28
	public float FadeTime; // 0x2C
	private Player.FMMPPDGAMIJ m_LastState; // 0x30
	public bool ShowAirLine; // 0x34
	public bool ShowCircle; // 0x35
	public List<Vector3> DetectedPoints; // 0x38
	public List<Vector3> DetectedCarPoints; // 0x40
	public List<uint> DetectedCarPointsSubType; // 0x48
	public int LastDetectFrame; // 0x50
	public float LastDetectTime; // 0x54
	public float NextDetectTime; // 0x58
	public float DestoryDetectTime; // 0x5C
	public float FadeStartTime; // 0x60
	public float FadeEndTime; // 0x64
	[CompilerGenerated]
	private bool <Stopped>k__BackingField; // 0x68
	private bool m_IsPlayedAutoQuickChat; // 0x69

	// Properties
	public Vector3 DetectorPosition { get; }
	public bool Stopped { get; set; }
	public float Range { get; }

	// Methods

	// RVA: 0x43CB620 Offset: 0x43CB620 VA: 0x43CB620
	public Vector3 get_DetectorPosition() { }

	[CompilerGenerated]
	// RVA: 0x43CB688 Offset: 0x43CB688 VA: 0x43CB688
	public bool get_Stopped() { }

	[CompilerGenerated]
	// RVA: 0x43CB690 Offset: 0x43CB690 VA: 0x43CB690
	protected void set_Stopped(bool value) { }

	// RVA: 0x43CB698 Offset: 0x43CB698 VA: 0x43CB698
	public float get_Range() { }

	// RVA: 0x43CB6F0 Offset: 0x43CB6F0 VA: 0x43CB6F0
	internal void .ctor(PEALMNKIBOD d) { }

	// RVA: 0x43CB940 Offset: 0x43CB940 VA: 0x43CB940
	public void Update() { }

	// RVA: 0x43CC62C Offset: 0x43CC62C VA: 0x43CC62C
	private void DetectionPlayers() { }

	// RVA: 0x43CC02C Offset: 0x43CC02C VA: 0x43CC02C
	private void DetectionCars() { }

	// RVA: 0x43CBC34 Offset: 0x43CBC34 VA: 0x43CBC34
	private bool CheckTeammateBuffDelayDestroy() { }
}
