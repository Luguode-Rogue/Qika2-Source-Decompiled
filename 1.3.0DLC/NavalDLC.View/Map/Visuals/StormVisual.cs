using System;
using NavalDLC.Map;
using SandBox;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Visuals
{
	// Token: 0x02000035 RID: 53
	public class StormVisual : MapEntityVisual<Storm>
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000CC9A File Offset: 0x0000AE9A
		public override CampaignVec2 InteractionPositionForPlayer
		{
			get
			{
				return new CampaignVec2(base.MapEntity.CurrentPosition, true);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000CCAD File Offset: 0x0000AEAD
		public override MapEntityVisual AttachedTo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		public bool IsReadyToBeReleased
		{
			get
			{
				return base.MapEntity.IsReadyToBeFinalized;
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		public StormVisual(Storm storm) : base(storm)
		{
			this._mapScene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
			this._visualState = StormVisual.StormVisualState.VisualNotInitialized;
			this._stormSoundEvent = SoundManager.CreateEvent("event:/map/ambient/node/hurricane", this._mapScene);
			this._stormSoundEvent.SetPosition(storm.CurrentPosition.ToVec3(0f));
			this._stormSoundEvent.SetParameter("StormIntensity", (float)storm.StormType);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000CD40 File Offset: 0x0000AF40
		public override bool OnMapClick(bool followModifierUsed)
		{
			return false;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000CD43 File Offset: 0x0000AF43
		public override void OnHover()
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000CD45 File Offset: 0x0000AF45
		public override void OnOpenEncyclopedia()
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000CD47 File Offset: 0x0000AF47
		public override bool IsVisibleOrFadingOut()
		{
			return base.MapEntity.IsActive;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000CD54 File Offset: 0x0000AF54
		public override Vec3 GetVisualPosition()
		{
			return this.InteractionPositionForPlayer.AsVec3();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000CD70 File Offset: 0x0000AF70
		public void Tick()
		{
			StormVisual.StormVisualState stormVisualState = this.GetStormVisualState(base.MapEntity);
			if (this._visualState != stormVisualState)
			{
				this.UpdateVisualState(stormVisualState);
			}
			if (this.VisualEntity != null)
			{
				this.VisualTick();
			}
			base.MapEntity.OnVisualUpdated();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		private void VisualTick()
		{
			Vec3 localPosition = new Vec3(base.MapEntity.CurrentPosition, 0f, -1f);
			this.VisualEntity.SetLocalPosition(localPosition);
			this._stormSoundEvent.SetPosition(this.VisualEntity.GlobalPosition);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000CE08 File Offset: 0x0000B008
		private void UpdateVisualState(StormVisual.StormVisualState newState)
		{
			if (this.VisualEntity != null)
			{
				this._mapScene.RemoveEntity(this.VisualEntity, 0);
				this.VisualEntity = null;
			}
			this._visualState = newState;
			switch (newState)
			{
			case StormVisual.StormVisualState.Developing:
				if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
				{
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "editor_cube", MatrixFrame.Identity, true);
					return;
				}
				break;
			case StormVisual.StormVisualState.Active:
				this._stormSoundEvent.Play();
				switch (base.MapEntity.StormType)
				{
				case Storm.StormTypes.Storm:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_lightclouds", MatrixFrame.Identity, true);
					break;
				case Storm.StormTypes.ThunderStorm:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_darkclouds", MatrixFrame.Identity, true);
					break;
				case Storm.StormTypes.Hurricane:
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "psys_mapicon_typhoon", MatrixFrame.Identity, true);
					break;
				}
				this._visualState = StormVisual.StormVisualState.Active;
				return;
			case StormVisual.StormVisualState.Finalizing:
				this._stormSoundEvent.Stop();
				if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
				{
					this.VisualEntity = GameEntity.Instantiate(this._mapScene, "editor_cube", MatrixFrame.Identity, true);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000CF4D File Offset: 0x0000B14D
		private StormVisual.StormVisualState GetStormVisualState(Storm storm)
		{
			if (storm.IsReadyToBeFinalized)
			{
				return StormVisual.StormVisualState.ReadyToBeReleased;
			}
			if (storm.IsActive)
			{
				return StormVisual.StormVisualState.Active;
			}
			if (storm.IsInDevelopingState)
			{
				return StormVisual.StormVisualState.Developing;
			}
			if (storm.IsInFinalizingState)
			{
				return StormVisual.StormVisualState.Finalizing;
			}
			return StormVisual.StormVisualState.VisualNotInitialized;
		}

		// Token: 0x040000B8 RID: 184
		public const int DefaultStormVisualHeight = 0;

		// Token: 0x040000B9 RID: 185
		private StormVisual.StormVisualState _visualState;

		// Token: 0x040000BA RID: 186
		private SoundEvent _stormSoundEvent;

		// Token: 0x040000BB RID: 187
		public GameEntity VisualEntity;

		// Token: 0x040000BC RID: 188
		private Scene _mapScene;

		// Token: 0x02000054 RID: 84
		private enum StormVisualState
		{
			// Token: 0x04000134 RID: 308
			VisualNotInitialized,
			// Token: 0x04000135 RID: 309
			Developing,
			// Token: 0x04000136 RID: 310
			Active,
			// Token: 0x04000137 RID: 311
			Finalizing,
			// Token: 0x04000138 RID: 312
			ReadyToBeReleased
		}
	}
}
