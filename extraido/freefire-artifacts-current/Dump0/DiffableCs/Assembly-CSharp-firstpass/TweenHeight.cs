// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Height")]
[RequireComponent]
public class TweenHeight : UITweener // TypeDefIndex: 41681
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
	public int height { get; set; }
	public int value { get; set; }

	// Methods

	// RVA: 0x14E5D70 Offset: 0x14E5D70 VA: 0x14E5D70
	public UIWidget get_cachedWidget() { }

	// RVA: 0x14E5E58 Offset: 0x14E5E58 VA: 0x14E5E58
	public int get_height() { }

	// RVA: 0x14E5E98 Offset: 0x14E5E98 VA: 0x14E5E98
	public void set_height(int value) { }

	// RVA: 0x14E5E78 Offset: 0x14E5E78 VA: 0x14E5E78
	public int get_value() { }

	// RVA: 0x14E5EC8 Offset: 0x14E5EC8 VA: 0x14E5EC8
	public void set_value(int value) { }

	// RVA: 0x14E5EF8 Offset: 0x14E5EF8 VA: 0x14E5EF8 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E6198 Offset: 0x14E6198 VA: 0x14E6198
	public static TweenHeight Begin(UIWidget widget, float duration, int height) { }

	[ContextMenu("Set 'From' to current value")]
	// RVA: 0x14E624C Offset: 0x14E624C VA: 0x14E624C Slot: 6
	public override void SetStartToCurrentValue() { }

	[ContextMenu("Set 'To' to current value")]
	// RVA: 0x14E627C Offset: 0x14E627C VA: 0x14E627C Slot: 7
	public override void SetEndToCurrentValue() { }

	[ContextMenu("Assume value of 'From'")]
	// RVA: 0x14E62AC Offset: 0x14E62AC VA: 0x14E62AC
	private void SetCurrentValueToStart() { }

	[ContextMenu("Assume value of 'To'")]
	// RVA: 0x14E62DC Offset: 0x14E62DC VA: 0x14E62DC
	private void SetCurrentValueToEnd() { }

	// RVA: 0x14E630C Offset: 0x14E630C VA: 0x14E630C
	public void .ctor() { }
}
