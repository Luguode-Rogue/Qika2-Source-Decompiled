using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200033A RID: 826
	public class Mover : ScriptComponentBehavior
	{
		// Token: 0x06002E95 RID: 11925 RVA: 0x000B48F0 File Offset: 0x000B2AF0
		protected internal override void OnEditorTick(float dt)
		{
			if (!base.GameEntity.EntityFlags.HasAnyFlag(EntityFlags.IsHelper))
			{
				if (this._moverGhost == null && this._pathname != "")
				{
					this.CreateOrUpdateMoverGhost();
				}
				if (this._tracker != null && this._tracker.IsValid)
				{
					if (this._moveGhost)
					{
						this._tracker.Advance(this._speed * dt);
						if (this._tracker.TotalDistanceTraveled >= this._tracker.GetPathLength())
						{
							this._tracker.Reset();
						}
					}
					else
					{
						this._tracker.Advance(0f);
					}
					MatrixFrame currentFrame = this._tracker.CurrentFrame;
					this._moverGhost.SetFrame(ref currentFrame, true);
				}
			}
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000B49C0 File Offset: 0x000B2BC0
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "_pathname")
			{
				this.CreateOrUpdateMoverGhost();
				return;
			}
			if (variableName == "_moveGhost")
			{
				if (!this._moveGhost)
				{
					this._moverGhost.SetVisibilityExcludeParents(false);
					return;
				}
				this._moverGhost.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000B4A10 File Offset: 0x000B2C10
		private void CreateOrUpdateMoverGhost()
		{
			Path pathWithName = base.GameEntity.Scene.GetPathWithName(this._pathname);
			if (pathWithName != null)
			{
				this._tracker = new PathTracker(pathWithName, Vec3.One);
				this._tracker.Reset();
				base.GameEntity.SetLocalPosition(this._tracker.CurrentFrame.origin);
				if (this._moverGhost == null)
				{
					this._moverGhost = TaleWorlds.Engine.GameEntity.CopyFrom(base.GameEntity.Scene, base.GameEntity, true, true);
					this._moverGhost.EntityFlags |= (EntityFlags.IsHelper | EntityFlags.DontSaveToScene | EntityFlags.DoNotTick);
					this._moverGhost.SetAlpha(0.2f);
					return;
				}
				this._moverGhost.SetLocalPosition(this._tracker.CurrentFrame.origin);
			}
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000B4AF0 File Offset: 0x000B2CF0
		protected internal override void OnInit()
		{
			base.OnInit();
			Path pathWithName = base.GameEntity.Scene.GetPathWithName(this._pathname);
			if (pathWithName != null)
			{
				this._tracker = new PathTracker(pathWithName, Vec3.One);
				this._tracker.Reset();
				base.GameEntity.SetLocalPosition(this._tracker.CurrentFrame.origin);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000B4B6C File Offset: 0x000B2D6C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000B4B98 File Offset: 0x000B2D98
		protected internal override void OnTick(float dt)
		{
			if (Mission.Current.Mode == MissionMode.Battle && this._tracker != null && this._tracker.IsValid && this._tracker.TotalDistanceTraveled < this._tracker.GetPathLength())
			{
				this._tracker.Advance(this._speed * dt);
				MatrixFrame currentFrame = this._tracker.CurrentFrame;
				base.GameEntity.SetFrame(ref currentFrame, true);
			}
		}

		// Token: 0x04001282 RID: 4738
		[EditorVisibleScriptComponentVariable(true)]
		private string _pathname = "";

		// Token: 0x04001283 RID: 4739
		[EditorVisibleScriptComponentVariable(true)]
		private float _speed;

		// Token: 0x04001284 RID: 4740
		[EditorVisibleScriptComponentVariable(true)]
		private bool _moveGhost;

		// Token: 0x04001285 RID: 4741
		private GameEntity _moverGhost;

		// Token: 0x04001286 RID: 4742
		private PathTracker _tracker;
	}
}
