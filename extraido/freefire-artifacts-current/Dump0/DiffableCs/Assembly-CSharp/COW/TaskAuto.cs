// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskAuto : BaseTask // TypeDefIndex: 32023
{

	// Fields
	public UIProgressBar progressBar; // 0x88
	public UICustomHoverButton button; // 0x90
	public bool needPress; // 0x98
	public float completeTime; // 0x9C
	private bool m_IsRun; // 0xA0
	private float m_CurTime; // 0xA4
	private bool m_IsTaskFinished; // 0xA8

	// Methods

	// RVA: 0x54B880C Offset: 0x54B880C VA: 0x54B880C
	private void Awake() { }

	// RVA: 0x54B8984 Offset: 0x54B8984 VA: 0x54B8984 Slot: 4
	public override void OnStart() { }

	// RVA: 0x54B8A1C Offset: 0x54B8A1C VA: 0x54B8A1C
	private void OnClick() { }

	// RVA: 0x54B8A8C Offset: 0x54B8A8C VA: 0x54B8A8C
	private void OnPress(bool isPress) { }

	// RVA: 0x54B8B2C Offset: 0x54B8B2C VA: 0x54B8B2C
	protected void Update() { }

	// RVA: 0x54B8C14 Offset: 0x54B8C14 VA: 0x54B8C14 Slot: 10
	protected virtual void OnProgressUpdate(float progress) { }

	// RVA: 0x54B8C84 Offset: 0x54B8C84 VA: 0x54B8C84 Slot: 8
	public override void Pause() { }

	// RVA: 0x54B8D18 Offset: 0x54B8D18 VA: 0x54B8D18 Slot: 5
	public override void OnSuccess() { }

	// RVA: 0x54B8DDC Offset: 0x54B8DDC VA: 0x54B8DDC
	public void .ctor() { }

	// RVA: 0x54B8E60 Offset: 0x54B8E60 VA: 0x54B8E60
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x54B8E64 Offset: 0x54B8E64 VA: 0x54B8E64
	public void <>iFixBaseProxy_Pause() { }

	// RVA: 0x54B8EC0 Offset: 0x54B8EC0 VA: 0x54B8EC0
	public void <>iFixBaseProxy_OnSuccess() { }
}
