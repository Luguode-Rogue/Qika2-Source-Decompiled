using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B0 RID: 176
	public class AgentBindsMachine : UsableMachine
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x00069BC5 File Offset: 0x00067DC5
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x00069BCD File Offset: 0x00067DCD
		public ShipOarMachine ShipOarMachine { get; private set; }

		// Token: 0x06000D67 RID: 3431 RVA: 0x00069BD6 File Offset: 0x00067DD6
		public void SetOarMachine(ShipOarMachine shipOarMachine)
		{
			this.ShipOarMachine = shipOarMachine;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00069BDF File Offset: 0x00067DDF
		public bool HasCaptive
		{
			get
			{
				return this.ShipOarMachine.PilotStandingPoint.HasUser;
			}
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00069BF1 File Offset: 0x00067DF1
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
			base.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00069C1B File Offset: 0x00067E1B
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00069C20 File Offset: 0x00067E20
		protected override void OnTick(float dt)
		{
			ShipOarMachine shipOarMachine = this.ShipOarMachine;
			Agent agent = (shipOarMachine != null) ? shipOarMachine.PilotAgent : null;
			base.PilotStandingPoint.SetIsDeactivatedSynched(agent == null);
			if (base.PilotAgent != null)
			{
				if (base.PilotAgent.SetActionChannel(0, this._breakChainsShortAction, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true))
				{
					if (base.PilotAgent.GetCurrentActionProgress(0) > 0.99f)
					{
						base.PilotAgent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						if (agent != null)
						{
							agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							agent.ClearHandInverseKinematics();
							return;
						}
					}
				}
				else
				{
					base.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					agent.MakeVoice(SkinVoiceManager.VoiceType.MpThanks, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				}
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00069D13 File Offset: 0x00067F13
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00069D42 File Offset: 0x00067F42
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=ut9C8hA9}Chains", null);
		}

		// Token: 0x04000847 RID: 2119
		private readonly ActionIndexCache _breakChainsShortAction = ActionIndexCache.Create("act_cutscene_break_chains_short");
	}
}
