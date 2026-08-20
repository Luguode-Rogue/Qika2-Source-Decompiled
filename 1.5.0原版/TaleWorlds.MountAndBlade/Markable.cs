using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200034F RID: 847
	public class Markable : ScriptComponentBehavior
	{
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x000BDF86 File Offset: 0x000BC186
		// (set) Token: 0x0600300D RID: 12301 RVA: 0x000BDF8E File Offset: 0x000BC18E
		private bool MarkerActive
		{
			get
			{
				return this._markerActive;
			}
			set
			{
				if (this._markerActive != value)
				{
					this._markerActive = value;
					base.SetScriptComponentToTick(this.GetTickRequirement());
				}
			}
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x000BDFAC File Offset: 0x000BC1AC
		protected internal override void OnInit()
		{
			base.OnInit();
			this._marker = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, "highlight_beam", base.GameEntity.GetGlobalFrame(), true);
			this.DeactivateMarker(true);
			this._destructibleComponent = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000BE00F File Offset: 0x000BC20F
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (this.MarkerActive)
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000BE028 File Offset: 0x000BC228
		protected internal override void OnTick(float dt)
		{
			if (this.MarkerActive)
			{
				if (this._destructibleComponent != null && this._destructibleComponent.IsDestroyed)
				{
					if (this._markerVisible)
					{
						this.DisableMarkerActivation();
						return;
					}
				}
				else if (this._markerVisible)
				{
					if (Mission.Current.CurrentTime - this._markerEventBeginningTime > this._markerActiveDuration)
					{
						this.DeactivateMarker(false);
						return;
					}
				}
				else if (!this._markerVisible && Mission.Current.CurrentTime - this._markerEventBeginningTime > this._markerPassiveDuration)
				{
					this.ActivateMarkerFor(this._markerActiveDuration, this._markerPassiveDuration);
				}
			}
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000BE0C0 File Offset: 0x000BC2C0
		public void DisableMarkerActivation()
		{
			this.MarkerActive = false;
			this.DeactivateMarker(false);
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000BE0D0 File Offset: 0x000BC2D0
		public void ActivateMarkerFor(float activeSeconds, float passiveSeconds)
		{
			if (this._destructibleComponent == null || !this._destructibleComponent.IsDestroyed)
			{
				this.MarkerActive = true;
				this._markerVisible = true;
				this._markerEventBeginningTime = Mission.Current.CurrentTime;
				this._markerActiveDuration = activeSeconds;
				this._markerPassiveDuration = passiveSeconds;
				this._marker.SetVisibilityExcludeParents(true);
				this._marker.BurstEntityParticle(true);
			}
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000BE136 File Offset: 0x000BC336
		private void DeactivateMarker(bool onInitCalled = false)
		{
			this._markerVisible = false;
			this._marker.SetVisibilityExcludeParents(false);
			this._markerEventBeginningTime = ((!onInitCalled) ? Mission.Current.CurrentTime : 0f);
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000BE165 File Offset: 0x000BC365
		public void ResetPassiveDurationTimer()
		{
			if (!this._markerVisible && this.MarkerActive)
			{
				this._markerEventBeginningTime = Mission.Current.CurrentTime;
			}
		}

		// Token: 0x040013A8 RID: 5032
		public string MarkerPrefabName = "highlight_beam";

		// Token: 0x040013A9 RID: 5033
		private GameEntity _marker;

		// Token: 0x040013AA RID: 5034
		private DestructableComponent _destructibleComponent;

		// Token: 0x040013AB RID: 5035
		private bool _markerActive;

		// Token: 0x040013AC RID: 5036
		private bool _markerVisible;

		// Token: 0x040013AD RID: 5037
		private float _markerEventBeginningTime;

		// Token: 0x040013AE RID: 5038
		private float _markerActiveDuration;

		// Token: 0x040013AF RID: 5039
		private float _markerPassiveDuration;
	}
}
