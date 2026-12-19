// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigMapObEventController : UIBaseController // TypeDefIndex: 19860
{

	// Fields
	private UIBigMapObEventView m_View; // 0xB0
	private Vector3 m_Scale; // 0xB8
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xC8
	private Vector3 targetPosOffset; // 0xD0

	// Methods

	// RVA: 0x2DD8EF0 Offset: 0x2DD8EF0 VA: 0x2DD8EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DD8F9C Offset: 0x2DD8F9C VA: 0x2DD8F9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DD9370 Offset: 0x2DD9370 VA: 0x2DD9370
	public void OnDragStart() { }

	// RVA: 0x2DD93E4 Offset: 0x2DD93E4 VA: 0x2DD93E4
	public void OnDragRelase() { }

	// RVA: 0x2DD9458 Offset: 0x2DD9458 VA: 0x2DD9458
	public bool IsEventIcon(GameObject go) { }

	// RVA: 0x2DD9528 Offset: 0x2DD9528 VA: 0x2DD9528
	public void UpdateScale(Vector3 mapIconScale) { }

	// RVA: 0x2DD95D8 Offset: 0x2DD95D8 VA: 0x2DD95D8
	public float GetMoveScale() { }

	// RVA: 0x2DD9638 Offset: 0x2DD9638 VA: 0x2DD9638
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x2DD96A8 Offset: 0x2DD96A8 VA: 0x2DD96A8
	private void OnConfirm() { }

	// RVA: 0x2DD997C Offset: 0x2DD997C VA: 0x2DD997C
	public void InitMoveScale(Vector3 scale) { }

	// RVA: 0x2DD9A08 Offset: 0x2DD9A08 VA: 0x2DD9A08
	private void OnCancel() { }

	// RVA: 0x2DD9B74 Offset: 0x2DD9B74 VA: 0x2DD9B74
	private void OnEventSelect(string spriteName) { }

	// RVA: 0x2DD98F4 Offset: 0x2DD98F4 VA: 0x2DD98F4
	private void ShowEventIcon(bool show) { }

	// RVA: 0x2DD9C28 Offset: 0x2DD9C28 VA: 0x2DD9C28
	private void OnBigMapDisabled(bool visible) { }

	// RVA: 0x2DD9E04 Offset: 0x2DD9E04 VA: 0x2DD9E04
	public void .ctor() { }

	// RVA: 0x2DD9E8C Offset: 0x2DD9E8C VA: 0x2DD9E8C
	public void <>iFixBaseProxy_OnUIInit() { }
}
