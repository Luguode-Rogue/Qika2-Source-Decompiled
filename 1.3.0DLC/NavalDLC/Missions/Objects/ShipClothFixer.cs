using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A5 RID: 165
	internal class ShipClothFixer : ScriptComponentBehavior
	{
		// Token: 0x06000CD6 RID: 3286 RVA: 0x00062832 File Offset: 0x00060A32
		private ShipClothFixer()
		{
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0006285B File Offset: 0x00060A5B
		protected override void OnEditorInit()
		{
			this.FetchClothComponents();
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00062863 File Offset: 0x00060A63
		protected override void OnInit()
		{
			this.FetchClothComponents();
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0006286C File Offset: 0x00060A6C
		protected override void OnEditorTick(float dt)
		{
			foreach (ShipClothFixer.ClothData prevFrameToCloth in this._shipCloths)
			{
				this.SetPrevFrameToCloth(prevFrameToCloth);
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000628C0 File Offset: 0x00060AC0
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel | ScriptComponentBehavior.TickRequirement.FixedParallelTick;
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000628C4 File Offset: 0x00060AC4
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this._prevPrevShipFrame = this._prevShipFrame;
			this._prevShipFrame = base.GameEntity.Root.GetBodyWorldTransform();
			this._fixedDt = fixedDt;
			this._frameCounter++;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00062910 File Offset: 0x00060B10
		protected override void OnTickParallel(float dt)
		{
			foreach (ShipClothFixer.ClothData prevFrameToCloth in this._shipCloths)
			{
				this.SetPrevFrameToCloth(prevFrameToCloth);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00062964 File Offset: 0x00060B64
		private void FetchClothComponents()
		{
			this._shipCloths.Clear();
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.Root.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakGameEntity in list)
			{
				int componentCount = weakGameEntity.GetComponentCount(TaleWorlds.Engine.GameEntity.ComponentType.ClothSimulator);
				for (int i = 0; i < componentCount; i++)
				{
					ShipClothFixer.ClothData item = default(ShipClothFixer.ClothData);
					item.ClothComponent = (weakGameEntity.GetComponentAtIndex(i, TaleWorlds.Engine.GameEntity.ComponentType.ClothSimulator) as ClothSimulatorComponent);
					MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
					item.ShipLocalFrame = globalFrame.TransformToLocal(globalFrame2);
					this._shipCloths.Add(item);
				}
				if (weakGameEntity.Skeleton != null)
				{
					int componentCount2 = weakGameEntity.Skeleton.GetComponentCount(TaleWorlds.Engine.GameEntity.ComponentType.ClothSimulator);
					for (int j = 0; j < componentCount2; j++)
					{
						ShipClothFixer.ClothData item2 = default(ShipClothFixer.ClothData);
						item2.ClothComponent = (weakGameEntity.Skeleton.GetComponentAtIndex(TaleWorlds.Engine.GameEntity.ComponentType.ClothSimulator, j) as ClothSimulatorComponent);
						MatrixFrame globalFrame2 = weakGameEntity.GetGlobalFrame();
						item2.ShipLocalFrame = globalFrame.TransformToLocal(globalFrame2);
						this._shipCloths.Add(item2);
					}
				}
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00062ACC File Offset: 0x00060CCC
		private void SetPrevFrameToCloth(ShipClothFixer.ClothData clothData)
		{
			Vec3 vec = Vec3.Zero;
			if (this._frameCounter > 2)
			{
				vec = (this._prevShipFrame.TransformToParent(clothData.ShipLocalFrame.origin) - this._prevPrevShipFrame.TransformToParent(clothData.ShipLocalFrame.origin)) / this._fixedDt;
			}
			clothData.ClothComponent.SetForcedVelocity(vec);
		}

		// Token: 0x040007AA RID: 1962
		private List<ShipClothFixer.ClothData> _shipCloths = new List<ShipClothFixer.ClothData>();

		// Token: 0x040007AB RID: 1963
		private MatrixFrame _prevPrevShipFrame = MatrixFrame.Identity;

		// Token: 0x040007AC RID: 1964
		private MatrixFrame _prevShipFrame = MatrixFrame.Identity;

		// Token: 0x040007AD RID: 1965
		private float _fixedDt;

		// Token: 0x040007AE RID: 1966
		private int _frameCounter;

		// Token: 0x0200023B RID: 571
		private struct ClothData
		{
			// Token: 0x04000FD1 RID: 4049
			internal ClothSimulatorComponent ClothComponent;

			// Token: 0x04000FD2 RID: 4050
			internal MatrixFrame ShipLocalFrame;
		}
	}
}
