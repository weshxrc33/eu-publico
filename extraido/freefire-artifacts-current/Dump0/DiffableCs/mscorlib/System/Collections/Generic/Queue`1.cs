// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DebuggerTypeProxy]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
[DebuggerDisplay(colliders = , value__ = , animTimes = , CheckHelicopter = , SHA256 = , )]
[Serializable]
public class Queue<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T> // TypeDefIndex: 41385
{

	// Fields
	private T[] _array; // 0x0
	private int _head; // 0x0
	private int _tail; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0
	private const int MinimumGrow = 4;
	private const int GrowFactor = 200;

	// Properties
	public int Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE1EC Offset: 0x84CE1EC VA: 0x84CE1EC
	|-Queue<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x84CF010 Offset: 0x84CF010 VA: 0x84CF010
	|-Queue<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x84CFD90 Offset: 0x84CFD90 VA: 0x84CFD90
	|-Queue<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x84D0B40 Offset: 0x84D0B40 VA: 0x84D0B40
	|-Queue<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x84D1964 Offset: 0x84D1964 VA: 0x84D1964
	|-Queue<bool>..ctor
	|
	|-RVA: 0x84D26E4 Offset: 0x84D26E4 VA: 0x84D26E4
	|-Queue<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x84D3534 Offset: 0x84D3534 VA: 0x84D3534
	|-Queue<int>..ctor
	|
	|-RVA: 0x84D42B4 Offset: 0x84D42B4 VA: 0x84D42B4
	|-Queue<Int32Enum>..ctor
	|
	|-RVA: 0x84D5034 Offset: 0x84D5034 VA: 0x84D5034
	|-Queue<object>..ctor
	|
	|-RVA: 0x84D5E28 Offset: 0x84D5E28 VA: 0x84D5E28
	|-Queue<float>..ctor
	|
	|-RVA: 0x84D6BC8 Offset: 0x84D6BC8 VA: 0x84D6BC8
	|-Queue<ushort>..ctor
	|
	|-RVA: 0x84D7948 Offset: 0x84D7948 VA: 0x84D7948
	|-Queue<uint>..ctor
	|
	|-RVA: 0x84D86C8 Offset: 0x84D86C8 VA: 0x84D86C8
	|-Queue<ulong>..ctor
	|
	|-RVA: 0x84D9448 Offset: 0x84D9448 VA: 0x84D9448
	|-Queue<Vector3>..ctor
	|
	|-RVA: 0x84DA220 Offset: 0x84DA220 VA: 0x84DA220
	|-Queue<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x84DB86C Offset: 0x84DB86C VA: 0x84DB86C
	|-Queue<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x84DC690 Offset: 0x84DC690 VA: 0x84DC690
	|-Queue<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x84DD4E0 Offset: 0x84DD4E0 VA: 0x84DD4E0
	|-Queue<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x84DE2FC Offset: 0x84DE2FC VA: 0x84DE2FC
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x84DF118 Offset: 0x84DF118 VA: 0x84DF118
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x84E0088 Offset: 0x84E0088 VA: 0x84E0088
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x84E1068 Offset: 0x84E1068 VA: 0x84E1068
	|-Queue<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x84E1E8C Offset: 0x84E1E8C VA: 0x84E1E8C
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x84E2C7C Offset: 0x84E2C7C VA: 0x84E2C7C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE240 Offset: 0x84CE240 VA: 0x84CE240
	|-Queue<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x84CF064 Offset: 0x84CF064 VA: 0x84CF064
	|-Queue<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x84CFDE4 Offset: 0x84CFDE4 VA: 0x84CFDE4
	|-Queue<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x84D0B94 Offset: 0x84D0B94 VA: 0x84D0B94
	|-Queue<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x84D19B8 Offset: 0x84D19B8 VA: 0x84D19B8
	|-Queue<bool>..ctor
	|
	|-RVA: 0x84D2738 Offset: 0x84D2738 VA: 0x84D2738
	|-Queue<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x84D3588 Offset: 0x84D3588 VA: 0x84D3588
	|-Queue<int>..ctor
	|
	|-RVA: 0x84D4308 Offset: 0x84D4308 VA: 0x84D4308
	|-Queue<Int32Enum>..ctor
	|
	|-RVA: 0x84D5088 Offset: 0x84D5088 VA: 0x84D5088
	|-Queue<object>..ctor
	|
	|-RVA: 0x84D5E7C Offset: 0x84D5E7C VA: 0x84D5E7C
	|-Queue<float>..ctor
	|
	|-RVA: 0x84D6C1C Offset: 0x84D6C1C VA: 0x84D6C1C
	|-Queue<ushort>..ctor
	|
	|-RVA: 0x84D799C Offset: 0x84D799C VA: 0x84D799C
	|-Queue<uint>..ctor
	|
	|-RVA: 0x84D871C Offset: 0x84D871C VA: 0x84D871C
	|-Queue<ulong>..ctor
	|
	|-RVA: 0x84D949C Offset: 0x84D949C VA: 0x84D949C
	|-Queue<Vector3>..ctor
	|
	|-RVA: 0x84DA2A4 Offset: 0x84DA2A4 VA: 0x84DA2A4
	|-Queue<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x84DB8C0 Offset: 0x84DB8C0 VA: 0x84DB8C0
	|-Queue<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x84DC6E4 Offset: 0x84DC6E4 VA: 0x84DC6E4
	|-Queue<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x84DD534 Offset: 0x84DD534 VA: 0x84DD534
	|-Queue<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x84DE350 Offset: 0x84DE350 VA: 0x84DE350
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x84DF16C Offset: 0x84DF16C VA: 0x84DF16C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x84E00DC Offset: 0x84E00DC VA: 0x84E00DC
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x84E10BC Offset: 0x84E10BC VA: 0x84E10BC
	|-Queue<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x84E1EE0 Offset: 0x84E1EE0 VA: 0x84E1EE0
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x84E2CD0 Offset: 0x84E2CD0 VA: 0x84E2CD0
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE334 Offset: 0x84CE334 VA: 0x84CE334
	|-Queue<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x84CF158 Offset: 0x84CF158 VA: 0x84CF158
	|-Queue<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x84CFED8 Offset: 0x84CFED8 VA: 0x84CFED8
	|-Queue<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x84D0C88 Offset: 0x84D0C88 VA: 0x84D0C88
	|-Queue<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x84D1AAC Offset: 0x84D1AAC VA: 0x84D1AAC
	|-Queue<bool>..ctor
	|
	|-RVA: 0x84D282C Offset: 0x84D282C VA: 0x84D282C
	|-Queue<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x84D367C Offset: 0x84D367C VA: 0x84D367C
	|-Queue<int>..ctor
	|
	|-RVA: 0x84D43FC Offset: 0x84D43FC VA: 0x84D43FC
	|-Queue<Int32Enum>..ctor
	|
	|-RVA: 0x84D517C Offset: 0x84D517C VA: 0x84D517C
	|-Queue<object>..ctor
	|
	|-RVA: 0x84D5F70 Offset: 0x84D5F70 VA: 0x84D5F70
	|-Queue<float>..ctor
	|
	|-RVA: 0x84D6D10 Offset: 0x84D6D10 VA: 0x84D6D10
	|-Queue<ushort>..ctor
	|
	|-RVA: 0x84D7A90 Offset: 0x84D7A90 VA: 0x84D7A90
	|-Queue<uint>..ctor
	|
	|-RVA: 0x84D8810 Offset: 0x84D8810 VA: 0x84D8810
	|-Queue<ulong>..ctor
	|
	|-RVA: 0x84D9590 Offset: 0x84D9590 VA: 0x84D9590
	|-Queue<Vector3>..ctor
	|
	|-RVA: 0x84DA398 Offset: 0x84DA398 VA: 0x84DA398
	|-Queue<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x84DB9B4 Offset: 0x84DB9B4 VA: 0x84DB9B4
	|-Queue<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x84DC7D8 Offset: 0x84DC7D8 VA: 0x84DC7D8
	|-Queue<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x84DD628 Offset: 0x84DD628 VA: 0x84DD628
	|-Queue<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x84DE444 Offset: 0x84DE444 VA: 0x84DE444
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x84DF260 Offset: 0x84DF260 VA: 0x84DF260
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x84E01D0 Offset: 0x84E01D0 VA: 0x84E01D0
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x84E11B0 Offset: 0x84E11B0 VA: 0x84E11B0
	|-Queue<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x84E1FD4 Offset: 0x84E1FD4 VA: 0x84E1FD4
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x84E2DC4 Offset: 0x84E2DC4 VA: 0x84E2DC4
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE404 Offset: 0x84CE404 VA: 0x84CE404
	|-Queue<KeyValuePair<int, object>>.get_Count
	|
	|-RVA: 0x84CF228 Offset: 0x84CF228 VA: 0x84CF228
	|-Queue<KeyValuePair<int, ResourceID>>.get_Count
	|
	|-RVA: 0x84CFFA8 Offset: 0x84CFFA8 VA: 0x84CFFA8
	|-Queue<KeyValuePair<IntPtr, int>>.get_Count
	|
	|-RVA: 0x84D0D58 Offset: 0x84D0D58 VA: 0x84D0D58
	|-Queue<KeyValuePair<ResourceID, object>>.get_Count
	|
	|-RVA: 0x84D1B7C Offset: 0x84D1B7C VA: 0x84D1B7C
	|-Queue<bool>.get_Count
	|
	|-RVA: 0x84D28FC Offset: 0x84D28FC VA: 0x84D28FC
	|-Queue<HMGPJFPFGNN>.get_Count
	|
	|-RVA: 0x84D374C Offset: 0x84D374C VA: 0x84D374C
	|-Queue<int>.get_Count
	|
	|-RVA: 0x84D44CC Offset: 0x84D44CC VA: 0x84D44CC
	|-Queue<Int32Enum>.get_Count
	|
	|-RVA: 0x84D524C Offset: 0x84D524C VA: 0x84D524C
	|-Queue<object>.get_Count
	|
	|-RVA: 0x84D6040 Offset: 0x84D6040 VA: 0x84D6040
	|-Queue<float>.get_Count
	|
	|-RVA: 0x84D6DE0 Offset: 0x84D6DE0 VA: 0x84D6DE0
	|-Queue<ushort>.get_Count
	|
	|-RVA: 0x84D7B60 Offset: 0x84D7B60 VA: 0x84D7B60
	|-Queue<uint>.get_Count
	|
	|-RVA: 0x84D88E0 Offset: 0x84D88E0 VA: 0x84D88E0
	|-Queue<ulong>.get_Count
	|
	|-RVA: 0x84D9660 Offset: 0x84D9660 VA: 0x84D9660
	|-Queue<Vector3>.get_Count
	|
	|-RVA: 0x84DA494 Offset: 0x84DA494 VA: 0x84DA494
	|-Queue<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x84DBA84 Offset: 0x84DBA84 VA: 0x84DBA84
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.get_Count
	|
	|-RVA: 0x84DC8A8 Offset: 0x84DC8A8 VA: 0x84DC8A8
	|-Queue<MeteorEffectController.MeteorShowerTime>.get_Count
	|
	|-RVA: 0x84DD6F8 Offset: 0x84DD6F8 VA: 0x84DD6F8
	|-Queue<UGCEditorManager.ExportPendingCallback>.get_Count
	|
	|-RVA: 0x84DE514 Offset: 0x84DE514 VA: 0x84DE514
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.get_Count
	|
	|-RVA: 0x84DF330 Offset: 0x84DF330 VA: 0x84DF330
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.get_Count
	|
	|-RVA: 0x84E02A0 Offset: 0x84E02A0 VA: 0x84E02A0
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.get_Count
	|
	|-RVA: 0x84E1280 Offset: 0x84E1280 VA: 0x84E1280
	|-Queue<UIHudOBCountController.LikeDisplayData>.get_Count
	|
	|-RVA: 0x84E20A4 Offset: 0x84E20A4 VA: 0x84E20A4
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.get_Count
	|
	|-RVA: 0x84E2E94 Offset: 0x84E2E94 VA: 0x84E2E94
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE40C Offset: 0x84CE40C VA: 0x84CE40C
	|-Queue<KeyValuePair<int, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84CF230 Offset: 0x84CF230 VA: 0x84CF230
	|-Queue<KeyValuePair<int, ResourceID>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84CFFB0 Offset: 0x84CFFB0 VA: 0x84CFFB0
	|-Queue<KeyValuePair<IntPtr, int>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D0D60 Offset: 0x84D0D60 VA: 0x84D0D60
	|-Queue<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D1B84 Offset: 0x84D1B84 VA: 0x84D1B84
	|-Queue<bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D2904 Offset: 0x84D2904 VA: 0x84D2904
	|-Queue<HMGPJFPFGNN>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D3754 Offset: 0x84D3754 VA: 0x84D3754
	|-Queue<int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D44D4 Offset: 0x84D44D4 VA: 0x84D44D4
	|-Queue<Int32Enum>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D5254 Offset: 0x84D5254 VA: 0x84D5254
	|-Queue<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D6048 Offset: 0x84D6048 VA: 0x84D6048
	|-Queue<float>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D6DE8 Offset: 0x84D6DE8 VA: 0x84D6DE8
	|-Queue<ushort>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D7B68 Offset: 0x84D7B68 VA: 0x84D7B68
	|-Queue<uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D88E8 Offset: 0x84D88E8 VA: 0x84D88E8
	|-Queue<ulong>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84D9668 Offset: 0x84D9668 VA: 0x84D9668
	|-Queue<Vector3>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DA49C Offset: 0x84DA49C VA: 0x84DA49C
	|-Queue<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DBA8C Offset: 0x84DBA8C VA: 0x84DBA8C
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DC8B0 Offset: 0x84DC8B0 VA: 0x84DC8B0
	|-Queue<MeteorEffectController.MeteorShowerTime>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DD700 Offset: 0x84DD700 VA: 0x84DD700
	|-Queue<UGCEditorManager.ExportPendingCallback>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DE51C Offset: 0x84DE51C VA: 0x84DE51C
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84DF338 Offset: 0x84DF338 VA: 0x84DF338
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84E02A8 Offset: 0x84E02A8 VA: 0x84E02A8
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84E1288 Offset: 0x84E1288 VA: 0x84E1288
	|-Queue<UIHudOBCountController.LikeDisplayData>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84E20AC Offset: 0x84E20AC VA: 0x84E20AC
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x84E2E9C Offset: 0x84E2E9C VA: 0x84E2E9C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE414 Offset: 0x84CE414 VA: 0x84CE414
	|-Queue<KeyValuePair<int, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84CF238 Offset: 0x84CF238 VA: 0x84CF238
	|-Queue<KeyValuePair<int, ResourceID>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84CFFB8 Offset: 0x84CFFB8 VA: 0x84CFFB8
	|-Queue<KeyValuePair<IntPtr, int>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D0D68 Offset: 0x84D0D68 VA: 0x84D0D68
	|-Queue<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D1B8C Offset: 0x84D1B8C VA: 0x84D1B8C
	|-Queue<bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D290C Offset: 0x84D290C VA: 0x84D290C
	|-Queue<HMGPJFPFGNN>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D375C Offset: 0x84D375C VA: 0x84D375C
	|-Queue<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D44DC Offset: 0x84D44DC VA: 0x84D44DC
	|-Queue<Int32Enum>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D525C Offset: 0x84D525C VA: 0x84D525C
	|-Queue<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D6050 Offset: 0x84D6050 VA: 0x84D6050
	|-Queue<float>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D6DF0 Offset: 0x84D6DF0 VA: 0x84D6DF0
	|-Queue<ushort>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D7B70 Offset: 0x84D7B70 VA: 0x84D7B70
	|-Queue<uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D88F0 Offset: 0x84D88F0 VA: 0x84D88F0
	|-Queue<ulong>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84D9670 Offset: 0x84D9670 VA: 0x84D9670
	|-Queue<Vector3>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DA4A4 Offset: 0x84DA4A4 VA: 0x84DA4A4
	|-Queue<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DBA94 Offset: 0x84DBA94 VA: 0x84DBA94
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DC8B8 Offset: 0x84DC8B8 VA: 0x84DC8B8
	|-Queue<MeteorEffectController.MeteorShowerTime>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DD708 Offset: 0x84DD708 VA: 0x84DD708
	|-Queue<UGCEditorManager.ExportPendingCallback>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DE524 Offset: 0x84DE524 VA: 0x84DE524
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84DF340 Offset: 0x84DF340 VA: 0x84DF340
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84E02B0 Offset: 0x84E02B0 VA: 0x84E02B0
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84E1290 Offset: 0x84E1290 VA: 0x84E1290
	|-Queue<UIHudOBCountController.LikeDisplayData>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84E20B4 Offset: 0x84E20B4 VA: 0x84E20B4
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x84E2EA4 Offset: 0x84E2EA4 VA: 0x84E2EA4
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE49C Offset: 0x84CE49C VA: 0x84CE49C
	|-Queue<KeyValuePair<int, object>>.Clear
	|
	|-RVA: 0x84CF2C0 Offset: 0x84CF2C0 VA: 0x84CF2C0
	|-Queue<KeyValuePair<int, ResourceID>>.Clear
	|
	|-RVA: 0x84D0040 Offset: 0x84D0040 VA: 0x84D0040
	|-Queue<KeyValuePair<IntPtr, int>>.Clear
	|
	|-RVA: 0x84D0DF0 Offset: 0x84D0DF0 VA: 0x84D0DF0
	|-Queue<KeyValuePair<ResourceID, object>>.Clear
	|
	|-RVA: 0x84D1C14 Offset: 0x84D1C14 VA: 0x84D1C14
	|-Queue<bool>.Clear
	|
	|-RVA: 0x84D2994 Offset: 0x84D2994 VA: 0x84D2994
	|-Queue<HMGPJFPFGNN>.Clear
	|
	|-RVA: 0x84D37E4 Offset: 0x84D37E4 VA: 0x84D37E4
	|-Queue<int>.Clear
	|
	|-RVA: 0x84D4564 Offset: 0x84D4564 VA: 0x84D4564
	|-Queue<Int32Enum>.Clear
	|
	|-RVA: 0x84D52E4 Offset: 0x84D52E4 VA: 0x84D52E4
	|-Queue<object>.Clear
	|
	|-RVA: 0x84D60D8 Offset: 0x84D60D8 VA: 0x84D60D8
	|-Queue<float>.Clear
	|
	|-RVA: 0x84D6E78 Offset: 0x84D6E78 VA: 0x84D6E78
	|-Queue<ushort>.Clear
	|
	|-RVA: 0x84D7BF8 Offset: 0x84D7BF8 VA: 0x84D7BF8
	|-Queue<uint>.Clear
	|
	|-RVA: 0x84D8978 Offset: 0x84D8978 VA: 0x84D8978
	|-Queue<ulong>.Clear
	|
	|-RVA: 0x84D96F8 Offset: 0x84D96F8 VA: 0x84D96F8
	|-Queue<Vector3>.Clear
	|
	|-RVA: 0x84DA52C Offset: 0x84DA52C VA: 0x84DA52C
	|-Queue<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x84DBB1C Offset: 0x84DBB1C VA: 0x84DBB1C
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.Clear
	|
	|-RVA: 0x84DC940 Offset: 0x84DC940 VA: 0x84DC940
	|-Queue<MeteorEffectController.MeteorShowerTime>.Clear
	|
	|-RVA: 0x84DD790 Offset: 0x84DD790 VA: 0x84DD790
	|-Queue<UGCEditorManager.ExportPendingCallback>.Clear
	|
	|-RVA: 0x84DE5AC Offset: 0x84DE5AC VA: 0x84DE5AC
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.Clear
	|
	|-RVA: 0x84DF3C8 Offset: 0x84DF3C8 VA: 0x84DF3C8
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.Clear
	|
	|-RVA: 0x84E0338 Offset: 0x84E0338 VA: 0x84E0338
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.Clear
	|
	|-RVA: 0x84E1318 Offset: 0x84E1318 VA: 0x84E1318
	|-Queue<UIHudOBCountController.LikeDisplayData>.Clear
	|
	|-RVA: 0x84E213C Offset: 0x84E213C VA: 0x84E213C
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Clear
	|
	|-RVA: 0x84E2F2C Offset: 0x84E2F2C VA: 0x84E2F2C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE510 Offset: 0x84CE510 VA: 0x84CE510
	|-Queue<KeyValuePair<int, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84CF2E0 Offset: 0x84CF2E0 VA: 0x84CF2E0
	|-Queue<KeyValuePair<int, ResourceID>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D0060 Offset: 0x84D0060 VA: 0x84D0060
	|-Queue<KeyValuePair<IntPtr, int>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D0E64 Offset: 0x84D0E64 VA: 0x84D0E64
	|-Queue<KeyValuePair<ResourceID, object>>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D1C34 Offset: 0x84D1C34 VA: 0x84D1C34
	|-Queue<bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D29B4 Offset: 0x84D29B4 VA: 0x84D29B4
	|-Queue<HMGPJFPFGNN>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D3804 Offset: 0x84D3804 VA: 0x84D3804
	|-Queue<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D4584 Offset: 0x84D4584 VA: 0x84D4584
	|-Queue<Int32Enum>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D5358 Offset: 0x84D5358 VA: 0x84D5358
	|-Queue<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D60F8 Offset: 0x84D60F8 VA: 0x84D60F8
	|-Queue<float>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D6E98 Offset: 0x84D6E98 VA: 0x84D6E98
	|-Queue<ushort>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D7C18 Offset: 0x84D7C18 VA: 0x84D7C18
	|-Queue<uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D8998 Offset: 0x84D8998 VA: 0x84D8998
	|-Queue<ulong>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84D9718 Offset: 0x84D9718 VA: 0x84D9718
	|-Queue<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DA5CC Offset: 0x84DA5CC VA: 0x84DA5CC
	|-Queue<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DBB90 Offset: 0x84DBB90 VA: 0x84DBB90
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DC960 Offset: 0x84DC960 VA: 0x84DC960
	|-Queue<MeteorEffectController.MeteorShowerTime>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DD804 Offset: 0x84DD804 VA: 0x84DD804
	|-Queue<UGCEditorManager.ExportPendingCallback>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DE620 Offset: 0x84DE620 VA: 0x84DE620
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84DF43C Offset: 0x84DF43C VA: 0x84DF43C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84E03AC Offset: 0x84E03AC VA: 0x84E03AC
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84E138C Offset: 0x84E138C VA: 0x84E138C
	|-Queue<UIHudOBCountController.LikeDisplayData>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84E215C Offset: 0x84E215C VA: 0x84E215C
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x84E2F4C Offset: 0x84E2F4C VA: 0x84E2F4C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void Enqueue(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE80C Offset: 0x84CE80C VA: 0x84CE80C
	|-Queue<KeyValuePair<int, object>>.Enqueue
	|
	|-RVA: 0x84CF5DC Offset: 0x84CF5DC VA: 0x84CF5DC
	|-Queue<KeyValuePair<int, ResourceID>>.Enqueue
	|
	|-RVA: 0x84D035C Offset: 0x84D035C VA: 0x84D035C
	|-Queue<KeyValuePair<IntPtr, int>>.Enqueue
	|
	|-RVA: 0x84D1160 Offset: 0x84D1160 VA: 0x84D1160
	|-Queue<KeyValuePair<ResourceID, object>>.Enqueue
	|
	|-RVA: 0x84D1F30 Offset: 0x84D1F30 VA: 0x84D1F30
	|-Queue<bool>.Enqueue
	|
	|-RVA: 0x84D2CB0 Offset: 0x84D2CB0 VA: 0x84D2CB0
	|-Queue<HMGPJFPFGNN>.Enqueue
	|
	|-RVA: 0x84D3B00 Offset: 0x84D3B00 VA: 0x84D3B00
	|-Queue<int>.Enqueue
	|
	|-RVA: 0x84D4880 Offset: 0x84D4880 VA: 0x84D4880
	|-Queue<Int32Enum>.Enqueue
	|
	|-RVA: 0x84D5654 Offset: 0x84D5654 VA: 0x84D5654
	|-Queue<object>.Enqueue
	|
	|-RVA: 0x84D63F4 Offset: 0x84D63F4 VA: 0x84D63F4
	|-Queue<float>.Enqueue
	|
	|-RVA: 0x84D7194 Offset: 0x84D7194 VA: 0x84D7194
	|-Queue<ushort>.Enqueue
	|
	|-RVA: 0x84D7F14 Offset: 0x84D7F14 VA: 0x84D7F14
	|-Queue<uint>.Enqueue
	|
	|-RVA: 0x84D8C94 Offset: 0x84D8C94 VA: 0x84D8C94
	|-Queue<ulong>.Enqueue
	|
	|-RVA: 0x84D9A14 Offset: 0x84D9A14 VA: 0x84D9A14
	|-Queue<Vector3>.Enqueue
	|
	|-RVA: 0x84DA8C8 Offset: 0x84DA8C8 VA: 0x84DA8C8
	|-Queue<__Il2CppFullySharedGenericType>.Enqueue
	|
	|-RVA: 0x84DBE8C Offset: 0x84DBE8C VA: 0x84DBE8C
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.Enqueue
	|
	|-RVA: 0x84DCC5C Offset: 0x84DCC5C VA: 0x84DCC5C
	|-Queue<MeteorEffectController.MeteorShowerTime>.Enqueue
	|
	|-RVA: 0x84DDB00 Offset: 0x84DDB00 VA: 0x84DDB00
	|-Queue<UGCEditorManager.ExportPendingCallback>.Enqueue
	|
	|-RVA: 0x84DE91C Offset: 0x84DE91C VA: 0x84DE91C
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.Enqueue
	|
	|-RVA: 0x84DF738 Offset: 0x84DF738 VA: 0x84DF738
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.Enqueue
	|
	|-RVA: 0x84E06A8 Offset: 0x84E06A8 VA: 0x84E06A8
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.Enqueue
	|
	|-RVA: 0x84E1688 Offset: 0x84E1688 VA: 0x84E1688
	|-Queue<UIHudOBCountController.LikeDisplayData>.Enqueue
	|
	|-RVA: 0x84E2458 Offset: 0x84E2458 VA: 0x84E2458
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Enqueue
	|
	|-RVA: 0x84E3248 Offset: 0x84E3248 VA: 0x84E3248
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.Enqueue
	*/

	// RVA: -1 Offset: -1
	public Queue.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE910 Offset: 0x84CE910 VA: 0x84CE910
	|-Queue<KeyValuePair<int, object>>.GetEnumerator
	|
	|-RVA: 0x84CF6C8 Offset: 0x84CF6C8 VA: 0x84CF6C8
	|-Queue<KeyValuePair<int, ResourceID>>.GetEnumerator
	|
	|-RVA: 0x84D0454 Offset: 0x84D0454 VA: 0x84D0454
	|-Queue<KeyValuePair<IntPtr, int>>.GetEnumerator
	|
	|-RVA: 0x84D1264 Offset: 0x84D1264 VA: 0x84D1264
	|-Queue<KeyValuePair<ResourceID, object>>.GetEnumerator
	|
	|-RVA: 0x84D201C Offset: 0x84D201C VA: 0x84D201C
	|-Queue<bool>.GetEnumerator
	|
	|-RVA: 0x84D2DDC Offset: 0x84D2DDC VA: 0x84D2DDC
	|-Queue<HMGPJFPFGNN>.GetEnumerator
	|
	|-RVA: 0x84D3BEC Offset: 0x84D3BEC VA: 0x84D3BEC
	|-Queue<int>.GetEnumerator
	|
	|-RVA: 0x84D496C Offset: 0x84D496C VA: 0x84D496C
	|-Queue<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x84D5748 Offset: 0x84D5748 VA: 0x84D5748
	|-Queue<object>.GetEnumerator
	|
	|-RVA: 0x84D64E8 Offset: 0x84D64E8 VA: 0x84D64E8
	|-Queue<float>.GetEnumerator
	|
	|-RVA: 0x84D7280 Offset: 0x84D7280 VA: 0x84D7280
	|-Queue<ushort>.GetEnumerator
	|
	|-RVA: 0x84D8000 Offset: 0x84D8000 VA: 0x84D8000
	|-Queue<uint>.GetEnumerator
	|
	|-RVA: 0x84D8D80 Offset: 0x84D8D80 VA: 0x84D8D80
	|-Queue<ulong>.GetEnumerator
	|
	|-RVA: 0x84D9B20 Offset: 0x84D9B20 VA: 0x84D9B20
	|-Queue<Vector3>.GetEnumerator
	|
	|-RVA: 0x84DAB44 Offset: 0x84DAB44 VA: 0x84DAB44
	|-Queue<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x84DBF90 Offset: 0x84DBF90 VA: 0x84DBF90
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.GetEnumerator
	|
	|-RVA: 0x84DCD88 Offset: 0x84DCD88 VA: 0x84DCD88
	|-Queue<MeteorEffectController.MeteorShowerTime>.GetEnumerator
	|
	|-RVA: 0x84DDC00 Offset: 0x84DDC00 VA: 0x84DDC00
	|-Queue<UGCEditorManager.ExportPendingCallback>.GetEnumerator
	|
	|-RVA: 0x84DEA1C Offset: 0x84DEA1C VA: 0x84DEA1C
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.GetEnumerator
	|
	|-RVA: 0x84DF888 Offset: 0x84DF888 VA: 0x84DF888
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.GetEnumerator
	|
	|-RVA: 0x84E0810 Offset: 0x84E0810 VA: 0x84E0810
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.GetEnumerator
	|
	|-RVA: 0x84E178C Offset: 0x84E178C VA: 0x84E178C
	|-Queue<UIHudOBCountController.LikeDisplayData>.GetEnumerator
	|
	|-RVA: 0x84E256C Offset: 0x84E256C VA: 0x84E256C
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.GetEnumerator
	|
	|-RVA: 0x84E3340 Offset: 0x84E3340 VA: 0x84E3340
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE95C Offset: 0x84CE95C VA: 0x84CE95C
	|-Queue<KeyValuePair<int, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84CF714 Offset: 0x84CF714 VA: 0x84CF714
	|-Queue<KeyValuePair<int, ResourceID>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D04A0 Offset: 0x84D04A0 VA: 0x84D04A0
	|-Queue<KeyValuePair<IntPtr, int>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D12B0 Offset: 0x84D12B0 VA: 0x84D12B0
	|-Queue<KeyValuePair<ResourceID, object>>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D2068 Offset: 0x84D2068 VA: 0x84D2068
	|-Queue<bool>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D2E2C Offset: 0x84D2E2C VA: 0x84D2E2C
	|-Queue<HMGPJFPFGNN>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D3C38 Offset: 0x84D3C38 VA: 0x84D3C38
	|-Queue<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D49B8 Offset: 0x84D49B8 VA: 0x84D49B8
	|-Queue<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D5794 Offset: 0x84D5794 VA: 0x84D5794
	|-Queue<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D6534 Offset: 0x84D6534 VA: 0x84D6534
	|-Queue<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D72CC Offset: 0x84D72CC VA: 0x84D72CC
	|-Queue<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D804C Offset: 0x84D804C VA: 0x84D804C
	|-Queue<uint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D8DCC Offset: 0x84D8DCC VA: 0x84D8DCC
	|-Queue<ulong>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84D9B6C Offset: 0x84D9B6C VA: 0x84D9B6C
	|-Queue<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DAC2C Offset: 0x84DAC2C VA: 0x84DAC2C
	|-Queue<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DBFDC Offset: 0x84DBFDC VA: 0x84DBFDC
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DCDD8 Offset: 0x84DCDD8 VA: 0x84DCDD8
	|-Queue<MeteorEffectController.MeteorShowerTime>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DDC4C Offset: 0x84DDC4C VA: 0x84DDC4C
	|-Queue<UGCEditorManager.ExportPendingCallback>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DEA68 Offset: 0x84DEA68 VA: 0x84DEA68
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84DF8DC Offset: 0x84DF8DC VA: 0x84DF8DC
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E0868 Offset: 0x84E0868 VA: 0x84E0868
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E17D8 Offset: 0x84E17D8 VA: 0x84E17D8
	|-Queue<UIHudOBCountController.LikeDisplayData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E25BC Offset: 0x84E25BC VA: 0x84E25BC
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E338C Offset: 0x84E338C VA: 0x84E338C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CE9E4 Offset: 0x84CE9E4 VA: 0x84CE9E4
	|-Queue<KeyValuePair<int, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84CF7A4 Offset: 0x84CF7A4 VA: 0x84CF7A4
	|-Queue<KeyValuePair<int, ResourceID>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D0528 Offset: 0x84D0528 VA: 0x84D0528
	|-Queue<KeyValuePair<IntPtr, int>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D1338 Offset: 0x84D1338 VA: 0x84D1338
	|-Queue<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D20F8 Offset: 0x84D20F8 VA: 0x84D20F8
	|-Queue<bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D2EC0 Offset: 0x84D2EC0 VA: 0x84D2EC0
	|-Queue<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D3CC8 Offset: 0x84D3CC8 VA: 0x84D3CC8
	|-Queue<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D4A48 Offset: 0x84D4A48 VA: 0x84D4A48
	|-Queue<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D5824 Offset: 0x84D5824 VA: 0x84D5824
	|-Queue<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D65C4 Offset: 0x84D65C4 VA: 0x84D65C4
	|-Queue<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D735C Offset: 0x84D735C VA: 0x84D735C
	|-Queue<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D80DC Offset: 0x84D80DC VA: 0x84D80DC
	|-Queue<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D8E5C Offset: 0x84D8E5C VA: 0x84D8E5C
	|-Queue<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84D9BF4 Offset: 0x84D9BF4 VA: 0x84D9BF4
	|-Queue<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DAD1C Offset: 0x84DAD1C VA: 0x84DAD1C
	|-Queue<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DC064 Offset: 0x84DC064 VA: 0x84DC064
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DCE6C Offset: 0x84DCE6C VA: 0x84DCE6C
	|-Queue<MeteorEffectController.MeteorShowerTime>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DDCD4 Offset: 0x84DDCD4 VA: 0x84DDCD4
	|-Queue<UGCEditorManager.ExportPendingCallback>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DEAF0 Offset: 0x84DEAF0 VA: 0x84DEAF0
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84DF97C Offset: 0x84DF97C VA: 0x84DF97C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E091C Offset: 0x84E091C VA: 0x84E091C
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E1860 Offset: 0x84E1860 VA: 0x84E1860
	|-Queue<UIHudOBCountController.LikeDisplayData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E2650 Offset: 0x84E2650 VA: 0x84E2650
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E341C Offset: 0x84E341C VA: 0x84E341C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T Dequeue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEA6C Offset: 0x84CEA6C VA: 0x84CEA6C
	|-Queue<KeyValuePair<int, object>>.Dequeue
	|
	|-RVA: 0x84CF834 Offset: 0x84CF834 VA: 0x84CF834
	|-Queue<KeyValuePair<int, ResourceID>>.Dequeue
	|
	|-RVA: 0x84D05B0 Offset: 0x84D05B0 VA: 0x84D05B0
	|-Queue<KeyValuePair<IntPtr, int>>.Dequeue
	|
	|-RVA: 0x84D13C0 Offset: 0x84D13C0 VA: 0x84D13C0
	|-Queue<KeyValuePair<ResourceID, object>>.Dequeue
	|
	|-RVA: 0x84D2188 Offset: 0x84D2188 VA: 0x84D2188
	|-Queue<bool>.Dequeue
	|
	|-RVA: 0x84D2F54 Offset: 0x84D2F54 VA: 0x84D2F54
	|-Queue<HMGPJFPFGNN>.Dequeue
	|
	|-RVA: 0x84D3D58 Offset: 0x84D3D58 VA: 0x84D3D58
	|-Queue<int>.Dequeue
	|
	|-RVA: 0x84D4AD8 Offset: 0x84D4AD8 VA: 0x84D4AD8
	|-Queue<Int32Enum>.Dequeue
	|
	|-RVA: 0x84D58B4 Offset: 0x84D58B4 VA: 0x84D58B4
	|-Queue<object>.Dequeue
	|
	|-RVA: 0x84D6654 Offset: 0x84D6654 VA: 0x84D6654
	|-Queue<float>.Dequeue
	|
	|-RVA: 0x84D73EC Offset: 0x84D73EC VA: 0x84D73EC
	|-Queue<ushort>.Dequeue
	|
	|-RVA: 0x84D816C Offset: 0x84D816C VA: 0x84D816C
	|-Queue<uint>.Dequeue
	|
	|-RVA: 0x84D8EEC Offset: 0x84D8EEC VA: 0x84D8EEC
	|-Queue<ulong>.Dequeue
	|
	|-RVA: 0x84D9C7C Offset: 0x84D9C7C VA: 0x84D9C7C
	|-Queue<Vector3>.Dequeue
	|
	|-RVA: 0x84DAE0C Offset: 0x84DAE0C VA: 0x84DAE0C
	|-Queue<__Il2CppFullySharedGenericType>.Dequeue
	|
	|-RVA: 0x84DC0EC Offset: 0x84DC0EC VA: 0x84DC0EC
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.Dequeue
	|
	|-RVA: 0x84DCF00 Offset: 0x84DCF00 VA: 0x84DCF00
	|-Queue<MeteorEffectController.MeteorShowerTime>.Dequeue
	|
	|-RVA: 0x84DDD5C Offset: 0x84DDD5C VA: 0x84DDD5C
	|-Queue<UGCEditorManager.ExportPendingCallback>.Dequeue
	|
	|-RVA: 0x84DEB78 Offset: 0x84DEB78 VA: 0x84DEB78
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.Dequeue
	|
	|-RVA: 0x84DFA1C Offset: 0x84DFA1C VA: 0x84DFA1C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.Dequeue
	|
	|-RVA: 0x84E09D0 Offset: 0x84E09D0 VA: 0x84E09D0
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.Dequeue
	|
	|-RVA: 0x84E18E8 Offset: 0x84E18E8 VA: 0x84E18E8
	|-Queue<UIHudOBCountController.LikeDisplayData>.Dequeue
	|
	|-RVA: 0x84E26E4 Offset: 0x84E26E4 VA: 0x84E26E4
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Dequeue
	|
	|-RVA: 0x84E34AC Offset: 0x84E34AC VA: 0x84E34AC
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.Dequeue
	*/

	// RVA: -1 Offset: -1
	public T Peek() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEB80 Offset: 0x84CEB80 VA: 0x84CEB80
	|-Queue<KeyValuePair<int, object>>.Peek
	|
	|-RVA: 0x84CF928 Offset: 0x84CF928 VA: 0x84CF928
	|-Queue<KeyValuePair<int, ResourceID>>.Peek
	|
	|-RVA: 0x84D06B0 Offset: 0x84D06B0 VA: 0x84D06B0
	|-Queue<KeyValuePair<IntPtr, int>>.Peek
	|
	|-RVA: 0x84D14D4 Offset: 0x84D14D4 VA: 0x84D14D4
	|-Queue<KeyValuePair<ResourceID, object>>.Peek
	|
	|-RVA: 0x84D227C Offset: 0x84D227C VA: 0x84D227C
	|-Queue<bool>.Peek
	|
	|-RVA: 0x84D3054 Offset: 0x84D3054 VA: 0x84D3054
	|-Queue<HMGPJFPFGNN>.Peek
	|
	|-RVA: 0x84D3E4C Offset: 0x84D3E4C VA: 0x84D3E4C
	|-Queue<int>.Peek
	|
	|-RVA: 0x84D4BCC Offset: 0x84D4BCC VA: 0x84D4BCC
	|-Queue<Int32Enum>.Peek
	|
	|-RVA: 0x84D59C0 Offset: 0x84D59C0 VA: 0x84D59C0
	|-Queue<object>.Peek
	|
	|-RVA: 0x84D6750 Offset: 0x84D6750 VA: 0x84D6750
	|-Queue<float>.Peek
	|
	|-RVA: 0x84D74E0 Offset: 0x84D74E0 VA: 0x84D74E0
	|-Queue<ushort>.Peek
	|
	|-RVA: 0x84D8260 Offset: 0x84D8260 VA: 0x84D8260
	|-Queue<uint>.Peek
	|
	|-RVA: 0x84D8FE0 Offset: 0x84D8FE0 VA: 0x84D8FE0
	|-Queue<ulong>.Peek
	|
	|-RVA: 0x84D9D90 Offset: 0x84D9D90 VA: 0x84D9D90
	|-Queue<Vector3>.Peek
	|
	|-RVA: 0x84DB0E0 Offset: 0x84DB0E0 VA: 0x84DB0E0
	|-Queue<__Il2CppFullySharedGenericType>.Peek
	|
	|-RVA: 0x84DC200 Offset: 0x84DC200 VA: 0x84DC200
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.Peek
	|
	|-RVA: 0x84DD000 Offset: 0x84DD000 VA: 0x84DD000
	|-Queue<MeteorEffectController.MeteorShowerTime>.Peek
	|
	|-RVA: 0x84DDE6C Offset: 0x84DDE6C VA: 0x84DDE6C
	|-Queue<UGCEditorManager.ExportPendingCallback>.Peek
	|
	|-RVA: 0x84DEC88 Offset: 0x84DEC88 VA: 0x84DEC88
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.Peek
	|
	|-RVA: 0x84DFB70 Offset: 0x84DFB70 VA: 0x84DFB70
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.Peek
	|
	|-RVA: 0x84E0B38 Offset: 0x84E0B38 VA: 0x84E0B38
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.Peek
	|
	|-RVA: 0x84E19FC Offset: 0x84E19FC VA: 0x84E19FC
	|-Queue<UIHudOBCountController.LikeDisplayData>.Peek
	|
	|-RVA: 0x84E27D8 Offset: 0x84E27D8 VA: 0x84E27D8
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Peek
	|
	|-RVA: 0x84E35AC Offset: 0x84E35AC VA: 0x84E35AC
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.Peek
	*/

	// RVA: -1 Offset: -1
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEC20 Offset: 0x84CEC20 VA: 0x84CEC20
	|-Queue<KeyValuePair<int, object>>.Contains
	|
	|-RVA: 0x84CF9C8 Offset: 0x84CF9C8 VA: 0x84CF9C8
	|-Queue<KeyValuePair<int, ResourceID>>.Contains
	|
	|-RVA: 0x84D0750 Offset: 0x84D0750 VA: 0x84D0750
	|-Queue<KeyValuePair<IntPtr, int>>.Contains
	|
	|-RVA: 0x84D1574 Offset: 0x84D1574 VA: 0x84D1574
	|-Queue<KeyValuePair<ResourceID, object>>.Contains
	|
	|-RVA: 0x84D231C Offset: 0x84D231C VA: 0x84D231C
	|-Queue<bool>.Contains
	|
	|-RVA: 0x84D3104 Offset: 0x84D3104 VA: 0x84D3104
	|-Queue<HMGPJFPFGNN>.Contains
	|
	|-RVA: 0x84D3EEC Offset: 0x84D3EEC VA: 0x84D3EEC
	|-Queue<int>.Contains
	|
	|-RVA: 0x84D4C6C Offset: 0x84D4C6C VA: 0x84D4C6C
	|-Queue<Int32Enum>.Contains
	|
	|-RVA: 0x84D5A60 Offset: 0x84D5A60 VA: 0x84D5A60
	|-Queue<object>.Contains
	|
	|-RVA: 0x84D67F0 Offset: 0x84D67F0 VA: 0x84D67F0
	|-Queue<float>.Contains
	|
	|-RVA: 0x84D7580 Offset: 0x84D7580 VA: 0x84D7580
	|-Queue<ushort>.Contains
	|
	|-RVA: 0x84D8300 Offset: 0x84D8300 VA: 0x84D8300
	|-Queue<uint>.Contains
	|
	|-RVA: 0x84D9080 Offset: 0x84D9080 VA: 0x84D9080
	|-Queue<ulong>.Contains
	|
	|-RVA: 0x84D9E38 Offset: 0x84D9E38 VA: 0x84D9E38
	|-Queue<Vector3>.Contains
	|
	|-RVA: 0x84DB1D4 Offset: 0x84DB1D4 VA: 0x84DB1D4
	|-Queue<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x84DC2A0 Offset: 0x84DC2A0 VA: 0x84DC2A0
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.Contains
	|
	|-RVA: 0x84DD0B0 Offset: 0x84DD0B0 VA: 0x84DD0B0
	|-Queue<MeteorEffectController.MeteorShowerTime>.Contains
	|
	|-RVA: 0x84DDF0C Offset: 0x84DDF0C VA: 0x84DDF0C
	|-Queue<UGCEditorManager.ExportPendingCallback>.Contains
	|
	|-RVA: 0x84DED28 Offset: 0x84DED28 VA: 0x84DED28
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.Contains
	|
	|-RVA: 0x84DFC28 Offset: 0x84DFC28 VA: 0x84DFC28
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.Contains
	|
	|-RVA: 0x84E0BF8 Offset: 0x84E0BF8 VA: 0x84E0BF8
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.Contains
	|
	|-RVA: 0x84E1A9C Offset: 0x84E1A9C VA: 0x84E1A9C
	|-Queue<UIHudOBCountController.LikeDisplayData>.Contains
	|
	|-RVA: 0x84E287C Offset: 0x84E287C VA: 0x84E287C
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Contains
	|
	|-RVA: 0x84E364C Offset: 0x84E364C VA: 0x84E364C
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.Contains
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CED80 Offset: 0x84CED80 VA: 0x84CED80
	|-Queue<KeyValuePair<int, object>>.ToArray
	|
	|-RVA: 0x84CFB00 Offset: 0x84CFB00 VA: 0x84CFB00
	|-Queue<KeyValuePair<int, ResourceID>>.ToArray
	|
	|-RVA: 0x84D08B0 Offset: 0x84D08B0 VA: 0x84D08B0
	|-Queue<KeyValuePair<IntPtr, int>>.ToArray
	|
	|-RVA: 0x84D16D4 Offset: 0x84D16D4 VA: 0x84D16D4
	|-Queue<KeyValuePair<ResourceID, object>>.ToArray
	|
	|-RVA: 0x84D2454 Offset: 0x84D2454 VA: 0x84D2454
	|-Queue<bool>.ToArray
	|
	|-RVA: 0x84D32A4 Offset: 0x84D32A4 VA: 0x84D32A4
	|-Queue<HMGPJFPFGNN>.ToArray
	|
	|-RVA: 0x84D4024 Offset: 0x84D4024 VA: 0x84D4024
	|-Queue<int>.ToArray
	|
	|-RVA: 0x84D4DA4 Offset: 0x84D4DA4 VA: 0x84D4DA4
	|-Queue<Int32Enum>.ToArray
	|
	|-RVA: 0x84D5B98 Offset: 0x84D5B98 VA: 0x84D5B98
	|-Queue<object>.ToArray
	|
	|-RVA: 0x84D6938 Offset: 0x84D6938 VA: 0x84D6938
	|-Queue<float>.ToArray
	|
	|-RVA: 0x84D76B8 Offset: 0x84D76B8 VA: 0x84D76B8
	|-Queue<ushort>.ToArray
	|
	|-RVA: 0x84D8438 Offset: 0x84D8438 VA: 0x84D8438
	|-Queue<uint>.ToArray
	|
	|-RVA: 0x84D91B8 Offset: 0x84D91B8 VA: 0x84D91B8
	|-Queue<ulong>.ToArray
	|
	|-RVA: 0x84D9F90 Offset: 0x84D9F90 VA: 0x84D9F90
	|-Queue<Vector3>.ToArray
	|
	|-RVA: 0x84DB594 Offset: 0x84DB594 VA: 0x84DB594
	|-Queue<__Il2CppFullySharedGenericType>.ToArray
	|
	|-RVA: 0x84DC400 Offset: 0x84DC400 VA: 0x84DC400
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.ToArray
	|
	|-RVA: 0x84DD250 Offset: 0x84DD250 VA: 0x84DD250
	|-Queue<MeteorEffectController.MeteorShowerTime>.ToArray
	|
	|-RVA: 0x84DE06C Offset: 0x84DE06C VA: 0x84DE06C
	|-Queue<UGCEditorManager.ExportPendingCallback>.ToArray
	|
	|-RVA: 0x84DEE88 Offset: 0x84DEE88 VA: 0x84DEE88
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.ToArray
	|
	|-RVA: 0x84DFDF8 Offset: 0x84DFDF8 VA: 0x84DFDF8
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.ToArray
	|
	|-RVA: 0x84E0DD8 Offset: 0x84E0DD8 VA: 0x84E0DD8
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.ToArray
	|
	|-RVA: 0x84E1BFC Offset: 0x84E1BFC VA: 0x84E1BFC
	|-Queue<UIHudOBCountController.LikeDisplayData>.ToArray
	|
	|-RVA: 0x84E29EC Offset: 0x84E29EC VA: 0x84E29EC
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.ToArray
	|
	|-RVA: 0x84E37AC Offset: 0x84E37AC VA: 0x84E37AC
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.ToArray
	*/

	// RVA: -1 Offset: -1
	private void SetCapacity(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEE74 Offset: 0x84CEE74 VA: 0x84CEE74
	|-Queue<KeyValuePair<int, object>>.SetCapacity
	|
	|-RVA: 0x84CFBF4 Offset: 0x84CFBF4 VA: 0x84CFBF4
	|-Queue<KeyValuePair<int, ResourceID>>.SetCapacity
	|
	|-RVA: 0x84D09A4 Offset: 0x84D09A4 VA: 0x84D09A4
	|-Queue<KeyValuePair<IntPtr, int>>.SetCapacity
	|
	|-RVA: 0x84D17C8 Offset: 0x84D17C8 VA: 0x84D17C8
	|-Queue<KeyValuePair<ResourceID, object>>.SetCapacity
	|
	|-RVA: 0x84D2548 Offset: 0x84D2548 VA: 0x84D2548
	|-Queue<bool>.SetCapacity
	|
	|-RVA: 0x84D3398 Offset: 0x84D3398 VA: 0x84D3398
	|-Queue<HMGPJFPFGNN>.SetCapacity
	|
	|-RVA: 0x84D4118 Offset: 0x84D4118 VA: 0x84D4118
	|-Queue<int>.SetCapacity
	|
	|-RVA: 0x84D4E98 Offset: 0x84D4E98 VA: 0x84D4E98
	|-Queue<Int32Enum>.SetCapacity
	|
	|-RVA: 0x84D5C8C Offset: 0x84D5C8C VA: 0x84D5C8C
	|-Queue<object>.SetCapacity
	|
	|-RVA: 0x84D6A2C Offset: 0x84D6A2C VA: 0x84D6A2C
	|-Queue<float>.SetCapacity
	|
	|-RVA: 0x84D77AC Offset: 0x84D77AC VA: 0x84D77AC
	|-Queue<ushort>.SetCapacity
	|
	|-RVA: 0x84D852C Offset: 0x84D852C VA: 0x84D852C
	|-Queue<uint>.SetCapacity
	|
	|-RVA: 0x84D92AC Offset: 0x84D92AC VA: 0x84D92AC
	|-Queue<ulong>.SetCapacity
	|
	|-RVA: 0x84DA084 Offset: 0x84DA084 VA: 0x84DA084
	|-Queue<Vector3>.SetCapacity
	|
	|-RVA: 0x84DB6D0 Offset: 0x84DB6D0 VA: 0x84DB6D0
	|-Queue<__Il2CppFullySharedGenericType>.SetCapacity
	|
	|-RVA: 0x84DC4F4 Offset: 0x84DC4F4 VA: 0x84DC4F4
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.SetCapacity
	|
	|-RVA: 0x84DD344 Offset: 0x84DD344 VA: 0x84DD344
	|-Queue<MeteorEffectController.MeteorShowerTime>.SetCapacity
	|
	|-RVA: 0x84DE160 Offset: 0x84DE160 VA: 0x84DE160
	|-Queue<UGCEditorManager.ExportPendingCallback>.SetCapacity
	|
	|-RVA: 0x84DEF7C Offset: 0x84DEF7C VA: 0x84DEF7C
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.SetCapacity
	|
	|-RVA: 0x84DFEEC Offset: 0x84DFEEC VA: 0x84DFEEC
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.SetCapacity
	|
	|-RVA: 0x84E0ECC Offset: 0x84E0ECC VA: 0x84E0ECC
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.SetCapacity
	|
	|-RVA: 0x84E1CF0 Offset: 0x84E1CF0 VA: 0x84E1CF0
	|-Queue<UIHudOBCountController.LikeDisplayData>.SetCapacity
	|
	|-RVA: 0x84E2AE0 Offset: 0x84E2AE0 VA: 0x84E2AE0
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.SetCapacity
	|
	|-RVA: 0x84E38A0 Offset: 0x84E38A0 VA: 0x84E38A0
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.SetCapacity
	*/

	// RVA: -1 Offset: -1
	private void MoveNext(ref int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEF94 Offset: 0x84CEF94 VA: 0x84CEF94
	|-Queue<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x84CFD14 Offset: 0x84CFD14 VA: 0x84CFD14
	|-Queue<KeyValuePair<int, ResourceID>>.MoveNext
	|
	|-RVA: 0x84D0AC4 Offset: 0x84D0AC4 VA: 0x84D0AC4
	|-Queue<KeyValuePair<IntPtr, int>>.MoveNext
	|
	|-RVA: 0x84D18E8 Offset: 0x84D18E8 VA: 0x84D18E8
	|-Queue<KeyValuePair<ResourceID, object>>.MoveNext
	|
	|-RVA: 0x84D2668 Offset: 0x84D2668 VA: 0x84D2668
	|-Queue<bool>.MoveNext
	|
	|-RVA: 0x84D34B8 Offset: 0x84D34B8 VA: 0x84D34B8
	|-Queue<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x84D4238 Offset: 0x84D4238 VA: 0x84D4238
	|-Queue<int>.MoveNext
	|
	|-RVA: 0x84D4FB8 Offset: 0x84D4FB8 VA: 0x84D4FB8
	|-Queue<Int32Enum>.MoveNext
	|
	|-RVA: 0x84D5DAC Offset: 0x84D5DAC VA: 0x84D5DAC
	|-Queue<object>.MoveNext
	|
	|-RVA: 0x84D6B4C Offset: 0x84D6B4C VA: 0x84D6B4C
	|-Queue<float>.MoveNext
	|
	|-RVA: 0x84D78CC Offset: 0x84D78CC VA: 0x84D78CC
	|-Queue<ushort>.MoveNext
	|
	|-RVA: 0x84D864C Offset: 0x84D864C VA: 0x84D864C
	|-Queue<uint>.MoveNext
	|
	|-RVA: 0x84D93CC Offset: 0x84D93CC VA: 0x84D93CC
	|-Queue<ulong>.MoveNext
	|
	|-RVA: 0x84DA1A4 Offset: 0x84DA1A4 VA: 0x84DA1A4
	|-Queue<Vector3>.MoveNext
	|
	|-RVA: 0x84DB7F0 Offset: 0x84DB7F0 VA: 0x84DB7F0
	|-Queue<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x84DC614 Offset: 0x84DC614 VA: 0x84DC614
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.MoveNext
	|
	|-RVA: 0x84DD464 Offset: 0x84DD464 VA: 0x84DD464
	|-Queue<MeteorEffectController.MeteorShowerTime>.MoveNext
	|
	|-RVA: 0x84DE280 Offset: 0x84DE280 VA: 0x84DE280
	|-Queue<UGCEditorManager.ExportPendingCallback>.MoveNext
	|
	|-RVA: 0x84DF09C Offset: 0x84DF09C VA: 0x84DF09C
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.MoveNext
	|
	|-RVA: 0x84E000C Offset: 0x84E000C VA: 0x84E000C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.MoveNext
	|
	|-RVA: 0x84E0FEC Offset: 0x84E0FEC VA: 0x84E0FEC
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.MoveNext
	|
	|-RVA: 0x84E1E10 Offset: 0x84E1E10 VA: 0x84E1E10
	|-Queue<UIHudOBCountController.LikeDisplayData>.MoveNext
	|
	|-RVA: 0x84E2C00 Offset: 0x84E2C00 VA: 0x84E2C00
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.MoveNext
	|
	|-RVA: 0x84E39C0 Offset: 0x84E39C0 VA: 0x84E39C0
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private void ThrowForEmptyQueue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84CEFC4 Offset: 0x84CEFC4 VA: 0x84CEFC4
	|-Queue<KeyValuePair<int, object>>.ThrowForEmptyQueue
	|
	|-RVA: 0x84CFD44 Offset: 0x84CFD44 VA: 0x84CFD44
	|-Queue<KeyValuePair<int, ResourceID>>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D0AF4 Offset: 0x84D0AF4 VA: 0x84D0AF4
	|-Queue<KeyValuePair<IntPtr, int>>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D1918 Offset: 0x84D1918 VA: 0x84D1918
	|-Queue<KeyValuePair<ResourceID, object>>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D2698 Offset: 0x84D2698 VA: 0x84D2698
	|-Queue<bool>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D34E8 Offset: 0x84D34E8 VA: 0x84D34E8
	|-Queue<HMGPJFPFGNN>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D4268 Offset: 0x84D4268 VA: 0x84D4268
	|-Queue<int>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D4FE8 Offset: 0x84D4FE8 VA: 0x84D4FE8
	|-Queue<Int32Enum>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D5DDC Offset: 0x84D5DDC VA: 0x84D5DDC
	|-Queue<object>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D6B7C Offset: 0x84D6B7C VA: 0x84D6B7C
	|-Queue<float>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D78FC Offset: 0x84D78FC VA: 0x84D78FC
	|-Queue<ushort>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D867C Offset: 0x84D867C VA: 0x84D867C
	|-Queue<uint>.ThrowForEmptyQueue
	|
	|-RVA: 0x84D93FC Offset: 0x84D93FC VA: 0x84D93FC
	|-Queue<ulong>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DA1D4 Offset: 0x84DA1D4 VA: 0x84DA1D4
	|-Queue<Vector3>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DB820 Offset: 0x84DB820 VA: 0x84DB820
	|-Queue<__Il2CppFullySharedGenericType>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DC644 Offset: 0x84DC644 VA: 0x84DC644
	|-Queue<LevelAirdrop.IFMCJJLPJIF>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DD494 Offset: 0x84DD494 VA: 0x84DD494
	|-Queue<MeteorEffectController.MeteorShowerTime>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DE2B0 Offset: 0x84DE2B0 VA: 0x84DE2B0
	|-Queue<UGCEditorManager.ExportPendingCallback>.ThrowForEmptyQueue
	|
	|-RVA: 0x84DF0CC Offset: 0x84DF0CC VA: 0x84DF0CC
	|-Queue<UGCReusableEntityPoolContext.AcquireRequest>.ThrowForEmptyQueue
	|
	|-RVA: 0x84E003C Offset: 0x84E003C VA: 0x84E003C
	|-Queue<UIFlashStoreNavigation.UICommonGuideData>.ThrowForEmptyQueue
	|
	|-RVA: 0x84E101C Offset: 0x84E101C VA: 0x84E101C
	|-Queue<UIHudNameEnemyController.DamageLabelRequest>.ThrowForEmptyQueue
	|
	|-RVA: 0x84E1E40 Offset: 0x84E1E40 VA: 0x84E1E40
	|-Queue<UIHudOBCountController.LikeDisplayData>.ThrowForEmptyQueue
	|
	|-RVA: 0x84E2C30 Offset: 0x84E2C30 VA: 0x84E2C30
	|-Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState>.ThrowForEmptyQueue
	|
	|-RVA: 0x84E39F0 Offset: 0x84E39F0 VA: 0x84E39F0
	|-Queue<EventLogger.EventFPS_RuntimeData.JankTime>.ThrowForEmptyQueue
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 41384
{

	// Fields
	private readonly Queue<T> _q; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private T _currentElement; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Queue<T> q) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4780 Offset: 0x7ED4780 VA: 0x7ED4780
	|-Queue.Enumerator<KeyValuePair<int, object>>..ctor
	|
	|-RVA: 0x7ED4C88 Offset: 0x7ED4C88 VA: 0x7ED4C88
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>..ctor
	|
	|-RVA: 0x7ED5998 Offset: 0x7ED5998 VA: 0x7ED5998
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>..ctor
	|
	|-RVA: 0x7ED84C4 Offset: 0x7ED84C4 VA: 0x7ED84C4
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>..ctor
	|
	|-RVA: 0x7EDF650 Offset: 0x7EDF650 VA: 0x7EDF650
	|-Queue.Enumerator<bool>..ctor
	|
	|-RVA: 0x7EE6138 Offset: 0x7EE6138 VA: 0x7EE6138
	|-Queue.Enumerator<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7EE7A38 Offset: 0x7EE7A38 VA: 0x7EE7A38
	|-Queue.Enumerator<int>..ctor
	|
	|-RVA: 0x7EE8E30 Offset: 0x7EE8E30 VA: 0x7EE8E30
	|-Queue.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0x7EEE278 Offset: 0x7EEE278 VA: 0x7EEE278
	|-Queue.Enumerator<object>..ctor
	|
	|-RVA: 0x7EF3B50 Offset: 0x7EF3B50 VA: 0x7EF3B50
	|-Queue.Enumerator<float>..ctor
	|
	|-RVA: 0x7EF66A8 Offset: 0x7EF66A8 VA: 0x7EF66A8
	|-Queue.Enumerator<ushort>..ctor
	|
	|-RVA: 0x7EF7AEC Offset: 0x7EF7AEC VA: 0x7EF7AEC
	|-Queue.Enumerator<uint>..ctor
	|
	|-RVA: 0x7EF8BDC Offset: 0x7EF8BDC VA: 0x7EF8BDC
	|-Queue.Enumerator<ulong>..ctor
	|
	|-RVA: 0x7EFB718 Offset: 0x7EFB718 VA: 0x7EFB718
	|-Queue.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7F041BC Offset: 0x7F041BC VA: 0x7F041BC
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7F0A9BC Offset: 0x7F0A9BC VA: 0x7F0A9BC
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>..ctor
	|
	|-RVA: 0x7F0B304 Offset: 0x7F0B304 VA: 0x7F0B304
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>..ctor
	|
	|-RVA: 0x7F0E5FC Offset: 0x7F0E5FC VA: 0x7F0E5FC
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>..ctor
	|
	|-RVA: 0x7F0EB00 Offset: 0x7F0EB00 VA: 0x7F0EB00
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>..ctor
	|
	|-RVA: 0x7F0F410 Offset: 0x7F0F410 VA: 0x7F0F410
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>..ctor
	|
	|-RVA: 0x7F0F984 Offset: 0x7F0F984 VA: 0x7F0F984
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>..ctor
	|
	|-RVA: 0x7F0FF04 Offset: 0x7F0FF04 VA: 0x7F0FF04
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>..ctor
	|
	|-RVA: 0x7F1040C Offset: 0x7F1040C VA: 0x7F1040C
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>..ctor
	|
	|-RVA: 0x7F119F4 Offset: 0x7F119F4 VA: 0x7F119F4
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4800 Offset: 0x7ED4800 VA: 0x7ED4800
	|-Queue.Enumerator<KeyValuePair<int, object>>.Dispose
	|
	|-RVA: 0x7ED4D08 Offset: 0x7ED4D08 VA: 0x7ED4D08
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.Dispose
	|
	|-RVA: 0x7ED5A18 Offset: 0x7ED5A18 VA: 0x7ED5A18
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.Dispose
	|
	|-RVA: 0x7ED8544 Offset: 0x7ED8544 VA: 0x7ED8544
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.Dispose
	|
	|-RVA: 0x7EDF6D0 Offset: 0x7EDF6D0 VA: 0x7EDF6D0
	|-Queue.Enumerator<bool>.Dispose
	|
	|-RVA: 0x7EE61C0 Offset: 0x7EE61C0 VA: 0x7EE61C0
	|-Queue.Enumerator<HMGPJFPFGNN>.Dispose
	|
	|-RVA: 0x7EE7AB8 Offset: 0x7EE7AB8 VA: 0x7EE7AB8
	|-Queue.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EE8EB0 Offset: 0x7EE8EB0 VA: 0x7EE8EB0
	|-Queue.Enumerator<Int32Enum>.Dispose
	|
	|-RVA: 0x7EEE2F8 Offset: 0x7EEE2F8 VA: 0x7EEE2F8
	|-Queue.Enumerator<object>.Dispose
	|
	|-RVA: 0x7EF3BD0 Offset: 0x7EF3BD0 VA: 0x7EF3BD0
	|-Queue.Enumerator<float>.Dispose
	|
	|-RVA: 0x7EF6728 Offset: 0x7EF6728 VA: 0x7EF6728
	|-Queue.Enumerator<ushort>.Dispose
	|
	|-RVA: 0x7EF7B6C Offset: 0x7EF7B6C VA: 0x7EF7B6C
	|-Queue.Enumerator<uint>.Dispose
	|
	|-RVA: 0x7EF8C5C Offset: 0x7EF8C5C VA: 0x7EF8C5C
	|-Queue.Enumerator<ulong>.Dispose
	|
	|-RVA: 0x7EFB7A0 Offset: 0x7EFB7A0 VA: 0x7EFB7A0
	|-Queue.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7F043D0 Offset: 0x7F043D0 VA: 0x7F043D0
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	|
	|-RVA: 0x7F0AA3C Offset: 0x7F0AA3C VA: 0x7F0AA3C
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.Dispose
	|
	|-RVA: 0x7F0B38C Offset: 0x7F0B38C VA: 0x7F0B38C
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.Dispose
	|
	|-RVA: 0x7F0E67C Offset: 0x7F0E67C VA: 0x7F0E67C
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.Dispose
	|
	|-RVA: 0x7F0EB80 Offset: 0x7F0EB80 VA: 0x7F0EB80
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.Dispose
	|
	|-RVA: 0x7F0F4A8 Offset: 0x7F0F4A8 VA: 0x7F0F4A8
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.Dispose
	|
	|-RVA: 0x7F0FA24 Offset: 0x7F0FA24 VA: 0x7F0FA24
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.Dispose
	|
	|-RVA: 0x7F0FF84 Offset: 0x7F0FF84 VA: 0x7F0FF84
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.Dispose
	|
	|-RVA: 0x7F10494 Offset: 0x7F10494 VA: 0x7F10494
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.Dispose
	|
	|-RVA: 0x7F11A74 Offset: 0x7F11A74 VA: 0x7F11A74
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4820 Offset: 0x7ED4820 VA: 0x7ED4820
	|-Queue.Enumerator<KeyValuePair<int, object>>.MoveNext
	|
	|-RVA: 0x7ED4D28 Offset: 0x7ED4D28 VA: 0x7ED4D28
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.MoveNext
	|
	|-RVA: 0x7ED5A38 Offset: 0x7ED5A38 VA: 0x7ED5A38
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.MoveNext
	|
	|-RVA: 0x7ED8564 Offset: 0x7ED8564 VA: 0x7ED8564
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.MoveNext
	|
	|-RVA: 0x7EDF6F0 Offset: 0x7EDF6F0 VA: 0x7EDF6F0
	|-Queue.Enumerator<bool>.MoveNext
	|
	|-RVA: 0x7EE61E8 Offset: 0x7EE61E8 VA: 0x7EE61E8
	|-Queue.Enumerator<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x7EE7AD8 Offset: 0x7EE7AD8 VA: 0x7EE7AD8
	|-Queue.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EE8ED0 Offset: 0x7EE8ED0 VA: 0x7EE8ED0
	|-Queue.Enumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0x7EEE318 Offset: 0x7EEE318 VA: 0x7EEE318
	|-Queue.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7EF3BF0 Offset: 0x7EF3BF0 VA: 0x7EF3BF0
	|-Queue.Enumerator<float>.MoveNext
	|
	|-RVA: 0x7EF6748 Offset: 0x7EF6748 VA: 0x7EF6748
	|-Queue.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0x7EF7B8C Offset: 0x7EF7B8C VA: 0x7EF7B8C
	|-Queue.Enumerator<uint>.MoveNext
	|
	|-RVA: 0x7EF8C7C Offset: 0x7EF8C7C VA: 0x7EF8C7C
	|-Queue.Enumerator<ulong>.MoveNext
	|
	|-RVA: 0x7EFB7C8 Offset: 0x7EFB7C8 VA: 0x7EFB7C8
	|-Queue.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7F0450C Offset: 0x7F0450C VA: 0x7F0450C
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x7F0AA5C Offset: 0x7F0AA5C VA: 0x7F0AA5C
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.MoveNext
	|
	|-RVA: 0x7F0B3B4 Offset: 0x7F0B3B4 VA: 0x7F0B3B4
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.MoveNext
	|
	|-RVA: 0x7F0E69C Offset: 0x7F0E69C VA: 0x7F0E69C
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.MoveNext
	|
	|-RVA: 0x7F0EBA0 Offset: 0x7F0EBA0 VA: 0x7F0EBA0
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.MoveNext
	|
	|-RVA: 0x7F0F4E0 Offset: 0x7F0F4E0 VA: 0x7F0F4E0
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.MoveNext
	|
	|-RVA: 0x7F0FA64 Offset: 0x7F0FA64 VA: 0x7F0FA64
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.MoveNext
	|
	|-RVA: 0x7F0FFA4 Offset: 0x7F0FFA4 VA: 0x7F0FFA4
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.MoveNext
	|
	|-RVA: 0x7F104BC Offset: 0x7F104BC VA: 0x7F104BC
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.MoveNext
	|
	|-RVA: 0x7F11A94 Offset: 0x7F11A94 VA: 0x7F11A94
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4930 Offset: 0x7ED4930 VA: 0x7ED4930
	|-Queue.Enumerator<KeyValuePair<int, object>>.get_Current
	|
	|-RVA: 0x7ED4E2C Offset: 0x7ED4E2C VA: 0x7ED4E2C
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.get_Current
	|
	|-RVA: 0x7ED5B3C Offset: 0x7ED5B3C VA: 0x7ED5B3C
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.get_Current
	|
	|-RVA: 0x7ED8674 Offset: 0x7ED8674 VA: 0x7ED8674
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.get_Current
	|
	|-RVA: 0x7EDF7F4 Offset: 0x7EDF7F4 VA: 0x7EDF7F4
	|-Queue.Enumerator<bool>.get_Current
	|
	|-RVA: 0x7EE62FC Offset: 0x7EE62FC VA: 0x7EE62FC
	|-Queue.Enumerator<HMGPJFPFGNN>.get_Current
	|
	|-RVA: 0x7EE7BDC Offset: 0x7EE7BDC VA: 0x7EE7BDC
	|-Queue.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EE8FD4 Offset: 0x7EE8FD4 VA: 0x7EE8FD4
	|-Queue.Enumerator<Int32Enum>.get_Current
	|
	|-RVA: 0x7EEE420 Offset: 0x7EEE420 VA: 0x7EEE420
	|-Queue.Enumerator<object>.get_Current
	|
	|-RVA: 0x7EF3CF4 Offset: 0x7EF3CF4 VA: 0x7EF3CF4
	|-Queue.Enumerator<float>.get_Current
	|
	|-RVA: 0x7EF684C Offset: 0x7EF684C VA: 0x7EF684C
	|-Queue.Enumerator<ushort>.get_Current
	|
	|-RVA: 0x7EF7C90 Offset: 0x7EF7C90 VA: 0x7EF7C90
	|-Queue.Enumerator<uint>.get_Current
	|
	|-RVA: 0x7EF8D80 Offset: 0x7EF8D80 VA: 0x7EF8D80
	|-Queue.Enumerator<ulong>.get_Current
	|
	|-RVA: 0x7EFB8DC Offset: 0x7EFB8DC VA: 0x7EFB8DC
	|-Queue.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7F04AC8 Offset: 0x7F04AC8 VA: 0x7F04AC8
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	|
	|-RVA: 0x7F0AB6C Offset: 0x7F0AB6C VA: 0x7F0AB6C
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.get_Current
	|
	|-RVA: 0x7F0B4C8 Offset: 0x7F0B4C8 VA: 0x7F0B4C8
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.get_Current
	|
	|-RVA: 0x7F0E7A8 Offset: 0x7F0E7A8 VA: 0x7F0E7A8
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.get_Current
	|
	|-RVA: 0x7F0ECAC Offset: 0x7F0ECAC VA: 0x7F0ECAC
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.get_Current
	|
	|-RVA: 0x7F0F60C Offset: 0x7F0F60C VA: 0x7F0F60C
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.get_Current
	|
	|-RVA: 0x7F0FB94 Offset: 0x7F0FB94 VA: 0x7F0FB94
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.get_Current
	|
	|-RVA: 0x7F100B4 Offset: 0x7F100B4 VA: 0x7F100B4
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.get_Current
	|
	|-RVA: 0x7F105C8 Offset: 0x7F105C8 VA: 0x7F105C8
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.get_Current
	|
	|-RVA: 0x7F11B98 Offset: 0x7F11B98 VA: 0x7F11B98
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.get_Current
	*/

	// RVA: -1 Offset: -1
	private void ThrowEnumerationNotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED49DC Offset: 0x7ED49DC VA: 0x7ED49DC
	|-Queue.Enumerator<KeyValuePair<int, object>>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7ED4ED4 Offset: 0x7ED4ED4 VA: 0x7ED4ED4
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7ED5BE8 Offset: 0x7ED5BE8 VA: 0x7ED5BE8
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7ED8720 Offset: 0x7ED8720 VA: 0x7ED8720
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EDF89C Offset: 0x7EDF89C VA: 0x7EDF89C
	|-Queue.Enumerator<bool>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EE63B0 Offset: 0x7EE63B0 VA: 0x7EE63B0
	|-Queue.Enumerator<HMGPJFPFGNN>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EE7C84 Offset: 0x7EE7C84 VA: 0x7EE7C84
	|-Queue.Enumerator<int>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EE907C Offset: 0x7EE907C VA: 0x7EE907C
	|-Queue.Enumerator<Int32Enum>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EEE4C8 Offset: 0x7EEE4C8 VA: 0x7EEE4C8
	|-Queue.Enumerator<object>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EF3D9C Offset: 0x7EF3D9C VA: 0x7EF3D9C
	|-Queue.Enumerator<float>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EF68F4 Offset: 0x7EF68F4 VA: 0x7EF68F4
	|-Queue.Enumerator<ushort>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EF7D38 Offset: 0x7EF7D38 VA: 0x7EF7D38
	|-Queue.Enumerator<uint>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EF8E28 Offset: 0x7EF8E28 VA: 0x7EF8E28
	|-Queue.Enumerator<ulong>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EFB988 Offset: 0x7EFB988 VA: 0x7EFB988
	|-Queue.Enumerator<Vector3>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F04CC4 Offset: 0x7F04CC4 VA: 0x7F04CC4
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0AC18 Offset: 0x7F0AC18 VA: 0x7F0AC18
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0B57C Offset: 0x7F0B57C VA: 0x7F0B57C
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0E854 Offset: 0x7F0E854 VA: 0x7F0E854
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0ED58 Offset: 0x7F0ED58 VA: 0x7F0ED58
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0F6C8 Offset: 0x7F0F6C8 VA: 0x7F0F6C8
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F0FC58 Offset: 0x7F0FC58 VA: 0x7F0FC58
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F10160 Offset: 0x7F10160 VA: 0x7F10160
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F10674 Offset: 0x7F10674 VA: 0x7F10674
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F11C40 Offset: 0x7F11C40 VA: 0x7F11C40
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.ThrowEnumerationNotStartedOrEnded
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4AA4 Offset: 0x7ED4AA4 VA: 0x7ED4AA4
	|-Queue.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED4F9C Offset: 0x7ED4F9C VA: 0x7ED4F9C
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED5CB0 Offset: 0x7ED5CB0 VA: 0x7ED5CB0
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7ED87E8 Offset: 0x7ED87E8 VA: 0x7ED87E8
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDF964 Offset: 0x7EDF964 VA: 0x7EDF964
	|-Queue.Enumerator<bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE6478 Offset: 0x7EE6478 VA: 0x7EE6478
	|-Queue.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE7D4C Offset: 0x7EE7D4C VA: 0x7EE7D4C
	|-Queue.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE9144 Offset: 0x7EE9144 VA: 0x7EE9144
	|-Queue.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEE590 Offset: 0x7EEE590 VA: 0x7EEE590
	|-Queue.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF3E64 Offset: 0x7EF3E64 VA: 0x7EF3E64
	|-Queue.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF69BC Offset: 0x7EF69BC VA: 0x7EF69BC
	|-Queue.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF7E00 Offset: 0x7EF7E00 VA: 0x7EF7E00
	|-Queue.Enumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF8EF0 Offset: 0x7EF8EF0 VA: 0x7EF8EF0
	|-Queue.Enumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFBA50 Offset: 0x7EFBA50 VA: 0x7EFBA50
	|-Queue.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F04D7C Offset: 0x7F04D7C VA: 0x7F04D7C
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0ACE0 Offset: 0x7F0ACE0 VA: 0x7F0ACE0
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0B644 Offset: 0x7F0B644 VA: 0x7F0B644
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0E91C Offset: 0x7F0E91C VA: 0x7F0E91C
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0EE20 Offset: 0x7F0EE20 VA: 0x7F0EE20
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0F790 Offset: 0x7F0F790 VA: 0x7F0F790
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0FD20 Offset: 0x7F0FD20 VA: 0x7F0FD20
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F10228 Offset: 0x7F10228 VA: 0x7F10228
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F1073C Offset: 0x7F1073C VA: 0x7F1073C
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F11D08 Offset: 0x7F11D08 VA: 0x7F11D08
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ED4B88 Offset: 0x7ED4B88 VA: 0x7ED4B88
	|-Queue.Enumerator<KeyValuePair<int, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED5060 Offset: 0x7ED5060 VA: 0x7ED5060
	|-Queue.Enumerator<KeyValuePair<int, ResourceID>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED5D94 Offset: 0x7ED5D94 VA: 0x7ED5D94
	|-Queue.Enumerator<KeyValuePair<IntPtr, int>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7ED88CC Offset: 0x7ED88CC VA: 0x7ED88CC
	|-Queue.Enumerator<KeyValuePair<ResourceID, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EDFA28 Offset: 0x7EDFA28 VA: 0x7EDFA28
	|-Queue.Enumerator<bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE6548 Offset: 0x7EE6548 VA: 0x7EE6548
	|-Queue.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE7E10 Offset: 0x7EE7E10 VA: 0x7EE7E10
	|-Queue.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE9208 Offset: 0x7EE9208 VA: 0x7EE9208
	|-Queue.Enumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEE660 Offset: 0x7EEE660 VA: 0x7EEE660
	|-Queue.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF3F28 Offset: 0x7EF3F28 VA: 0x7EF3F28
	|-Queue.Enumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF6A80 Offset: 0x7EF6A80 VA: 0x7EF6A80
	|-Queue.Enumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF7EC4 Offset: 0x7EF7EC4 VA: 0x7EF7EC4
	|-Queue.Enumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF8FB4 Offset: 0x7EF8FB4 VA: 0x7EF8FB4
	|-Queue.Enumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFBB14 Offset: 0x7EFBB14 VA: 0x7EFBB14
	|-Queue.Enumerator<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F04F08 Offset: 0x7F04F08 VA: 0x7F04F08
	|-Queue.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0ADC4 Offset: 0x7F0ADC4 VA: 0x7F0ADC4
	|-Queue.Enumerator<LevelAirdrop.IFMCJJLPJIF>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0B714 Offset: 0x7F0B714 VA: 0x7F0B714
	|-Queue.Enumerator<MeteorEffectController.MeteorShowerTime>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0EA00 Offset: 0x7F0EA00 VA: 0x7F0EA00
	|-Queue.Enumerator<UGCEditorManager.ExportPendingCallback>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0EF04 Offset: 0x7F0EF04 VA: 0x7F0EF04
	|-Queue.Enumerator<UGCReusableEntityPoolContext.AcquireRequest>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0F86C Offset: 0x7F0F86C VA: 0x7F0F86C
	|-Queue.Enumerator<UIFlashStoreNavigation.UICommonGuideData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F0FDE4 Offset: 0x7F0FDE4 VA: 0x7F0FDE4
	|-Queue.Enumerator<UIHudNameEnemyController.DamageLabelRequest>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F1030C Offset: 0x7F1030C VA: 0x7F1030C
	|-Queue.Enumerator<UIHudOBCountController.LikeDisplayData>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F10804 Offset: 0x7F10804 VA: 0x7F10804
	|-Queue.Enumerator<UIHudSkillShowPanelController.DetectiveScanReadBarState>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F11DEC Offset: 0x7F11DEC VA: 0x7F11DEC
	|-Queue.Enumerator<EventLogger.EventFPS_RuntimeData.JankTime>.System.Collections.IEnumerator.Reset
	*/
}
