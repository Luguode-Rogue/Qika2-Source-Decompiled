using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000082 RID: 130
	public class ReplayCaptureLogic : MissionView
	{
		// Token: 0x060004F1 RID: 1265 RVA: 0x00024B1C File Offset: 0x00022D1C
		private void CheckFixedDeltaTimeMode()
		{
			if (this.RenderActive && this.SaveScreenshots)
			{
				base.Mission.FixedDeltaTime = 0.016666668f;
				base.Mission.FixedDeltaTimeMode = true;
				return;
			}
			base.Mission.FixedDeltaTime = 0f;
			base.Mission.FixedDeltaTimeMode = false;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00024B72 File Offset: 0x00022D72
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00024B7A File Offset: 0x00022D7A
		private bool RenderActive
		{
			get
			{
				return this._renderActive;
			}
			set
			{
				this._renderActive = value;
				this.CheckFixedDeltaTimeMode();
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00024B89 File Offset: 0x00022D89
		private Camera MissionCamera
		{
			get
			{
				if (base.MissionScreen == null || !(base.MissionScreen.CombatCamera != null))
				{
					return null;
				}
				return base.MissionScreen.CombatCamera;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00024BB3 File Offset: 0x00022DB3
		private float ReplayTime
		{
			get
			{
				return base.Mission.CurrentTime - this._replayTimeDiff;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00024BC7 File Offset: 0x00022DC7
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00024BCF File Offset: 0x00022DCF
		private bool SaveScreenshots
		{
			get
			{
				return this._saveScreenshots;
			}
			set
			{
				this._saveScreenshots = value;
				this.CheckFixedDeltaTimeMode();
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00024BDE File Offset: 0x00022DDE
		private KeyValuePair<float, MatrixFrame> PreviousKey
		{
			get
			{
				return this.GetPreviousKey();
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00024BE6 File Offset: 0x00022DE6
		private KeyValuePair<float, MatrixFrame> NextKey
		{
			get
			{
				return this.GetNextKey();
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00024BF0 File Offset: 0x00022DF0
		private KeyValuePair<float, MatrixFrame> GetPreviousKey()
		{
			KeyValuePair<float, MatrixFrame> result = this._invalid;
			if (!this._cameraKeys.Any<KeyValuePair<float, SortedDictionary<int, MatrixFrame>>>())
			{
				return result;
			}
			foreach (KeyValuePair<float, SortedDictionary<int, MatrixFrame>> keyValuePair in this._cameraKeys)
			{
				if (keyValuePair.Key <= this.ReplayTime)
				{
					result = new KeyValuePair<float, MatrixFrame>(keyValuePair.Key, keyValuePair.Value[keyValuePair.Value.Count - 1]);
				}
			}
			return result;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00024C8C File Offset: 0x00022E8C
		private KeyValuePair<float, MatrixFrame> GetNextKey()
		{
			KeyValuePair<float, MatrixFrame> result = this._invalid;
			if (!this._cameraKeys.Any<KeyValuePair<float, SortedDictionary<int, MatrixFrame>>>())
			{
				return result;
			}
			foreach (KeyValuePair<float, SortedDictionary<int, MatrixFrame>> keyValuePair in this._cameraKeys)
			{
				if (keyValuePair.Key > this.ReplayTime)
				{
					result = new KeyValuePair<float, MatrixFrame>(keyValuePair.Key, keyValuePair.Value[0]);
					break;
				}
			}
			return result;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00024D1C File Offset: 0x00022F1C
		public ReplayCaptureLogic()
		{
			this._cameraKeys = new SortedDictionary<float, SortedDictionary<int, MatrixFrame>>();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00024D53 File Offset: 0x00022F53
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._replayLogic = base.Mission.GetMissionBehavior<ReplayMissionView>();
			this._replayLogic.OverrideInput(true);
			if (!MBCommon.IsPaused)
			{
				this._replayLogic.Pause();
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00024D8C File Offset: 0x00022F8C
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._frameSkip && !MBCommon.IsPaused)
			{
				if (!this._isRendered)
				{
					this._isRendered = true;
					return;
				}
				this._replayLogic.Pause();
				this._frameSkip = false;
			}
			if (this.RenderActive)
			{
				this.SaveScreenshot();
				if (!base.Mission.Recorder.IsEndOfRecord())
				{
					KeyValuePair<float, MatrixFrame> previousKey = this.PreviousKey;
					KeyValuePair<float, MatrixFrame> nextKey = this.NextKey;
					this._replayLogic.Resume();
					if (nextKey.Key >= 0f)
					{
						for (int i = 0; i < this._cameraKeys.Count; i++)
						{
							if (previousKey.Key == this._cameraKeys.ElementAt(i).Key)
							{
								float num = nextKey.Key - previousKey.Key;
								float num2 = (this.ReplayTime - previousKey.Key) / num;
								int count = this._cameraKeys[previousKey.Key].Count;
								MatrixFrame frame;
								if (this._lastUsedIndex != i && count > 1)
								{
									frame = this._cameraKeys[previousKey.Key][count - 1];
								}
								else
								{
									frame = new MatrixFrame
									{
										origin = this._path.GetHermiteFrameForDt(num2, i).origin
									};
									Vec3 s = previousKey.Value.rotation.s * (1f - num2) + nextKey.Value.rotation.s * num2;
									Vec3 u = previousKey.Value.rotation.u * (1f - num2) + nextKey.Value.rotation.u * num2;
									Vec3 f = previousKey.Value.rotation.f * (1f - num2) + nextKey.Value.rotation.f * num2;
									frame.rotation.s = s;
									frame.rotation.u = u;
									frame.rotation.f = f;
								}
								frame.rotation.s.Normalize();
								frame.rotation.u.Normalize();
								frame.rotation.f.Normalize();
								frame.rotation.Orthonormalize();
								base.MissionScreen.CustomCamera.Frame = frame;
								this._lastUsedIndex = i;
								return;
							}
						}
						return;
					}
					if (previousKey.Key >= 0f)
					{
						int count2 = this._cameraKeys[previousKey.Key].Count;
						if (count2 > 1)
						{
							MatrixFrame frame2 = this._cameraKeys[previousKey.Key][count2 - 1];
							frame2.rotation.s.Normalize();
							frame2.rotation.u.Normalize();
							frame2.rotation.f.Normalize();
							frame2.rotation.Orthonormalize();
							base.MissionScreen.CustomCamera.Frame = frame2;
							return;
						}
					}
				}
				else
				{
					MBDebug.Print("All images are saved.", 0, Debug.DebugColor.DarkCyan, 64UL);
					this.RenderActive = false;
					this._replayLogic.ResetReplay();
					this._replayTimeDiff = base.Mission.CurrentTime;
					base.MissionScreen.CustomCamera = null;
					this._replayLogic.Pause();
					this.SaveScreenshots = false;
					this._ssNum = 0;
				}
				return;
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0002512C File Offset: 0x0002332C
		private void InsertCamKey()
		{
			float replayTime = this.ReplayTime;
			MatrixFrame frame = this.MissionCamera.Frame;
			int num = 0;
			if (this._cameraKeys.ContainsKey(replayTime))
			{
				num = this._cameraKeys[replayTime].Count;
				this._cameraKeys[replayTime].Add(num, frame);
			}
			else
			{
				this._cameraKeys.Add(replayTime, new SortedDictionary<int, MatrixFrame>
				{
					{
						num,
						frame
					}
				});
			}
			MBDebug.Print(string.Concat(new object[]
			{
				"Keyframe to \"",
				replayTime,
				"\" has been inserted with the index: ",
				num,
				".\n"
			}), 0, Debug.DebugColor.Green, 64UL);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000251DB File Offset: 0x000233DB
		private void MoveToNextFrame()
		{
			this._replayLogic.FastForward(0.016666668f);
			this._replayLogic.Resume();
			this._frameSkip = true;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00025200 File Offset: 0x00023400
		private void GoToKey(float keyTime)
		{
			if (keyTime < 0f || !this._cameraKeys.ContainsKey(keyTime) || keyTime == this.ReplayTime)
			{
				return;
			}
			MatrixFrame frame;
			if (keyTime < this.ReplayTime)
			{
				frame = this._cameraKeys[keyTime][this._cameraKeys[keyTime].Count - 1];
				this._replayLogic.Rewind(this.ReplayTime - keyTime);
				this._replayTimeDiff = base.Mission.CurrentTime;
			}
			else
			{
				frame = this._cameraKeys[keyTime][0];
				this._replayLogic.FastForward(keyTime - this.ReplayTime);
			}
			this.MissionCamera.Frame = frame;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000252B4 File Offset: 0x000234B4
		private void SetPath()
		{
			if (base.Mission.Scene.GetPathWithName("CameraPath") != null)
			{
				base.Mission.Scene.DeletePathWithName("CameraPath");
			}
			base.Mission.Scene.AddPath("CameraPath");
			foreach (KeyValuePair<float, SortedDictionary<int, MatrixFrame>> keyValuePair in this._cameraKeys)
			{
				base.Mission.Scene.AddPathPoint("CameraPath", keyValuePair.Value[0]);
			}
			this._path = base.Mission.Scene.GetPathWithName("CameraPath");
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00025384 File Offset: 0x00023584
		private void Render(bool saveScreenshots = false)
		{
			if (!this._cameraKeys.ContainsKey(0f))
			{
				this._cameraKeys.Add(0f, new SortedDictionary<int, MatrixFrame>
				{
					{
						0,
						this.MissionCamera.Frame
					}
				});
			}
			else
			{
				this._cameraKeys[0f] = new SortedDictionary<int, MatrixFrame>
				{
					{
						0,
						this.MissionCamera.Frame
					}
				};
			}
			this._replayLogic.ResetReplay();
			this._replayLogic.Pause();
			this._replayTimeDiff = base.Mission.CurrentTime;
			this.SetPath();
			this.SaveScreenshots = saveScreenshots;
			this.RenderActive = true;
			this._lastUsedIndex = 0;
			base.MissionScreen.CustomCamera = base.MissionScreen.CombatCamera;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0002544C File Offset: 0x0002364C
		private void SaveScreenshot()
		{
			if (!this.SaveScreenshots)
			{
				return;
			}
			if (string.IsNullOrEmpty(this._directoryPath.Path))
			{
				PlatformDirectoryPath path = new PlatformDirectoryPath(PlatformFileType.User, "Captures");
				string str = "Cap_" + string.Format("{0:yyyy-MM-dd_hh-mm-ss-tt}", DateTime.Now);
				this._directoryPath = path + str;
			}
			Utilities.TakeScreenshot(new PlatformFilePath(this._directoryPath, "time_" + string.Format("{0:000000}", this._ssNum) + ".bmp"));
			this._ssNum++;
		}

		// Token: 0x040002C8 RID: 712
		private ReplayMissionView _replayLogic;

		// Token: 0x040002C9 RID: 713
		private bool _renderActive;

		// Token: 0x040002CA RID: 714
		public const float CaptureFrameRate = 60f;

		// Token: 0x040002CB RID: 715
		private float _replayTimeDiff;

		// Token: 0x040002CC RID: 716
		private bool _frameSkip;

		// Token: 0x040002CD RID: 717
		private Path _path;

		// Token: 0x040002CE RID: 718
		private PlatformDirectoryPath _directoryPath;

		// Token: 0x040002CF RID: 719
		private bool _saveScreenshots;

		// Token: 0x040002D0 RID: 720
		private readonly KeyValuePair<float, MatrixFrame> _invalid = new KeyValuePair<float, MatrixFrame>(-1f, default(MatrixFrame));

		// Token: 0x040002D1 RID: 721
		private SortedDictionary<float, SortedDictionary<int, MatrixFrame>> _cameraKeys;

		// Token: 0x040002D2 RID: 722
		private bool _isRendered;

		// Token: 0x040002D3 RID: 723
		private int _lastUsedIndex;

		// Token: 0x040002D4 RID: 724
		private int _ssNum;
	}
}
