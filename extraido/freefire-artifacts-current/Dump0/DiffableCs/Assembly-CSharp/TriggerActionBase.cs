// Dll : Assembly-CSharp.dll
// Namespace: 
public class TriggerActionBase : MonoBehaviour // TypeDefIndex: 219
{

	// Fields
	[DisplayName("触发器类型")]
	public GlobalTriggerAction TriggerType; // 0x20
	[DisplayName("触发器作用对象类型")]
	public TriggerActionTarget ActionTargetType; // 0x24
	[DisplayName("动作生效延迟时间")]
	public float DelayTime; // 0x28
	public bool StopWhenEnter; // 0x2C
	public bool DeactivateSelf; // 0x2D

	// Methods

	// RVA: 0x155C9A0 Offset: 0x155C9A0 VA: 0x155C9A0
	public void .ctor() { }
}
