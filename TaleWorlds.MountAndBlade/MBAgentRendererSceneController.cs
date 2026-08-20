using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200019C RID: 412
	public class MBAgentRendererSceneController
	{
		// Token: 0x06001633 RID: 5683 RVA: 0x00051F9D File Offset: 0x0005019D
		internal MBAgentRendererSceneController(UIntPtr pointer)
		{
			this._pointer = pointer;
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00051FAC File Offset: 0x000501AC
		public void SetEnforcedVisibilityForAllAgents(Scene scene)
		{
			MBAPI.IMBAgentVisuals.SetEnforcedVisibilityForAllAgents(scene.Pointer, this._pointer);
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x00051FC4 File Offset: 0x000501C4
		public static MBAgentRendererSceneController CreateNewAgentRendererSceneController(Scene scene)
		{
			return new MBAgentRendererSceneController(MBAPI.IMBAgentVisuals.CreateAgentRendererSceneController(scene.Pointer));
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x00051FDB File Offset: 0x000501DB
		public void SetDoTimerBasedForcedSkeletonUpdates(bool value)
		{
			MBAPI.IMBAgentVisuals.SetDoTimerBasedForcedSkeletonUpdates(this._pointer, value);
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00051FEE File Offset: 0x000501EE
		public static void DestructAgentRendererSceneController(Scene scene, MBAgentRendererSceneController rendererSceneController, bool deleteThisFrame)
		{
			MBAPI.IMBAgentVisuals.DestructAgentRendererSceneController(scene.Pointer, rendererSceneController._pointer, deleteThisFrame);
			rendererSceneController._pointer = UIntPtr.Zero;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x00052012 File Offset: 0x00050212
		public static void ValidateAgentVisualsReseted(Scene scene, MBAgentRendererSceneController rendererSceneController)
		{
			MBAPI.IMBAgentVisuals.ValidateAgentVisualsReseted(scene.Pointer, rendererSceneController._pointer);
		}

		// Token: 0x04000729 RID: 1833
		private UIntPtr _pointer;
	}
}
