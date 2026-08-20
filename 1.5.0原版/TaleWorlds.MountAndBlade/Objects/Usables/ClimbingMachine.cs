using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AB RID: 939
	public class ClimbingMachine : UsableMachine
	{
		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003595 RID: 13717 RVA: 0x000DCB64 File Offset: 0x000DAD64
		public override float SinkingReferenceOffset
		{
			get
			{
				return base.GameEntity.GetGlobalScale().z * -1.5f;
			}
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x000DCB8A File Offset: 0x000DAD8A
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x000DCBB9 File Offset: 0x000DADB9
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=mUIew6a6}Climbing Net", null);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x000DCBC8 File Offset: 0x000DADC8
		protected internal override void OnInit()
		{
			base.OnInit();
			this._climbingLoop = ActionIndexCache.Create("act_climb_net");
			this._climbingEnd = ActionIndexCache.Create("act_climb_net_ending");
			this._climbingEndContinue = ActionIndexCache.Create("act_climb_net_ending_continue");
			this._climbEndingPoint = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("climb_end"));
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.AutoEquipWeaponsOnUseStopped = true;
				this._standingPointUsageDurations.Add(0f);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x000DCC8C File Offset: 0x000DAE8C
		private void OnUseAction(Agent userAgent)
		{
			userAgent.SetForceAttachedEntity(base.GameEntity);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x000DCC9A File Offset: 0x000DAE9A
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x000DCCA0 File Offset: 0x000DAEA0
		public override void OnDeploymentFinished()
		{
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.AddComponent(new ResetGravityExclusionAndEntityAttachmentOnStopUsageComponent(new Action<Agent>(this.OnUseAction)));
				standingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
				standingPoint.SetAreUserPositionsUpdatedInTheMachineTick(true);
			}
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x000DCD1C File Offset: 0x000DAF1C
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			bool isDeactivated = false;
			for (int i = 0; i < base.StandingPoints.Count; i++)
			{
				StandingPoint standingPoint = base.StandingPoints[i];
				float num = this._standingPointUsageDurations[i];
				if (standingPoint.HasUser)
				{
					Agent userAgent = standingPoint.UserAgent;
					ActionIndexCache currentAction = userAgent.GetCurrentAction(0);
					num += dt;
					if (currentAction == this._climbingLoop || currentAction == this._climbingEnd)
					{
						MatrixFrame globalFrame = standingPoint.GameEntity.GetGlobalFrame();
						Vec3 vec = globalFrame.origin + globalFrame.rotation.u.NormalizedCopy() * num * 1.4f;
						Vec2 asVec;
						if (currentAction == this._climbingEnd)
						{
							Vec3 v = vec;
							asVec = globalFrame.rotation.f.AsVec2;
							vec = v + new Vec3(asVec.Normalized() * (Math.Min(userAgent.GetCurrentActionProgress(0) * 1f, 1f) * 0.3f), 0f, -1f);
						}
						userAgent.SetTargetZ(vec.z);
						Agent agent = userAgent;
						asVec = vec.AsVec2;
						Vec3 vec2 = globalFrame.rotation.f.NormalizedCopy();
						agent.SetTargetPositionAndDirection(asVec, vec2);
						Vec3 v2 = globalFrame.rotation.u.NormalizedCopy();
						userAgent.SetTargetUp(v2);
						float num2 = Vec3.DotProduct(v2, this._climbEndingPoint.GlobalPosition - vec);
						if (currentAction == this._climbingLoop && num2 < 1.8f && !userAgent.SetActionChannel(0, this._climbingEnd, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
						{
							userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							num = 0f;
						}
						else if (num2 > Vec3.DotProduct(v2, this._climbEndingPoint.GlobalPosition - globalFrame.origin) - 1.5f)
						{
							isDeactivated = true;
						}
					}
					else if (currentAction == this._climbingEndContinue)
					{
						userAgent.ClearTargetFrame();
						userAgent.SetTargetZ(this._climbEndingPoint.GlobalPosition.z);
						userAgent.SetTargetUp(Vec3.Zero);
						if (userAgent.GetCurrentActionProgress(0) > 0.95f)
						{
							userAgent.SetExcludedFromGravity(false, true);
							userAgent.StopUsingGameObject(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							num = 0f;
						}
					}
					else if (userAgent.SetActionChannel(0, this._climbingLoop, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
					{
						userAgent.SetExcludedFromGravity(true, false);
						isDeactivated = true;
					}
					else
					{
						userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						num = 0f;
					}
				}
				else
				{
					num = 0f;
				}
				this._standingPointUsageDurations[i] = num;
			}
			foreach (StandingPoint standingPoint2 in base.StandingPoints)
			{
				if (!standingPoint2.HasUser)
				{
					standingPoint2.IsDeactivated = isDeactivated;
					isDeactivated = true;
				}
			}
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x000DD068 File Offset: 0x000DB268
		public override void OnMissionEnded()
		{
		}

		// Token: 0x040016BB RID: 5819
		private const float ClimbingEndDisplacement = 0.3f;

		// Token: 0x040016BC RID: 5820
		private const float ClimbingSpeed = 1.4f;

		// Token: 0x040016BD RID: 5821
		private const float EndingAnimationTriggerDifference = 1.8f;

		// Token: 0x040016BE RID: 5822
		private const string ClimbingLoopActionName = "act_climb_net";

		// Token: 0x040016BF RID: 5823
		private const string ClimbingEndActionName = "act_climb_net_ending";

		// Token: 0x040016C0 RID: 5824
		private const string ClimbingEndContinueActionName = "act_climb_net_ending_continue";

		// Token: 0x040016C1 RID: 5825
		private ActionIndexCache _climbingLoop;

		// Token: 0x040016C2 RID: 5826
		private ActionIndexCache _climbingEnd;

		// Token: 0x040016C3 RID: 5827
		private ActionIndexCache _climbingEndContinue;

		// Token: 0x040016C4 RID: 5828
		private GameEntity _climbEndingPoint;

		// Token: 0x040016C5 RID: 5829
		private List<float> _standingPointUsageDurations = new List<float>();
	}
}
