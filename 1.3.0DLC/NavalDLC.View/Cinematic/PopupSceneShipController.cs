using System;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Cinematic
{
	// Token: 0x0200003D RID: 61
	public class PopupSceneShipController : ScriptComponentBehavior
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x0000E18A File Offset: 0x0000C38A
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.FixedTick;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000E18E File Offset: 0x0000C38E
		public PopupSceneShipController()
		{
			this.StartApplyingForce = new SimpleButton();
			this.StopApplyingForce = new SimpleButton();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000E1C2 File Offset: 0x0000C3C2
		protected override void OnInit()
		{
			base.OnInit();
			this._isApplyingForce = true;
			this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000E1E8 File Offset: 0x0000C3E8
		protected override void OnFixedTick(float fixedDt)
		{
			this.ApplyForce(fixedDt);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000E1F1 File Offset: 0x0000C3F1
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.ApplyForce(0.016f);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000E205 File Offset: 0x0000C405
		protected override void OnParallelFixedTick(float fixedDt)
		{
			base.OnParallelFixedTick(fixedDt);
			this.ApplyForce(fixedDt);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000E218 File Offset: 0x0000C418
		private void ApplyForce(float dt)
		{
			GameEntity targetShipEntity = this._targetShipEntity;
			if (((targetShipEntity != null) ? targetShipEntity.Scene : null) != base.Scene)
			{
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
			}
			GameEntity targetShipEntity2 = this._targetShipEntity;
			if (((targetShipEntity2 != null) ? targetShipEntity2.Scene : null) != base.Scene)
			{
				return;
			}
			NavalPhysics firstScriptOfType = this._targetShipEntity.GetFirstScriptOfType<NavalPhysics>();
			if (this._isAnchored)
			{
				if (firstScriptOfType != null)
				{
					firstScriptOfType.SetAnchorFrame(Vec2.Zero, Vec2.Forward, 1f);
					firstScriptOfType.SetAnchor(true, false, 1f);
					return;
				}
			}
			else if (this._isApplyingForce)
			{
				Vec3 localForce = this._continousForce * this._targetShipEntity.Mass * dt;
				this._targetShipEntity.ApplyLocalForceAtLocalPosToDynamicBody(base.GameEntity.CenterOfMass, localForce, GameEntityPhysicsExtensions.ForceMode.Force);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "StartApplyingForce")
			{
				if (this._isApplyingForce)
				{
					return;
				}
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
				if (this._targetShipEntity != null)
				{
					this._isApplyingForce = true;
					this._initialShipFrame = this._targetShipEntity.GetGlobalFrame();
					return;
				}
			}
			else if (variableName == "StopApplyingForce")
			{
				if (!this._isApplyingForce)
				{
					return;
				}
				this._targetShipEntity = base.Scene.FindEntityWithTag(this._targetShipEntityTag);
				if (this._targetShipEntity != null)
				{
					this._targetShipEntity.SetGlobalFrame(this._initialShipFrame, true);
					this._targetShipEntity.SetAngularVelocity(Vec3.Zero);
					this._targetShipEntity.SetLinearVelocity(Vec3.Zero);
					this._isApplyingForce = false;
				}
			}
		}

		// Token: 0x040000D0 RID: 208
		[EditableScriptComponentVariable(true, "")]
		private Vec3 _continousForce = Vec3.Zero;

		// Token: 0x040000D1 RID: 209
		[EditableScriptComponentVariable(true, "")]
		private bool _isAnchored;

		// Token: 0x040000D2 RID: 210
		[EditableScriptComponentVariable(true, "")]
		private string _targetShipEntityTag = string.Empty;

		// Token: 0x040000D3 RID: 211
		private GameEntity _targetShipEntity;

		// Token: 0x040000D4 RID: 212
		private MatrixFrame _initialShipFrame;

		// Token: 0x040000D5 RID: 213
		private bool _isApplyingForce;

		// Token: 0x040000D6 RID: 214
		public SimpleButton StartApplyingForce;

		// Token: 0x040000D7 RID: 215
		public SimpleButton StopApplyingForce;
	}
}
