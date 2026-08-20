using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using SandBox;
using SandBox.View.Map;
using SandBox.View.Map.Visuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.View.Map.Visuals
{
	// Token: 0x02000033 RID: 51
	public class AnchorVisual : MapEntityVisual<AnchorPoint>
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00009421 File Offset: 0x00007621
		public override CampaignVec2 InteractionPositionForPlayer
		{
			get
			{
				return base.MapEntity.GetInteractionPosition(MobileParty.MainParty);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00009433 File Offset: 0x00007633
		public override MapEntityVisual AttachedTo
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00009436 File Offset: 0x00007636
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000943E File Offset: 0x0000763E
		public GameEntity Entity { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00009448 File Offset: 0x00007648
		private Scene MapScene
		{
			get
			{
				if (this._mapScene == null && Campaign.Current != null && Campaign.Current.MapSceneWrapper != null)
				{
					this._mapScene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
				}
				return this._mapScene;
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009496 File Offset: 0x00007696
		public AnchorVisual(AnchorPoint mapEntity) : base(mapEntity)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000094AC File Offset: 0x000076AC
		public override Vec3 GetVisualPosition()
		{
			return base.MapEntity.Position.AsVec3();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000094CC File Offset: 0x000076CC
		public override bool IsVisibleOrFadingOut()
		{
			return !base.MapEntity.Owner.IsTransitionInProgress;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000094E1 File Offset: 0x000076E1
		public override void OnHover()
		{
			InformationManager.ShowTooltip(typeof(AnchorPoint), new object[]
			{
				base.MapEntity
			});
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00009501 File Offset: 0x00007701
		public override bool OnMapClick(bool followModifierUsed)
		{
			if (this.IsInteractable())
			{
				MobileParty.MainParty.SetMoveGoToInteractablePoint(base.MapEntity, MobileParty.NavigationType.All);
				return true;
			}
			return false;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000951F File Offset: 0x0000771F
		public override void ReleaseResources()
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009521 File Offset: 0x00007721
		public override void OnOpenEncyclopedia()
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00009523 File Offset: 0x00007723
		public override bool IsInteractable()
		{
			return base.MapEntity.IsInteractable();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009530 File Offset: 0x00007730
		public void OnStartup()
		{
			if (this.Entity != null)
			{
				this.OnVisualUpdate();
				return;
			}
			this.RefreshGameEntity();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009550 File Offset: 0x00007750
		public void OnRemoved()
		{
			if (PartyBase.MainParty.Ships.Count > 0)
			{
				this.Entity.SetVisibilityExcludeParents(false);
				return;
			}
			base.MapEntity.ResetPosition();
			GameEntity entity = this.Entity;
			if (entity != null)
			{
				entity.Remove(111);
			}
			this.Entity = null;
			this.ResetVersionCache();
			this._sailVisuals.Clear();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000095B4 File Offset: 0x000077B4
		public void OnVisualUpdate()
		{
			Ship flagShip = PartyBase.MainParty.FlagShip;
			if (this._flagshipHull == null || this._flagshipHull != flagShip.ShipHull)
			{
				if (this.Entity != null)
				{
					MapScreen.VisualsOfEntities.Remove(this.Entity.Pointer);
					GameEntity entity = this.Entity;
					if (entity != null)
					{
						entity.Remove(111);
					}
				}
				this.RefreshGameEntity();
				return;
			}
			if (flagShip.VersionNo != this._cachedVersion)
			{
				this.UpdateVersionCache();
				NavalDLCViewHelpers.ShipVisualHelper.RefreshShipVisuals(this.Entity.WeakEntity, flagShip, this._sailVisuals);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000964C File Offset: 0x0000784C
		private void UpdateVersionCache()
		{
			Ship flagShip = PartyBase.MainParty.FlagShip;
			this._cachedVersion = flagShip.VersionNo;
			this._flagshipHull = flagShip.ShipHull;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000967C File Offset: 0x0000787C
		private void ResetVersionCache()
		{
			this._flagshipHull = null;
			this._cachedVersion = 0U;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000968C File Offset: 0x0000788C
		private void RefreshGameEntity()
		{
			this.UpdateVersionCache();
			this.Entity = NavalDLCViewHelpers.ShipVisualHelper.GetFlagshipEntity(PartyBase.MainParty, this.MapScene);
			this._bodyMeshEntity = this.Entity.WeakEntity.GetFirstChildEntityWithTagRecursive("body_mesh");
			NavalDLCViewHelpers.ShipVisualHelper.CollectSailVisuals(this.Entity.WeakEntity, this._sailVisuals);
			this.Entity.SetVisibilityExcludeParents(false);
			this.UpdateAnchorVisualPosition();
			this.InitializeAnchorCollider();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00009704 File Offset: 0x00007904
		private void InitializeAnchorCollider()
		{
			if (this.Entity != null)
			{
				if (this._bodyMeshEntity.IsValid)
				{
					MatrixFrame globalFrame = this.Entity.GetGlobalFrame();
					Vec3 eulerAngles = globalFrame.rotation.GetEulerAngles();
					globalFrame = this._bodyMeshEntity.GetGlobalFrame();
					Vec3 eulerAngles2 = globalFrame.rotation.GetEulerAngles();
					BoundingBox localPhysicsBoundingBox = this._bodyMeshEntity.GetLocalPhysicsBoundingBox(false);
					localPhysicsBoundingBox.max.RotateAboutZ(eulerAngles.RotationZ - eulerAngles2.RotationZ);
					localPhysicsBoundingBox.min.RotateAboutZ(eulerAngles.RotationZ - eulerAngles2.RotationZ);
					float num = MathF.Abs(localPhysicsBoundingBox.max.x - localPhysicsBoundingBox.min.x) / 2f;
					float num2 = num / 2f;
					float num3 = MathF.Max(localPhysicsBoundingBox.max.y, localPhysicsBoundingBox.min.y);
					float num4 = MathF.Min(localPhysicsBoundingBox.max.y, localPhysicsBoundingBox.min.y);
					Vec3 p = new Vec3(0f, num3 - num2, num2 + 0.4f, -1f);
					Vec3 p2 = new Vec3(0f, num4 + num2, num2 + 0.4f, -1f);
					this.Entity.AddCapsuleAsBody(p, p2, num, BodyFlags.Moveable | BodyFlags.OnlyCollideWithRaycast, "");
					return;
				}
				this.Entity.AddSphereAsBody(new Vec3(0f, 0f, 0f, -1f), 5f, BodyFlags.Moveable | BodyFlags.OnlyCollideWithRaycast);
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00009894 File Offset: 0x00007A94
		internal void UpdateAnchorVisualPosition()
		{
			MatrixFrame matrixFrame = this.CalculateAnchorFrame(base.MapEntity);
			this.Entity.SetFrame(ref matrixFrame, true);
			this.Entity.SetVisibilityExcludeParents(true);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000098C8 File Offset: 0x00007AC8
		private MatrixFrame CalculateAnchorFrame(AnchorPoint anchor)
		{
			Vec2 vec = (anchor.GetInteractionPosition(anchor.Owner).ToVec2() - anchor.Position.ToVec2()).Normalized();
			Vec3 localScale = this.Entity.GetLocalScale();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = this.GetVisualPosition();
			identity.rotation.f.AsVec2 = vec.RightVec();
			identity.rotation.f.NormalizeWithoutChangingZ();
			identity.rotation.Orthonormalize();
			identity.rotation.ApplyScaleLocal(localScale);
			return identity;
		}

		// Token: 0x04000086 RID: 134
		private const string BodyMeshTag = "body_mesh";

		// Token: 0x04000088 RID: 136
		private ShipHull _flagshipHull;

		// Token: 0x04000089 RID: 137
		private uint _cachedVersion;

		// Token: 0x0400008A RID: 138
		private List<SailVisual> _sailVisuals = new List<SailVisual>();

		// Token: 0x0400008B RID: 139
		private WeakGameEntity _bodyMeshEntity;

		// Token: 0x0400008C RID: 140
		private Scene _mapScene;
	}
}
