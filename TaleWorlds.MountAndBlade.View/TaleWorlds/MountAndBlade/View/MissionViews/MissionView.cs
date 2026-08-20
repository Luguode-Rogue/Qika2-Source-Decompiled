using System;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View.Screens;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000080 RID: 128
	public abstract class MissionView : MissionBehavior
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00024963 File Offset: 0x00022B63
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0002496B File Offset: 0x00022B6B
		public MissionScreen MissionScreen { get; internal set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00024974 File Offset: 0x00022B74
		public IInputContext Input
		{
			get
			{
				return this.MissionScreen.SceneLayer.Input;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00024986 File Offset: 0x00022B86
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0002498E File Offset: 0x00022B8E
		private protected bool IsViewSuspended { protected get; private set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00024997 File Offset: 0x00022B97
		public override MissionBehaviorType BehaviorType
		{
			get
			{
				return MissionBehaviorType.Other;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0002499A File Offset: 0x00022B9A
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x000249A2 File Offset: 0x00022BA2
		public bool IsFinalized { get; internal set; }

		// Token: 0x060004D2 RID: 1234 RVA: 0x000249AB File Offset: 0x00022BAB
		public virtual void OnMissionScreenTick(float dt)
		{
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000249AD File Offset: 0x00022BAD
		public virtual bool OnEscape()
		{
			return false;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000249B0 File Offset: 0x00022BB0
		public virtual bool IsOpeningEscapeMenuOnFocusChangeAllowed()
		{
			return true;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000249B3 File Offset: 0x00022BB3
		public virtual bool IsPhotoModeAllowed()
		{
			return true;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000249B6 File Offset: 0x00022BB6
		public virtual void OnFocusChangeOnGameWindow(bool focusGained)
		{
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000249B8 File Offset: 0x00022BB8
		public virtual void OnSceneRenderingStarted()
		{
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000249BA File Offset: 0x00022BBA
		public virtual void OnMissionScreenInitialize()
		{
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000249BC File Offset: 0x00022BBC
		public virtual void OnMissionScreenFinalize()
		{
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000249BE File Offset: 0x00022BBE
		public virtual void OnMissionScreenActivate()
		{
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000249C0 File Offset: 0x00022BC0
		public virtual void OnMissionScreenDeactivate()
		{
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000249C2 File Offset: 0x00022BC2
		public virtual bool UpdateOverridenCamera(float dt)
		{
			return false;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000249C5 File Offset: 0x00022BC5
		public virtual bool IsReady()
		{
			return true;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000249C8 File Offset: 0x00022BC8
		public virtual void OnPhotoModeActivated()
		{
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000249CA File Offset: 0x00022BCA
		public virtual void OnPhotoModeDeactivated()
		{
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000249CC File Offset: 0x00022BCC
		public virtual void OnConversationBegin()
		{
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000249CE File Offset: 0x00022BCE
		public virtual void OnConversationEnd()
		{
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000249D0 File Offset: 0x00022BD0
		protected virtual void OnSuspendView()
		{
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000249D2 File Offset: 0x00022BD2
		protected virtual void OnResumeView()
		{
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000249D4 File Offset: 0x00022BD4
		public virtual void OnDeploymentPlanMade(Team team, bool isFirstPlan)
		{
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000249D6 File Offset: 0x00022BD6
		public void SuspendView()
		{
			this.OnSuspendView();
			this.IsViewSuspended = true;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000249E5 File Offset: 0x00022BE5
		public void ResumeView()
		{
			this.OnResumeView();
			this.IsViewSuspended = false;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000249F4 File Offset: 0x00022BF4
		public sealed override void OnEndMissionInternal()
		{
			this.OnEndMission();
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000249FC File Offset: 0x00022BFC
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
		}

		// Token: 0x040002C1 RID: 705
		public int ViewOrderPriority;
	}
}
