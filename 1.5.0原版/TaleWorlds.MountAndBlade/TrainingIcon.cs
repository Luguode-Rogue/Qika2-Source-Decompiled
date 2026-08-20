using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200036C RID: 876
	public class TrainingIcon : UsableMachine
	{
		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x000CE45B File Offset: 0x000CC65B
		// (set) Token: 0x06003278 RID: 12920 RVA: 0x000CE463 File Offset: 0x000CC663
		public bool Focused { get; private set; }

		// Token: 0x06003279 RID: 12921 RVA: 0x000CE46C File Offset: 0x000CC66C
		protected internal override void OnInit()
		{
			base.OnInit();
			this._markerBeam = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("highlight_beam"));
			this._weaponIcons = (from x in TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity).GetChildren()
			where !x.GetScriptComponents().Any<ScriptComponentBehavior>() && x != this._markerBeam
			select x).ToList<GameEntity>();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x000CE4D5 File Offset: 0x000CC6D5
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x000CE4E0 File Offset: 0x000CC6E0
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._markerBeam != null)
			{
				if (MathF.Abs(this._markerAlpha - this._targetMarkerAlpha) > dt * 110f)
				{
					this._markerAlpha += dt * 110f * (float)MathF.Sign(this._targetMarkerAlpha - this._markerAlpha);
					this._markerBeam.GetChild(0).GetFirstMesh().SetVectorArgument(this._markerAlpha, 1f, 0.49f, 11.65f);
				}
				else
				{
					this._markerAlpha = this._targetMarkerAlpha;
					if (this._targetMarkerAlpha == 0f)
					{
						GameEntity markerBeam = this._markerBeam;
						if (markerBeam != null)
						{
							markerBeam.SetVisibilityExcludeParents(false);
						}
					}
				}
			}
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				if (standingPoint.HasUser)
				{
					Agent userAgent = standingPoint.UserAgent;
					ActionIndexCache currentAction = userAgent.GetCurrentAction(0);
					ActionIndexCache currentAction2 = userAgent.GetCurrentAction(1);
					if (!(currentAction2 == ActionIndexCache.act_none) || (!(currentAction == ActionIndexCache.act_pickup_middle_begin) && !(currentAction == ActionIndexCache.act_pickup_middle_begin_left_stance)))
					{
						if (currentAction2 == ActionIndexCache.act_none && (currentAction == ActionIndexCache.act_pickup_middle_end || currentAction == ActionIndexCache.act_pickup_middle_end_left_stance))
						{
							this._activated = true;
							userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						else
						{
							if (!(currentAction2 != ActionIndexCache.act_none))
							{
								Agent agent = userAgent;
								int channelNo = 0;
								ActionIndexCache actionIndexCache = userAgent.GetIsLeftStance() ? ActionIndexCache.act_pickup_middle_begin_left_stance : ActionIndexCache.act_pickup_middle_begin;
								if (agent.SetActionChannel(channelNo, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
								{
									continue;
								}
							}
							userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
				}
			}
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x000CE6D8 File Offset: 0x000CC8D8
		public void SetMarked(bool highlight)
		{
			if (!highlight)
			{
				this._targetMarkerAlpha = 0f;
				return;
			}
			this._targetMarkerAlpha = 75f;
			this._markerBeam.GetChild(0).GetFirstMesh().SetVectorArgument(this._markerAlpha, 1f, 0.49f, 11.65f);
			GameEntity markerBeam = this._markerBeam;
			if (markerBeam == null)
			{
				return;
			}
			markerBeam.SetVisibilityExcludeParents(true);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000CE73B File Offset: 0x000CC93B
		public bool GetIsActivated()
		{
			bool activated = this._activated;
			this._activated = false;
			return activated;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x000CE74A File Offset: 0x000CC94A
		public string GetTrainingSubTypeTag()
		{
			return this._trainingSubTypeTag;
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x000CE754 File Offset: 0x000CC954
		public void DisableIcon()
		{
			foreach (GameEntity gameEntity in this._weaponIcons)
			{
				gameEntity.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000CE7A8 File Offset: 0x000CC9A8
		public void EnableIcon()
		{
			foreach (GameEntity gameEntity in this._weaponIcons)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x000CE7FC File Offset: 0x000CC9FC
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			TextObject textObject = new TextObject("{=!}{TRAINING_TYPE}", null);
			textObject.SetTextVariable("TRAINING_TYPE", GameTexts.FindText("str_tutorial_" + this._descriptionTextOfIcon, null));
			return textObject;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000CE82B File Offset: 0x000CCA2B
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject = null)
		{
			TextObject textObject = new TextObject("{=wY1qP2qj}{KEY} Select", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x000CE85A File Offset: 0x000CCA5A
		public override void OnFocusGain(Agent userAgent)
		{
			base.OnFocusGain(userAgent);
			this.Focused = true;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000CE86A File Offset: 0x000CCA6A
		public override void OnFocusLose(Agent userAgent)
		{
			base.OnFocusLose(userAgent);
			this.Focused = false;
		}

		// Token: 0x04001560 RID: 5472
		private const string HighlightBeamTag = "highlight_beam";

		// Token: 0x04001561 RID: 5473
		private const float MarkerAlphaChangeAmount = 110f;

		// Token: 0x04001563 RID: 5475
		private bool _activated;

		// Token: 0x04001564 RID: 5476
		private float _markerAlpha;

		// Token: 0x04001565 RID: 5477
		private float _targetMarkerAlpha;

		// Token: 0x04001566 RID: 5478
		private List<GameEntity> _weaponIcons = new List<GameEntity>();

		// Token: 0x04001567 RID: 5479
		private GameEntity _markerBeam;

		// Token: 0x04001568 RID: 5480
		[EditableScriptComponentVariable(true, "")]
		private string _descriptionTextOfIcon = "";

		// Token: 0x04001569 RID: 5481
		[EditableScriptComponentVariable(true, "")]
		private string _trainingSubTypeTag = "";
	}
}
