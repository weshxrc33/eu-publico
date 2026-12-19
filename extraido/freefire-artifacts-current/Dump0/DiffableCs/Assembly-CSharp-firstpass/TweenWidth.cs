// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent]
[AddComponentMenu("NGUI/Tween/Tween Width")]
public class TweenWidth : UITweener // TypeDefIndex: 41695
{

	// Fields
	public int from; // 0x88
	public int to; // 0x8C
	public bool updateTable; // 0x90
	private UIWidget mWidget; // 0x98
	private UITable mTable; // 0xA0

	// Properties
	public UIWidget cachedWidget { get; }
	[Obsolete("Use 'value' instead")]
	public int width { get; set; }
	public int value { get; set; }

	// Methods

	// RVA: 0x14EBB84 Offset: 0x14EBB84 VA: 0x14EBB84
	public UIWidget get_cachedWidget() { }

	// RVA: 0x14EBC6C Offset: 0x14EBC6C VA: 0x14EBC6C
	public int get_width() { }

	// RVA: 0x14EBCAC Offset: 0x14EBCAC VA: 0x14EBCAC
	public void set_width(int value) { }

	// RVA: 0x14EBC8C Offset: 0x14EBC8C VA: 0x14EBC8C
	public int get_value() { }

	// RVA: 0x14EBCDC Offset: 0x14EBCDC VA: 0x14EBCDC
	public void set_value(int value) { }

	// RVA: 0x14EBD0C Offset: 0x14EBD0C VA: 0x14EBD0C Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14EBFAC Offset: 0x14EBFAC VA: 0x14EBFAC
	public static TweenWidth Begin(UIWidget widget, float duration, int width) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14EC060 Offset: 0x14EC060 VA: 0x14EC060 Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14EC090 Offset: 0x14EC090 VA: 0x14EC090 Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14EC0C0 Offset: 0x14EC0C0 VA: 0x14EC0C0
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14EC0F0 Offset: 0x14EC0F0 VA: 0x14EC0F0
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14EC120 Offset: 0x14EC120 VA: 0x14EC120
	public void .ctor() { }
}
