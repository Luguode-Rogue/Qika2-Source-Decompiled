using System;
using NavalDLC.View.Map.Visuals;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Managers
{
	// Token: 0x02000038 RID: 56
	public class AnchorVisualManager : EntityVisualManagerBase<AnchorPoint>
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000D28A File Offset: 0x0000B48A
		public static AnchorVisualManager Current
		{
			get
			{
				return SandBoxViewSubModule.SandBoxViewVisualManager.GetEntityComponent<AnchorVisualManager>();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000D296 File Offset: 0x0000B496
		public override int Priority
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000D2A2 File Offset: 0x0000B4A2
		public override MapEntityVisual<AnchorPoint> GetVisualOfEntity(AnchorPoint entity)
		{
			return this._anchorVisual;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		protected override void OnInitialize()
		{
			base.OnInitialize();
			if (AnchorVisualManager.CanPlayerHaveAnchor())
			{
				if (this._anchorVisual == null)
				{
					this.CreateNewVisual();
				}
				else
				{
					this._anchorVisual.OnVisualUpdate();
				}
			}
			this._anchorCircleDecal = MapScreen.DecalEntity.Create(base.MapScene, "decal_city_circle_a", "TownCircle");
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000D2FC File Offset: 0x0000B4FC
		public override bool OnVisualIntersected(Ray mouseRay, UIntPtr[] intersectedEntityIDs, Intersection[] intersectionInfos, int entityCount, Vec3 worldMouseNear, Vec3 worldMouseFar, Vec3 terrainIntersectionPoint, ref MapEntityVisual hoveredVisual, ref MapEntityVisual selectedVisual)
		{
			for (int i = entityCount - 1; i >= 0; i--)
			{
				UIntPtr uintPtr = intersectedEntityIDs[i];
				MapEntityVisual mapEntityVisual;
				if (uintPtr != UIntPtr.Zero && MapScreen.VisualsOfEntities.TryGetValue(uintPtr, out mapEntityVisual) && mapEntityVisual is AnchorVisual && mapEntityVisual.IsVisibleOrFadingOut())
				{
					hoveredVisual = mapEntityVisual;
					selectedVisual = mapEntityVisual;
				}
			}
			return selectedVisual != null;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000D358 File Offset: 0x0000B558
		public override void OnVisualTick(MapScreen screen, float realDt, float dt)
		{
			bool flag = false;
			MatrixFrame identity = MatrixFrame.Identity;
			if (this._anchorVisual != null && ((MobileParty.MainParty.Ai.AiBehaviorInteractable != null && MobileParty.MainParty.Ai.AiBehaviorInteractable is AnchorPoint) || (MapScreen.Instance.CurrentVisualOfTooltip != null && MapScreen.Instance.CurrentVisualOfTooltip is AnchorVisual)))
			{
				flag = true;
				identity.origin = this._anchorVisual.GetVisualPosition();
			}
			this._anchorCircleDecal.GameEntity.SetVisibilityExcludeParents(flag);
			if (flag)
			{
				this._anchorCircleDecal.Decal.SetVectorArgument(1f, 1f, 0f, 0f);
				this._anchorCircleDecal.Decal.SetFactor1Linear(4291596077U);
				this._anchorCircleDecal.GameEntity.SetGlobalFrame(identity, true);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000D430 File Offset: 0x0000B630
		public override void OnTick(float realDt, float dt)
		{
			base.OnTick(realDt, dt);
			AnchorVisual anchorVisual = this._anchorVisual;
			bool flag = ((anchorVisual != null) ? anchorVisual.Entity : null) != null && this._anchorVisual.Entity.IsVisibleIncludeParents() && (this._anchorVisual.MapEntity != MobileParty.MainParty.Anchor || !MobileParty.MainParty.IsActive || MobileParty.MainParty.Anchor.IsDisabled);
			if (this._anchorVisual != null && (flag || PartyBase.MainParty.Ships.Count == 0))
			{
				this.RemoveAnchorVisual();
			}
			if (AnchorVisualManager.CanPlayerHaveAnchor())
			{
				if (this._anchorVisual != null)
				{
					this.UpdateAnchorVisual();
				}
				else
				{
					this.CreateNewVisual();
				}
			}
			if (this._cachedPosition != MobileParty.MainParty.Anchor.Position && (this._cachedPosition.IsValid() || MobileParty.MainParty.Anchor.IsValid) && !MobileParty.MainParty.Anchor.IsDisabled)
			{
				this.OnAnchorPositionUpdated();
				this._cachedPosition = MobileParty.MainParty.Anchor.Position;
			}
			if (this._cachedDisabledValue.Item1 != MobileParty.MainParty.Anchor.IsDisabled || this._cachedDisabledValue.Item2 != MobileParty.MainParty.IsActive)
			{
				this.OnAnchorPositionUpdated();
				this._cachedDisabledValue = new ValueTuple<bool, bool>(MobileParty.MainParty.Anchor.IsDisabled, MobileParty.MainParty.IsActive);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000D5AC File Offset: 0x0000B7AC
		internal void OnAnchorPositionUpdated()
		{
			if (this._anchorVisual == null)
			{
				if (AnchorVisualManager.CanPlayerHaveAnchor())
				{
					this.CreateNewVisual();
				}
				return;
			}
			if (AnchorVisualManager.CanPlayerHaveAnchor())
			{
				this._anchorVisual.UpdateAnchorVisualPosition();
				return;
			}
			this.RemoveAnchorVisual();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		private void CreateNewVisual()
		{
			this._anchorVisual = new AnchorVisual(MobileParty.MainParty.Anchor);
			this._anchorVisual.OnStartup();
			this._cachedPosition = this._anchorVisual.MapEntity.Position;
			MapScreen.VisualsOfEntities.Add(this._anchorVisual.Entity.Pointer, this._anchorVisual);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000D643 File Offset: 0x0000B843
		private void RemoveAnchorVisual()
		{
			MapScreen.VisualsOfEntities.Remove(this._anchorVisual.Entity.Pointer);
			this._anchorVisual.OnRemoved();
			this._cachedPosition = CampaignVec2.Invalid;
			this._anchorVisual = null;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000D680 File Offset: 0x0000B880
		private void UpdateAnchorVisual()
		{
			this._anchorVisual.OnVisualUpdate();
			AnchorVisual anchorVisual = this._anchorVisual;
			if (((anchorVisual != null) ? anchorVisual.Entity : null) != null && !MapScreen.VisualsOfEntities.ContainsKey(this._anchorVisual.Entity.Pointer))
			{
				MapScreen.VisualsOfEntities.Add(this._anchorVisual.Entity.Pointer, this._anchorVisual);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000D6F0 File Offset: 0x0000B8F0
		public static bool CanPlayerHaveAnchor()
		{
			return !MobileParty.MainParty.IsCurrentlyAtSea && MobileParty.MainParty.IsActive && MobileParty.MainParty.Anchor.IsValid && MobileParty.MainParty.HasNavalNavigationCapability && !MobileParty.MainParty.Anchor.IsDisabled;
		}

		// Token: 0x040000BE RID: 190
		private const float DecalEntityHeight = 1f;

		// Token: 0x040000BF RID: 191
		private const uint DecalColor = 4291596077U;

		// Token: 0x040000C0 RID: 192
		private AnchorVisual _anchorVisual;

		// Token: 0x040000C1 RID: 193
		private MapScreen.DecalEntity _anchorCircleDecal;

		// Token: 0x040000C2 RID: 194
		private CampaignVec2 _cachedPosition;

		// Token: 0x040000C3 RID: 195
		private ValueTuple<bool, bool> _cachedDisabledValue;
	}
}
