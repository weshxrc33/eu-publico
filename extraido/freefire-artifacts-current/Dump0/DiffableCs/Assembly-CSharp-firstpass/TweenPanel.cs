// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Panel")]
public class TweenPanel : UITweener // TypeDefIndex: 41684
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94
	private UIPanel panel; // 0xA0

	// Properties
	public Vector3 value { get; set; }

	// Methods

	// RVA: 0x14E6AB0 Offset: 0x14E6AB0 VA: 0x14E6AB0
	public Vector3 get_value() { }

	// RVA: 0x14E6AD4 Offset: 0x14E6AD4 VA: 0x14E6AD4
	public void set_value(Vector3 value) { }

	// RVA: 0x14E6B7C Offset: 0x14E6B7C VA: 0x14E6B7C
	private void Awake() { }

	// RVA: 0x14E6BE0 Offset: 0x14E6BE0 VA: 0x14E6BE0 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E6C18 Offset: 0x14E6C18 VA: 0x14E6C18
	public static TweenPanel Begin(GameObject go, float duration, Vector3 pos) { }

	// RVA: 0x14E6CF0 Offset: 0x14E6CF0 VA: 0x14E6CF0 Slot: 6
	public override void SetStartToCurrentValue() { }

	// RVA: 0x14E6D2C Offset: 0x14E6D2C VA: 0x14E6D2C Slot: 7
	public override void SetEndToCurrentValue() { }

	// RVA: 0x14E6D68 Offset: 0x14E6D68 VA: 0x14E6D68
	public void .ctor() { }
}
