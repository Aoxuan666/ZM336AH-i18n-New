using System;
using Seprays.Model.Localization;

namespace Seprays.Model
{
    /// <summary>
    /// SystemParam 辅助工具类（承载刃长查询/写入与激光作业高度计算等业务逻辑，保持 SystemParam 纯数据定义）
    /// </summary>
    public static class SystemParamHelper
    {
        /// <summary>
        /// 支持的铣刀直径列表(mm)
        /// </summary>
        public static readonly float[] StandardCutterDiameters = new float[]
        {
            0.5f, 0.8f, 1.0f, 1.2f, 1.5f, 1.6f, 1.8f, 2.0f, 2.5f
        };

        /// <summary>
        /// 按铣刀直径(mm)查询对应的刃长设定(mm)
        /// </summary>
        public static float GetCutterBladeLength(SystemParam param, float diameter)
        {
            if (param == null) return 0f;
            if (Math.Abs(diameter - 0.5f) < 0.01f) return param.CutterBladeLength_0_5;
            if (Math.Abs(diameter - 0.8f) < 0.01f) return param.CutterBladeLength_0_8;
            if (Math.Abs(diameter - 1.0f) < 0.01f) return param.CutterBladeLength_1_0;
            if (Math.Abs(diameter - 1.2f) < 0.01f) return param.CutterBladeLength_1_2;
            if (Math.Abs(diameter - 1.5f) < 0.01f) return param.CutterBladeLength_1_5;
            if (Math.Abs(diameter - 1.6f) < 0.01f) return param.CutterBladeLength_1_6;
            if (Math.Abs(diameter - 1.8f) < 0.01f) return param.CutterBladeLength_1_8;
            if (Math.Abs(diameter - 2.0f) < 0.01f) return param.CutterBladeLength_2_0;
            if (Math.Abs(diameter - 2.5f) < 0.01f) return param.CutterBladeLength_2_5;
            return 0f;
        }

        /// <summary>
        /// 按铣刀直径(mm)写入对应的刃长设定(mm)
        /// </summary>
        public static void SetCutterBladeLength(SystemParam param, float diameter, float bladeLength)
        {
            if (param == null) return;
            if (Math.Abs(diameter - 0.5f) < 0.01f) param.CutterBladeLength_0_5 = bladeLength;
            else if (Math.Abs(diameter - 0.8f) < 0.01f) param.CutterBladeLength_0_8 = bladeLength;
            else if (Math.Abs(diameter - 1.0f) < 0.01f) param.CutterBladeLength_1_0 = bladeLength;
            else if (Math.Abs(diameter - 1.2f) < 0.01f) param.CutterBladeLength_1_2 = bladeLength;
            else if (Math.Abs(diameter - 1.5f) < 0.01f) param.CutterBladeLength_1_5 = bladeLength;
            else if (Math.Abs(diameter - 1.6f) < 0.01f) param.CutterBladeLength_1_6 = bladeLength;
            else if (Math.Abs(diameter - 1.8f) < 0.01f) param.CutterBladeLength_1_8 = bladeLength;
            else if (Math.Abs(diameter - 2.0f) < 0.01f) param.CutterBladeLength_2_0 = bladeLength;
            else if (Math.Abs(diameter - 2.5f) < 0.01f) param.CutterBladeLength_2_5 = bladeLength;
        }

        /// <summary>
        /// 获取指定平台的激光测高解析度(mm/AD)
        /// </summary>
        public static float GetLaserResolution(SystemParam param, int platName)
        {
            if (param == null) return 0f;
            if (param.spindlesType == SpindlesType.DoubleCutter && param.LaserLocationZ && platName == 2 && param.LaserResolution2 != 0f)
            {
                return param.LaserResolution2;
            }
            return param.Resolution;
        }

        /// <summary>
        /// 设置指定平台的激光测高解析度(mm/AD)
        /// </summary>
        public static void SetLaserResolution(SystemParam param, int platName, float resolution)
        {
            if (param == null) return;
            if (param.spindlesType == SpindlesType.DoubleCutter && param.LaserLocationZ && platName == 2)
            {
                param.LaserResolution2 = resolution;
                param.LaserResolution2Calibrated = true;
            }
            else
            {
                param.Resolution = resolution;
                param.LaserResolutionCalibrated = true;
            }
        }

        /// <summary>
        /// 检查指定平台的激光作业高度标准参数是否全部设定完成
        /// </summary>
        public static bool IsLaserWorkHeightReady(SystemParam param, int platName, out string missingItemKey)
        {
            missingItemKey = string.Empty;
            if (param == null)
            {
                missingItemKey = Lang.T("测高解析度");
                return false;
            }

            float res = GetLaserResolution(param, platName);
            if (float.IsNaN(res) || float.IsInfinity(res) || Math.Abs(res) < 1e-9f)
            {
                missingItemKey = Lang.T("测高解析度");
                return false;
            }

            bool isRight = (platName == 2);
            bool baseLaserSet = isRight ? param.RightLaserWorkHeightBaseLaserSet : param.LeftLaserWorkHeightBaseLaserSet;
            if (!baseLaserSet)
            {
                missingItemKey = Lang.T("当前平台测量高度基准值(激光)");
                return false;
            }

            bool baseCutterSet = isRight ? param.RightLaserWorkHeightBaseCutterSet : param.LeftLaserWorkHeightBaseCutterSet;
            if (!baseCutterSet)
            {
                missingItemKey = Lang.T("基准铣刀高度");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 根据当前激光测量值与标准标定参数直接计算作业高度(mm)
        /// </summary>
        /// <remarks>
        /// Z轴坐标系约定：Z=0位于顶部，向下移动Z增大(+)。
        /// 解析度定义：Resolution = deltaZ / (AD_after - AD_before)，其中deltaZ为Z轴向下移动量(mm)。
        /// 当待测PCB表面相对基准面更高Δh(&gt;0)时，表面更靠近激光头，等效于Z向下靠近Δh，
        /// 因此 (currentAD - baseAD) * Resolution = Δh + (currentMeasureZ - baseMeasureZ)，
        /// 故 Δh = (currentAD - baseAD) * Resolution - (currentMeasureZ - baseMeasureZ)，
        /// 作业高度 WorkingHeight = baseCutterZ - Δh。
        /// </remarks>
        public static bool TryCalculateLaserWorkingHeight(
            SystemParam param,
            int platName,
            float currentLaserAD,
            float currentMeasureZ,
            out float workingHeight,
            out float heightDiffMm,
            out string missingItemKey)
        {
            workingHeight = 0f;
            heightDiffMm = 0f;
            if (!IsLaserWorkHeightReady(param, platName, out missingItemKey))
            {
                return false;
            }

            bool isRight = (platName == 2);
            float resolution = GetLaserResolution(param, platName);
            float baseAD = isRight ? param.RightLaserWorkHeightBaseAD : param.LeftLaserWorkHeightBaseAD;
            float baseMeasureZ = isRight ? param.RightLaserWorkHeightBaseMeasureZ : param.LeftLaserWorkHeightBaseMeasureZ;
            float baseCutterZ = isRight ? param.RightLaserWorkHeightBaseCutterZ : param.LeftLaserWorkHeightBaseCutterZ;

            heightDiffMm = (currentLaserAD - baseAD) * resolution - (currentMeasureZ - baseMeasureZ);
            workingHeight = baseCutterZ - heightDiffMm;

            if (float.IsNaN(workingHeight) || float.IsInfinity(workingHeight))
            {
                missingItemKey = Lang.T("测高解析度");
                workingHeight = 0f;
                heightDiffMm = 0f;
                return false;
            }

            return true;
        }
    }
}
