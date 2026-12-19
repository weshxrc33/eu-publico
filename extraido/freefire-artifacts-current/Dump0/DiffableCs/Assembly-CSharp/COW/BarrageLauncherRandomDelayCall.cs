// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class BarrageLauncherRandomDelayCall // TypeDefIndex: 19824
{

	// Fields
	private UIBarrageLauncher m_Launcher; // 0x10
	private float m_TimeMin; // 0x18
	private float m_TimeMax; // 0x1C
	private GetBarrageDataFunc m_GetBarrageDataFunc; // 0x20
	private uint m_DelayCall; // 0x28
	private uint m_rowId; // 0x2C
	private bool m_EventDriven; // 0x30
	private bool m_IsSleeping; // 0x31
	private bool m_IsRunning; // 0x32

	// Properties
	public UIBarrageLauncher Launcher { get; }

	// Methods

	// RVA: 0x2D81D70 Offset: 0x2D81D70 VA: 0x2D81D70
	public UIBarrageLauncher get_Launcher() { }

	// RVA: 0x2D81DC8 Offset: 0x2D81DC8 VA: 0x2D81DC8
	public void .ctor(UIBarrageLauncher launcher, GetBarrageDataFunc getBarrageDataFunc, uint rowId, bool eventDriven) { }

	// RVA: 0x2D81E34 Offset: 0x2D81E34 VA: 0x2D81E34
	public void Start() { }

	// RVA: 0x2D820C0 Offset: 0x2D820C0 VA: 0x2D820C0
	private void Send() { }

	// RVA: 0x2D82448 Offset: 0x2D82448 VA: 0x2D82448
	public void Wake() { }

	// RVA: 0x2D81FBC Offset: 0x2D81FBC VA: 0x2D81FBC
	private float GetFirstLauncherDelay() { }

	// RVA: 0x2D825C4 Offset: 0x2D825C4 VA: 0x2D825C4
	public void StopWithoutHide() { }

	// RVA: 0x2D8267C Offset: 0x2D8267C VA: 0x2D8267C
	public void Stop() { }

	// RVA: 0x2D826DC Offset: 0x2D826DC VA: 0x2D826DC
	private void HideAllBarrage() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BarrageLauncherFunction : MulticastDelegate // TypeDefIndex: 19823
{

	// Methods

	// RVA: 0x2D82E00 Offset: 0x2D82E00 VA: 0x2D82E00
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2D82F24 Offset: 0x2D82F24 VA: 0x2D82F24 Slot: 13
	public virtual void Invoke(UIBarrageLauncher launcher);

	// RVA: 0x2D82F38 Offset: 0x2D82F38 VA: 0x2D82F38 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIBarrageLauncher launcher, AsyncCallback callback, object object);

	// RVA: 0x2D82F88 Offset: 0x2D82F88 VA: 0x2D82F88 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
