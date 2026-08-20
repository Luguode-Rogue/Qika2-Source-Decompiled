using System;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200032A RID: 810
	public class Bird : MissionObject
	{
		// Token: 0x06002E23 RID: 11811 RVA: 0x000B260B File Offset: 0x000B080B
		private Bird.State ComputeInitialState()
		{
			if (this.CanFly && !this._canLand)
			{
				return Bird.State.Airborne;
			}
			return Bird.State.Perched;
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x000B2620 File Offset: 0x000B0820
		protected internal override void OnInit()
		{
			base.OnInit();
			base.GameEntity.SetAnimationSoundActivation(true);
			base.GameEntity.Skeleton.SetAnimationAtChannel(this._idleAnimation, 0, 1f, -1f, 0f);
			base.GameEntity.Skeleton.SetAnimationParameterAtChannel(0, MBRandom.RandomFloat * 0.5f);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x000B2698 File Offset: 0x000B0898
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			base.GameEntity.Skeleton.SetAnimationAtChannel(this._idleAnimation, 0, 1f, -1f, 0f);
			base.GameEntity.Skeleton.SetAnimationParameterAtChannel(0, 0f);
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x000B26ED File Offset: 0x000B08ED
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000B26F7 File Offset: 0x000B08F7
		private void SetState(Bird.State newState)
		{
			this._state = newState;
			this.OnStateChanged();
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000B2708 File Offset: 0x000B0908
		private void OnStateChanged()
		{
			switch (this._state)
			{
			case Bird.State.TakingOff:
				base.GameEntity.Skeleton.SetAnimationAtChannel(this._takingOffAnimation, 0, 1f, -1f, 0f);
				this._timer.Reset();
				return;
			case Bird.State.Airborne:
				base.GameEntity.Skeleton.SetAnimationAtChannel(this._flyCycleAnimation, 0, 1f, -1f, 0f);
				this._timer.Set(-MBRandom.RandomFloatRanged(5f, 15f));
				this.ApplyAnimationDisplacement();
				return;
			case Bird.State.Landing:
				base.GameEntity.Skeleton.SetAnimationAtChannel(this._landingAnimation, 0, 1f, -1f, 0f);
				this._timer.Reset();
				this.ApplyAnimationDisplacement();
				return;
			case Bird.State.Perched:
				base.GameEntity.Skeleton.SetAnimationAtChannel(this._idleAnimation, 0, 1f, -1f, 0f);
				base.GameEntity.Skeleton.SetAnimationParameterAtChannel(0, MBRandom.RandomFloat * 0.5f);
				this._timer.Set(-MBRandom.RandomFloatRanged(5f, 18f));
				return;
			default:
				Debug.FailedAssert("Unknown state please handle!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Bird.cs", "OnStateChanged", 132);
				return;
			}
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000B286F File Offset: 0x000B0A6F
		protected internal override void OnEditorTick(float dt)
		{
			if (this._timer == null)
			{
				this._timer = new BasicTimer();
				this.SetState(this.ComputeInitialState());
			}
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000B2890 File Offset: 0x000B0A90
		protected internal override void OnTick(float dt)
		{
			if (this._timer == null)
			{
				this._timer = new BasicTimer();
				this.SetState(this.ComputeInitialState());
			}
			switch (this._state)
			{
			case Bird.State.TakingOff:
				if (base.GameEntity.Skeleton.GetAnimationParameterAtChannel(0) > 0.99f)
				{
					this.SetState(Bird.State.Airborne);
					return;
				}
				break;
			case Bird.State.Airborne:
				if (this._timer.ElapsedTime <= 0f)
				{
					this.ApplyFlyingMovement(dt);
					return;
				}
				if (this._canLand)
				{
					this.SetState(Bird.State.Landing);
					return;
				}
				base.GameEntity.SetVisibilityExcludeParents(false);
				return;
			case Bird.State.Landing:
				if (base.GameEntity.Skeleton.GetAnimationParameterAtChannel(0) > 0.99f)
				{
					this.SetState(Bird.State.Perched);
					return;
				}
				break;
			case Bird.State.Perched:
				if (this.CanFly && this._timer.ElapsedTime > 0f && base.GameEntity.Skeleton.GetAnimationParameterAtChannel(0) > 0.99f)
				{
					this.SetState(Bird.State.TakingOff);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000B299C File Offset: 0x000B0B9C
		private void ApplyFlyingMovement(float dt)
		{
			float f = this._flyingSpeedInKph * 0.2777778f * dt;
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 v = globalFrame.rotation.f.NormalizedCopy();
			globalFrame.origin -= v * f;
			base.GameEntity.SetGlobalFrame(globalFrame, true);
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000B2A08 File Offset: 0x000B0C08
		private void ApplyAnimationDisplacement()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 v = globalFrame.rotation.f.NormalizedCopy();
			Vec3 v2 = globalFrame.rotation.u.NormalizedCopy();
			if (this._state == Bird.State.Airborne)
			{
				globalFrame.origin -= v * 20f - v2 * 6.5f;
			}
			else if (this._state == Bird.State.Landing)
			{
				globalFrame.origin -= v * 20f + v2 * 6.5f;
			}
			base.GameEntity.SetGlobalFrame(globalFrame, true);
		}

		// Token: 0x0400122B RID: 4651
		[EditableScriptComponentVariable(true, "")]
		private float _flyingSpeedInKph = 14.4f;

		// Token: 0x0400122C RID: 4652
		[EditableScriptComponentVariable(true, "")]
		private string _idleAnimation = "anim_bird_idle";

		// Token: 0x0400122D RID: 4653
		[EditableScriptComponentVariable(true, "")]
		private string _landingAnimation = "anim_bird_landing";

		// Token: 0x0400122E RID: 4654
		[EditableScriptComponentVariable(true, "")]
		private string _takingOffAnimation = "anim_bird_flying";

		// Token: 0x0400122F RID: 4655
		[EditableScriptComponentVariable(true, "")]
		private string _flyCycleAnimation = "anim_bird_cycle";

		// Token: 0x04001230 RID: 4656
		[EditableScriptComponentVariable(true, "")]
		private bool _canLand = true;

		// Token: 0x04001231 RID: 4657
		public bool CanFly;

		// Token: 0x04001232 RID: 4658
		private Bird.State _state;

		// Token: 0x04001233 RID: 4659
		private BasicTimer _timer;

		// Token: 0x0200060C RID: 1548
		private enum State
		{
			// Token: 0x04002074 RID: 8308
			TakingOff,
			// Token: 0x04002075 RID: 8309
			Airborne,
			// Token: 0x04002076 RID: 8310
			Landing,
			// Token: 0x04002077 RID: 8311
			Perched
		}
	}
}
