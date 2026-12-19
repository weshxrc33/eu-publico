// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSMainEggPathConfig : MonoBehaviour // TypeDefIndex: 15099
{

	// Fields
	[Header("速度（每秒本地坐标单位）")]
	[Tooltip("在路点之间飞行的速度，匀速，到点直接转向")]
	public float FlySpeed; // 0x20
	[Tooltip("点击后飞向目标的速度")]
	public float TargetSpeed; // 0x24
	[Tooltip("飞行时循环播放的动画名")]
	[Header("Spine 动画")]
	public string FlyAnimation; // 0x28
	[Tooltip("停留时循环播放的动画名")]
	public string IdleAnimation; // 0x30
	[Tooltip("飞行动画的播放速率")]
	public float FlyAnimationTimeScale; // 0x38
	[Tooltip("待机动画的播放速率")]
	public float IdleAnimationTimeScale; // 0x3C
	[Tooltip("飞行和待机动画切换的过渡秒数，填 0 直接硬切")]
	public float AnimationMixDuration; // 0x40
	[Tooltip("不勾选时，蝴蝶出现在第一个点时朝向从最后一个点飞来的方向；勾选后按下面的角度")]
	[Header("起始朝向")]
	public bool UseCustomStartAngle; // 0x44
	[Range(-180, 180)]
	[Tooltip("蝴蝶出现在第一个点时的朝向角度，0 朝右，90 朝上。起飞时会直接转向下一个点")]
	public float StartAngle; // 0x48

	// Methods

	// RVA: 0x1863198 Offset: 0x1863198 VA: 0x1863198
	private void OnValidate() { }

	// RVA: 0x186321C Offset: 0x186321C VA: 0x186321C
	public void .ctor() { }
}
