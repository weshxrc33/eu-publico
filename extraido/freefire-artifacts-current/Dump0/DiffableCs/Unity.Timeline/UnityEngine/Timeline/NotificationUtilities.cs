// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal static class NotificationUtilities // TypeDefIndex: 43685
{

	// Methods

	// RVA: 0x8D02890 Offset: 0x8D02890 VA: 0x8D02890
	public static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, PlayableDirector director) { }

	// RVA: 0x8D031A8 Offset: 0x8D031A8 VA: 0x8D031A8
	public static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, TimelineAsset timelineAsset) { }

	// RVA: 0x8D0289C Offset: 0x8D0289C VA: 0x8D0289C
	private static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, IPlayableAsset asset, PlayableDirector director) { }

	// RVA: 0x8D031B0 Offset: 0x8D031B0 VA: 0x8D031B0
	public static bool TrackTypeSupportsNotifications(Type type) { }
}
