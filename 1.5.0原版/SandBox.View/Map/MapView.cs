using System;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SandBox.View.Map
{
	// Token: 0x0200005D RID: 93
	public abstract class MapView : SandboxView
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0001CAD5 File Offset: 0x0001ACD5
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0001CADD File Offset: 0x0001ACDD
		public MapScreen MapScreen { get; internal set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0001CAE6 File Offset: 0x0001ACE6
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0001CAEE File Offset: 0x0001ACEE
		public MapState MapState { get; internal set; }

		// Token: 0x06000388 RID: 904 RVA: 0x0001CAF7 File Offset: 0x0001ACF7
		protected internal virtual void CreateLayout()
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001CAF9 File Offset: 0x0001ACF9
		protected internal virtual void OnResume()
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001CAFB File Offset: 0x0001ACFB
		protected internal virtual void OnHourlyTick()
		{
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001CAFD File Offset: 0x0001ACFD
		protected internal virtual void OnStartWait(string waitMenuId)
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001CAFF File Offset: 0x0001ACFF
		protected internal virtual void OnMainPartyEncounter()
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001CB01 File Offset: 0x0001AD01
		protected internal virtual void OnDispersePlayerLeadedArmy()
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001CB03 File Offset: 0x0001AD03
		protected internal virtual void OnArmyLeft()
		{
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001CB05 File Offset: 0x0001AD05
		protected internal virtual bool IsEscaped()
		{
			return false;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001CB08 File Offset: 0x0001AD08
		protected internal virtual bool IsOpeningEscapeMenuOnFocusChangeAllowed()
		{
			return true;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001CB0B File Offset: 0x0001AD0B
		protected internal virtual void OnOverlayCreated()
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001CB0D File Offset: 0x0001AD0D
		protected internal virtual void OnOverlayClosed()
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001CB0F File Offset: 0x0001AD0F
		protected internal virtual void OnMenuModeTick(float dt)
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001CB11 File Offset: 0x0001AD11
		protected internal virtual void OnMapScreenUpdate(float dt)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001CB13 File Offset: 0x0001AD13
		protected internal virtual void OnIdleTick(float dt)
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001CB15 File Offset: 0x0001AD15
		protected internal virtual void OnMapTerrainClick()
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001CB17 File Offset: 0x0001AD17
		protected internal virtual void OnSiegeEngineClick(MatrixFrame siegeEngineFrame)
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001CB19 File Offset: 0x0001AD19
		protected internal virtual void OnMapConversationStart()
		{
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001CB1B File Offset: 0x0001AD1B
		protected internal virtual void OnMapConversationOver()
		{
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001CB1D File Offset: 0x0001AD1D
		protected internal virtual TutorialContexts GetTutorialContext()
		{
			return TutorialContexts.MapWindow;
		}

		// Token: 0x040001D8 RID: 472
		protected const float ContextAlphaModifier = 8.5f;
	}
}
