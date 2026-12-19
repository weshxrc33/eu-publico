// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/NGUI Scroll Bar")]
public class UIScrollBar : UISlider // TypeDefIndex: 41567
{

	// Fields
	[HideInInspector]
	[SerializeField]
	protected float mSize; // 0xB0
	[SerializeField]
	[HideInInspector]
	private float mScroll; // 0xB4
	[SerializeField]
	[HideInInspector]
	private UIScrollBar.Direction mDir; // 0xB8

	// Properties
	[Obsolete("Use 'value' instead")]
	public float scrollValue { get; set; }
	public float barSize { get; set; }

	// Methods

	// RVA: 0x148037C Offset: 0x148037C VA: 0x148037C
	public float get_scrollValue() { }

	// RVA: 0x1480438 Offset: 0x1480438 VA: 0x1480438
	public void set_scrollValue(float value) { }

	// RVA: 0x1480440 Offset: 0x1480440 VA: 0x1480440
	public float get_barSize() { }

	// RVA: 0x1480448 Offset: 0x1480448 VA: 0x1480448
	public void set_barSize(float value) { }

	// RVA: 0x14805E4 Offset: 0x14805E4 VA: 0x14805E4 Slot: 4
	protected override void Upgrade() { }

	// RVA: 0x148061C Offset: 0x148061C VA: 0x148061C Slot: 5
	protected override void OnStart() { }

	// RVA: 0x1480ED8 Offset: 0x1480ED8 VA: 0x1480ED8 Slot: 6
	protected override float LocalToValue(Vector2 localPos) { }

	// RVA: 0x148125C Offset: 0x148125C VA: 0x148125C Slot: 7
	public override void ForceUpdate() { }

	// RVA: 0x1481570 Offset: 0x1481570 VA: 0x1481570
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private enum Direction // TypeDefIndex: 41566
{

	// Fields
	public int value__; // 0x0
	public const UIScrollBar.Direction Horizontal = 0;
	public const UIScrollBar.Direction Vertical = 1;
	public const UIScrollBar.Direction Upgraded = 2;
}
