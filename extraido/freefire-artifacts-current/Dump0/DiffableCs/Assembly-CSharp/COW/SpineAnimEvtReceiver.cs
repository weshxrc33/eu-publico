// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SpineAnimEvtReceiver : MonoBehaviour // TypeDefIndex: 24576
{

	// Fields
	[Tooltip("需要监听的动画事件字符串，区分大小写并完整匹配。")]
	public string EventName; // 0x20
	[Tooltip("收到事件后要控制的 Spine 组件。")]
	public SkeletonAnimation TargetSkeleton; // 0x28
	[Tooltip("收到匹配事件后，从头播放一次的动画。")]
	[SpineAnimation("", "TargetSkeleton", true, false)]
	public string TriggerAnimation; // 0x30
	[Tooltip("触发动画完整播放后，是否切换到回归动画。")]
	public bool ReturnToIdle; // 0x38
	[Tooltip("开启回归时，触发动画结束后循环播放的动画。")]
	[SpineAnimation("", "TargetSkeleton", true, false)]
	public string ReturnAnimation; // 0x40
	private EventDispatcher m_EventDispatcher; // 0x48

	// Methods

	// RVA: 0x4457E88 Offset: 0x4457E88 VA: 0x4457E88
	private void OnEnable() { }

	// RVA: 0x4458294 Offset: 0x4458294 VA: 0x4458294
	private void OnDisable() { }

	// RVA: 0x44583A0 Offset: 0x44583A0 VA: 0x44583A0
	private void OnAnimEvent(string eventName) { }

	// RVA: 0x4458088 Offset: 0x4458088 VA: 0x4458088
	private void WarnConfiguration(string fieldName, string detail) { }

	// RVA: 0x4458780 Offset: 0x4458780 VA: 0x4458780
	public void .ctor() { }
}
