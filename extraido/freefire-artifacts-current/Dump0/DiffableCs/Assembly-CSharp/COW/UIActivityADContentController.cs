// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityADContentController : UIActivityContentController // TypeDefIndex: 15283
{

	// Fields
	private UIActivityADContentView m_View; // 0xB0
	private UIActivityADContentController.Data m_Data; // 0xB8
	private UIModelActivity m_ModelActivity; // 0xC0
	private ClientActivityDesc m_MainActivityDesc; // 0xC8
	private List<GameObject> mRowList; // 0xD0

	// Methods

	// RVA: 0x191BF54 Offset: 0x191BF54 VA: 0x191BF54
	public static ResourceID GetResourceID() { }

	// RVA: 0x191BFF8 Offset: 0x191BFF8 VA: 0x191BFF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x191C3A8 Offset: 0x191C3A8 VA: 0x191C3A8 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x191CB48 Offset: 0x191CB48 VA: 0x191CB48
	private void SetGotoRow(ClientActivityDesc desc) { }

	// RVA: 0x191D128 Offset: 0x191D128 VA: 0x191D128
	private void BindMainActivityExposure() { }

	// RVA: 0x191C9B0 Offset: 0x191C9B0 VA: 0x191C9B0
	private void ClearActivityExposures() { }

	// RVA: 0x191D224 Offset: 0x191D224 VA: 0x191D224 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x191D288 Offset: 0x191D288 VA: 0x191D288
	private void OnGoToClick() { }

	// RVA: 0x191D474 Offset: 0x191D474 VA: 0x191D474
	private void SendBannerClickLog(uint id) { }

	// RVA: 0x191D5C8 Offset: 0x191D5C8 VA: 0x191D5C8 Slot: 65
	public override void Reload() { }

	// RVA: 0x191D66C Offset: 0x191D66C VA: 0x191D66C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x191D6F8 Offset: 0x191D6F8 VA: 0x191D6F8
	private void <OnUIInit>b__6_0(GameObject e) { }

	[CompilerGenerated]
	// RVA: 0x191D6FC Offset: 0x191D6FC VA: 0x191D6FC
	private void <SetData>b__7_0() { }

	// RVA: 0x191D8B8 Offset: 0x191D8B8 VA: 0x191D8B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x191D8C0 Offset: 0x191D8C0 VA: 0x191D8C0
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x191D8C8 Offset: 0x191D8C8 VA: 0x191D8C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x191D8D0 Offset: 0x191D8D0 VA: 0x191D8D0
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Data // TypeDefIndex: 15279
{

	// Fields
	public uint id; // 0x10
	public uint groupId; // 0x14
	public string url; // 0x18
	public uint goPos; // 0x20
	public string subGoPos; // 0x28
	public bool prefersExternal; // 0x30
	public bool enableGotoButton; // 0x31
	public bool isAnnouncement; // 0x32
	public uint NetworkTextureEndTime; // 0x34

	// Methods

	// RVA: 0x191D8D8 Offset: 0x191D8D8 VA: 0x191D8D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 15280
{

	// Fields
	public ActivityGroupDesc groupDesc; // 0x10

	// Methods

	// RVA: 0x191D8E8 Offset: 0x191D8E8 VA: 0x191D8E8
	public void .ctor() { }

	// RVA: 0x191D8F0 Offset: 0x191D8F0 VA: 0x191D8F0
	internal bool <SetData>b__1(AdvertDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 15281
{

	// Fields
	public UIActivityADContentController <>4__this; // 0x10
	public ClientActivityDesc desc; // 0x18

	// Methods

	// RVA: 0x191D978 Offset: 0x191D978 VA: 0x191D978
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_1 // TypeDefIndex: 15282
{

	// Fields
	public ActivityRowDesc activityRow; // 0x10
	public UIActivityADContentController.<>c__DisplayClass9_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x191D980 Offset: 0x191D980 VA: 0x191D980
	public void .ctor() { }

	// RVA: 0x191D988 Offset: 0x191D988 VA: 0x191D988
	internal void <SetGotoRow>b__0() { }
}
