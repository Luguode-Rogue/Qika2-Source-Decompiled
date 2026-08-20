using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000085 RID: 133
	public static class Screen
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x0000D84F File Offset: 0x0000BA4F
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x0000D856 File Offset: 0x0000BA56
		public static float RealScreenResolutionWidth { get; private set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0000D85E File Offset: 0x0000BA5E
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x0000D865 File Offset: 0x0000BA65
		public static float RealScreenResolutionHeight { get; private set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0000D86D File Offset: 0x0000BA6D
		public static Vec2 RealScreenResolution
		{
			get
			{
				return new Vec2(Screen.RealScreenResolutionWidth, Screen.RealScreenResolutionHeight);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0000D87E File Offset: 0x0000BA7E
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0000D885 File Offset: 0x0000BA85
		public static float AspectRatio { get; private set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0000D88D File Offset: 0x0000BA8D
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0000D894 File Offset: 0x0000BA94
		public static Vec2 DesktopResolution { get; private set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0000D89C File Offset: 0x0000BA9C
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0000D8A3 File Offset: 0x0000BAA3
		public static Vec2 ScreenScale { get; private set; }

		// Token: 0x06000C2D RID: 3117 RVA: 0x0000D8AC File Offset: 0x0000BAAC
		internal static void Update()
		{
			Screen.RealScreenResolutionWidth = EngineApplicationInterface.IScreen.GetRealScreenResolutionWidth();
			Screen.RealScreenResolutionHeight = EngineApplicationInterface.IScreen.GetRealScreenResolutionHeight();
			Screen.AspectRatio = EngineApplicationInterface.IScreen.GetAspectRatio();
			Screen.DesktopResolution = new Vec2(EngineApplicationInterface.IScreen.GetDesktopWidth(), EngineApplicationInterface.IScreen.GetDesktopHeight());
			Screen.ScreenScale = new Vec2(Screen.RealScreenResolutionWidth / Screen.DesktopResolution.x, Screen.RealScreenResolutionHeight / Screen.DesktopResolution.y);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0000D92E File Offset: 0x0000BB2E
		public static bool GetMouseVisible()
		{
			return EngineApplicationInterface.IScreen.GetMouseVisible();
		}
	}
}
