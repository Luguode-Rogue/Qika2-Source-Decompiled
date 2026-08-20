using System;
using NavalDLC.Storyline.MissionControllers;
using SandBox.AI;
using SandBox.Objects.AnimationPoints;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.Objects
{
	// Token: 0x02000044 RID: 68
	public class BurnShipObject : UsableMachine
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00021C2E File Offset: 0x0001FE2E
		public bool HasUser
		{
			get
			{
				return this._machineUsePoint.HasUser;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00021C3B File Offset: 0x0001FE3B
		public override bool IsDeactivated
		{
			get
			{
				return this._used;
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00021C44 File Offset: 0x0001FE44
		protected override void OnInit()
		{
			base.OnInit();
			this._controller = Mission.Current.GetMissionBehavior<BlockedEstuaryMissionController>();
			this._machineUsePoint = (DynamicObjectAnimationPoint)base.PilotStandingPoint;
			this._machineUsePoint.IsDeactivated = false;
			this._machineUsePoint.IsDisabledForPlayers = true;
			this._machineUsePoint.LockUserFrames = false;
			this._machineUsePoint.LockUserPositions = false;
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00021CB4 File Offset: 0x0001FEB4
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._hasUserCached != this.HasUser)
			{
				this._timer = 0f;
				this._hasUserCached = this.HasUser;
			}
			if (this._used)
			{
				return;
			}
			if (this._machineUsePoint.HasUser && !this._stateSet)
			{
				ActionIndexCache actionIndexCache = ActionIndexCache.Create(this._machineUsePoint.LoopStartAction);
				this._machineUsePoint.UserAgent.SetActionChannel(0, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
				this._stateSet = true;
			}
			if (this._machineUsePoint.HasUser)
			{
				this._timer += dt;
			}
			if (this._stateSet && this._machineUsePoint.HasUser && this._timer > this.UseTime)
			{
				this.OnUse();
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00021D9F File Offset: 0x0001FF9F
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=eAnAZNib}Barrel of oil", null);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00021DAC File Offset: 0x0001FFAC
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00021DB6 File Offset: 0x0001FFB6
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = GameTexts.FindText("str_key_action", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00021DE5 File Offset: 0x0001FFE5
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new UsablePlaceAI(this);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00021DED File Offset: 0x0001FFED
		private void OnUse()
		{
			this._machineUsePoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			base.SetDisabled(true);
			this._used = true;
			this._controller.OnBurningMachineUsed(this);
		}

		// Token: 0x04000295 RID: 661
		public float UseTime = 5f;

		// Token: 0x04000296 RID: 662
		private DynamicObjectAnimationPoint _machineUsePoint;

		// Token: 0x04000297 RID: 663
		private BlockedEstuaryMissionController _controller;

		// Token: 0x04000298 RID: 664
		private bool _hasUserCached;

		// Token: 0x04000299 RID: 665
		private bool _stateSet;

		// Token: 0x0400029A RID: 666
		private bool _used;

		// Token: 0x0400029B RID: 667
		private float _timer;
	}
}
