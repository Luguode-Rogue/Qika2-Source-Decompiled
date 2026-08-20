using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000BC RID: 188
	public class ShipPullingMachine : UsableMachine
	{
		// Token: 0x06000E81 RID: 3713 RVA: 0x0007142C File Offset: 0x0006F62C
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00071440 File Offset: 0x0006F640
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00071444 File Offset: 0x0006F644
		private void RotateMachine(float dt)
		{
			float num = 0f;
			Vec2 vec = new Vec2(-Input.GetMouseMoveX(), -Input.GetMouseMoveY());
			if (vec.IsNonZero())
			{
				float num2 = Math.Min(vec.Normalize(), 5f) * 0.2f;
				num = vec.x * num2;
			}
			if (num != 0f)
			{
				this.currentDirection += 1f * dt * num;
				this.currentDirection = MBMath.WrapAngle(this.currentDirection);
			}
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.rotation = Mat3.Identity;
			frame.rotation.RotateAboutUp(this.currentDirection);
			base.GameEntity.SetFrame(ref frame, true);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00071503 File Offset: 0x0006F703
		protected override void OnFixedTick(float fixedDt)
		{
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00071508 File Offset: 0x0006F708
		protected override void OnTick(float dt)
		{
			if (base.UserCountNotInStruckAction > 0 && base.PilotAgent != null)
			{
				this.RotateMachine(dt);
				if (!base.PilotAgent.IsInBeingStruckAction && base.PilotAgent.Mission.InputManager.IsGameKeyDown(9))
				{
					if (this.pointToPull != null)
					{
						this.PullOtherShip(this.pointToPull);
						return;
					}
				}
				else
				{
					this.FindPointToPull();
				}
			}
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00071574 File Offset: 0x0006F774
		private void FindPointToPull()
		{
			WeakGameEntity pullPointHolderEntity = WeakGameEntity.Invalid;
			foreach (WeakGameEntity pullPointHolderEntity2 in base.GameEntity.Root.GetChildren())
			{
				if (pullPointHolderEntity2.Name == "pull_point_holder")
				{
					pullPointHolderEntity = pullPointHolderEntity2;
					break;
				}
			}
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 v = globalFrame.rotation.f.NormalizedCopy();
			IEnumerable<GameEntity> enumerable = from x in base.Scene.FindEntitiesWithTag("ShipPullPoint")
			where x.Parent != pullPointHolderEntity
			select x;
			GameEntity gameEntity = null;
			float num = -1.1f;
			Vec3 lookDirection = base.StandingPoints[0].UserAgent.LookDirection;
			Vec3 position = base.StandingPoints[0].UserAgent.Position;
			lookDirection.Normalize();
			foreach (GameEntity gameEntity2 in enumerable)
			{
				MatrixFrame globalFrame2 = gameEntity2.GetGlobalFrame();
				if (Vec3.DotProduct(globalFrame2.origin - globalFrame.origin, v) > 0f && Vec3.DotProduct(globalFrame2.rotation.f.NormalizedCopy(), v) < 0f)
				{
					float num2 = Vec3.DotProduct((globalFrame2.origin - position).NormalizedCopy(), lookDirection);
					if (num2 > num)
					{
						num = num2;
						gameEntity = gameEntity2;
					}
				}
			}
			if (gameEntity != null)
			{
				this.pointToPull = gameEntity;
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00071740 File Offset: 0x0006F940
		private void PullOtherShip(GameEntity otherAttachmentPoint)
		{
			MissionShip firstScriptOfType = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			MissionShip firstScriptOfType2 = otherAttachmentPoint.Root.GetFirstScriptOfType<MissionShip>();
			Vec3 v = otherAttachmentPoint.GlobalPosition - base.GameEntity.GlobalPosition;
			v.Normalize();
			float f = 25f;
			NavalPhysics physics = firstScriptOfType.Physics;
			MatrixFrame frame = base.GameEntity.GetFrame();
			Vec3 vec = v * f;
			physics.ApplyGlobalForceAtLocalPos(frame.origin, vec, GameEntityPhysicsExtensions.ForceMode.Force);
			NavalPhysics physics2 = firstScriptOfType2.Physics;
			frame = otherAttachmentPoint.GetFrame();
			vec = -v * f;
			physics2.ApplyGlobalForceAtLocalPos(frame.origin, vec, GameEntityPhysicsExtensions.ForceMode.Force);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000717EF File Offset: 0x0006F9EF
		protected override void OnMissionReset()
		{
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x000717F1 File Offset: 0x0006F9F1
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00071820 File Offset: 0x0006FA20
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=5Pf5coO6}Ship Pulling machine", null);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0007182D File Offset: 0x0006FA2D
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipPullingMachineAI(this);
		}

		// Token: 0x0400092C RID: 2348
		private const string ShipPullPointTag = "ShipPullPoint";

		// Token: 0x0400092D RID: 2349
		private const float pullForceMult = 25f;

		// Token: 0x0400092E RID: 2350
		private float currentDirection;

		// Token: 0x0400092F RID: 2351
		private GameEntity pointToPull;
	}
}
