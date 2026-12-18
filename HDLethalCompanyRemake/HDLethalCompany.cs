using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using GameNetcodeStuff;
using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using HDLethalCompany.Patch;

namespace HDLethalCompany
{
    [BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Ver)]
    public class HDLethalCompanyInitialization : BaseUnityPlugin
    {
        //Configuration Entrys
        private static ConfigEntry<float>
            config_ResMult;

        private static ConfigEntry<bool>
            config_EnablePostProcessing,
            config_EnableFog,
            config_EnableAntialiasing,
            config_EnableResolution,
            config_EnableFoliage;

        private static ConfigEntry<int>
            config_FogQuality,
            config_TextureQuality,
            config_LOD,
            config_ShadowmapQuality;

        private Harmony _harmony;

        private void Awake()
        {
            Logger.LogInfo(PluginInfo.Guid + " loaded");

            ConfigFile();

            _harmony = new Harmony(PluginInfo.Guid);
            _harmony.PatchAll(typeof(GraphicsPatch));

            GraphicsPatch.Initialize();
        }

        private void OnDestroy()
        {
            try
            {
                GraphicsPatch.Cleanup();
                if (_harmony != null)
                {
                    _harmony.UnpatchSelf();
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: OnDestroy error: " + e);
            }
        }

        private void ConfigFile()
        {
            //Setup Config File
            #region
            config_ResMult = Config.Bind("RESOLUTION", "Value", 2.233f, "Resolution Scale Multiplier - <EXAMPLES -> | 1.000 = 860x520p | 2.233 =~ 1920x1080p | 2.977 = 2560x1440p | 4.465 = 3840x2060p >\n分辨率缩放倍数 - <示例 -> | 1.000 = 860x520p / 原版 | 2.233 =~ 1920x1080p / 默认 | 2.977 = 2560x1440p | 4.465 = 3840x2060p >");
            config_EnableResolution = Config.Bind("RESOLUTION", "EnableRes", true, "Resolution Fix - In case you wanna use another resolution mod or apply any widescreen mod while keeping the graphics settings\n分辨率修复 / 分辨率缩放开关 - 如果你想使用其他分辨率 mod 或宽屏 mod，同时保留本 mod 的画质设置，请设为 false");
            config_EnableAntialiasing = Config.Bind("EFFECTS", "EnableAA", false, "Anti-Aliasing (Unity's SMAA)\n抗锯齿 - 启用 Unity SMAA / 子像素形态学抗锯齿");
            config_EnablePostProcessing = Config.Bind("EFFECTS", "EnablePP", true, "Post-Processing (HDRP CustomPass only - game Volume post-processing is independent)\n后处理 - 仅控制 HDRP CustomPass / 自定义通道；游戏自身的 Volume 后处理独立控制");
            config_TextureQuality = Config.Bind("EFFECTS", "TextureQuality", 3, "Texture Resolution Quality - <PRESETS -> | 0 = VERY LOW (1/8) | 1 = LOW (1/4) | 2 = MEDIUM (1/2) | 3 = HIGH (1/1 VANILLA) >\n贴图分辨率质量 - <预设 -> | 0 = VERY LOW / 极低（1/8） | 1 = LOW / 低（1/4） | 2 = MEDIUM / 中（1/2） | 3 = HIGH / 高（1/1 原版） >");
            config_FogQuality = Config.Bind("EFFECTS", "FogQuality", 1, "Volumetric Fog Quality - <PRESETS -> | 0 = VERY LOW | 1 = VANILLA FOG | 2 = MEDIUM | 3 = HIGH >\n体积雾质量 - <预设 -> | 0 = VERY LOW / 极低 | 1 = VANILLA FOG / 原版雾 | 2 = MEDIUM / 中 | 3 = HIGH / 高 >");
            config_EnableFog = Config.Bind("EFFECTS", "EnableFOG", true, "Volumetric Fog Toggle - Use this as a last resource in case lowering the fog quality is not enough to get decent performance\n体积雾开关 - 如果降低雾质量后性能仍不够理想，可关闭此项作为最后手段");
            config_LOD = Config.Bind("EFFECTS", "LOD", 1, "Level Of Detail - <PRESETS -> | 0 = LOW (HALF DISTANCE) | 1 = VANILLA | 2 = HIGH (TWICE THE DISTANCE) >\n细节层级（LOD） - <预设 -> | 0 = LOW / 低（一半距离） | 1 = VANILLA / 原版 | 2 = HIGH / 高（两倍距离） >");
            config_ShadowmapQuality = Config.Bind("EFFECTS", "ShadowQuality", 3, "Shadows Resolution - <PRESETS -> 0 = VERY LOW (SHADOWS DISABLED)| 1 = LOW (256) | 2 = MEDIUM (1024) | 3 = VANILLA (2048) > - Shadowmap max resolution\n阴影分辨率 - <预设 -> 0 = VERY LOW / 极低（关闭阴影） | 1 = LOW / 低（256） | 2 = MEDIUM / 中（1024） | 3 = VANILLA / 原版（2048） > - 阴影图最大分辨率");
            config_EnableFoliage = Config.Bind("EFFECTS", "EnableF", true, "Foliage Toggle - If the game camera should or not render bushes/grass (trees won't be affected)\n植被开关 - 控制游戏相机是否渲染灌木/草丛（树木不受影响）");
            #endregion

            //Load Config File
            #region
            GraphicsPatch.m_enableFoliage = config_EnableFoliage.Value;
            GraphicsPatch.m_enableResolutionFix = config_EnableResolution.Value;
            GraphicsPatch.m_setShadowQuality = config_ShadowmapQuality.Value;
            GraphicsPatch.m_setLOD = config_LOD.Value;
            GraphicsPatch.m_setTextureResolution = config_TextureQuality.Value;
            GraphicsPatch.m_setFogQuality = config_FogQuality.Value;
            GraphicsPatch.multiplier = config_ResMult.Value;
            GraphicsPatch.m_widthResolution = 860 * config_ResMult.Value;
            GraphicsPatch.m_heightResolution = 520 * config_ResMult.Value;
            GraphicsPatch.m_enableAntiAliasing = config_EnableAntialiasing.Value;
            GraphicsPatch.m_enableFog = config_EnableFog.Value;
            GraphicsPatch.m_enablePostProcessing = config_EnablePostProcessing.Value;
            #endregion
        }
    }

    public static class PluginInfo
    {
        public const string
            Guid = "HDLethalCompany",
            Name = "HDLethalCompany-Fix",
            Ver = "1.5.7";
    }
}

namespace HDLethalCompany.Patch
{
    internal static class GraphicsPatch
    {
        //Graphics Settings
        public static bool
            m_enablePostProcessing,
            m_enableFog,
            m_enableAntiAliasing,
            m_enableResolutionFix,
            m_enableFoliage = true;

        public static int
            m_setFogQuality,
            m_setTextureResolution,
            m_setLOD,
            m_setShadowQuality;

        //Resolution
        public static float
            multiplier,
            m_widthResolution,
            m_heightResolution;

        private class CameraSnapshot
        {
            public bool customRenderingSettings;
            public FrameSettingsOverrideMask overrideMask;
            public FrameSettings frameSettings;
            public HDAdditionalCameraData.AntialiasingMode antialiasing;
            public HDAdditionalCameraData.SMAAQualityLevel smaaQuality;
            public int cullingMask;
            public float farClipPlane;
        }

        private class FogSnapshot
        {
            public int qualityValue;
            public bool qualityOverrideState;
            public float budgetValue;
            public bool budgetOverrideState;
            public float depthRatioValue;
            public bool depthRatioOverrideState;
        }

        private static readonly Dictionary<int, CameraSnapshot> cameraSnapshots = new Dictionary<int, CameraSnapshot>();
        private static readonly Dictionary<int, FogSnapshot> fogSnapshots = new Dictionary<int, FogSnapshot>();
        private static readonly FieldInfo fogBudgetField =
            typeof(Fog).GetField("m_VolumetricFogBudget", BindingFlags.Instance | BindingFlags.NonPublic);

        private static HDRenderPipelineAsset vanillaPipelineAsset;
        private static HDRenderPipelineAsset clonedPipelineAsset;
        private static int clonedShadowQuality = -1;

        public static void Initialize()
        {
            try
            {
                CaptureVanillaPipeline();
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: Initialize error: " + e);
            }
        }

        public static void Cleanup()
        {
            try
            {
                RestoreVanillaPipeline();
                cameraSnapshots.Clear();
                fogSnapshots.Clear();
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: Cleanup error: " + e);
            }
        }

        public static void ApplyAllSettings(Camera gameplayCamera = null)
        {
            ApplyResolutionFix(null, gameplayCamera);
            SetTextureQuality();
            ApplyShadowPipeline();
            ApplyAllCameras();
            SetFogQuality();
        }

        private static void CaptureVanillaPipeline()
        {
            try
            {
                HDRenderPipelineAsset candidate = GraphicsSettings.defaultRenderPipeline as HDRenderPipelineAsset;
                if (candidate == null)
                {
                    candidate = GraphicsSettings.currentRenderPipeline as HDRenderPipelineAsset;
                }
                if (candidate == null)
                {
                    candidate = QualitySettings.renderPipeline as HDRenderPipelineAsset;
                }
                if (candidate != null && !ReferenceEquals(candidate, clonedPipelineAsset))
                {
                    vanillaPipelineAsset = candidate;
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: CaptureVanillaPipeline error: " + e);
            }
        }

        private static void ApplyShadowPipeline()
        {
            try
            {
                if (m_setShadowQuality != 1 && m_setShadowQuality != 2)
                {
                    RestoreVanillaPipeline();
                    return;
                }

                CaptureVanillaPipeline();
                if (vanillaPipelineAsset == null)
                {
                    Debug.LogError("HDLethalCompany: Vanilla HDRP pipeline asset was not found.");
                    return;
                }

                if (clonedPipelineAsset != null
                    && clonedShadowQuality == m_setShadowQuality
                    && ReferenceEquals(QualitySettings.renderPipeline, clonedPipelineAsset))
                {
                    return;
                }

                HDRenderPipelineAsset clone = UnityEngine.Object.Instantiate<HDRenderPipelineAsset>(vanillaPipelineAsset);
                if (clone == null)
                {
                    Debug.LogError("HDLethalCompany: Failed to clone HDRP pipeline asset.");
                    return;
                }

                RenderPipelineSettings settings = clone.currentPlatformRenderPipelineSettings;
                HDShadowInitParameters shadow = settings.hdShadowInitParams;

                if (m_setShadowQuality == 1)
                {
                    shadow.maxShadowRequests = 110;
                    shadow.directionalShadowsDepthBits = DepthBits.Depth16;
                    shadow.punctualLightShadowAtlas.shadowAtlasResolution = 2048;
                    shadow.punctualLightShadowAtlas.shadowAtlasDepthBits = DepthBits.Depth16;
                    shadow.areaLightShadowAtlas.shadowAtlasResolution = 2048;
                    shadow.areaLightShadowAtlas.shadowAtlasDepthBits = DepthBits.Depth16;
                    shadow.cachedPunctualLightShadowAtlas = 1024;
                    shadow.cachedAreaLightShadowAtlas = 512;
                    shadow.maxDirectionalShadowMapResolution = 256;
                    shadow.maxPunctualShadowMapResolution = 256;
                    shadow.maxAreaShadowMapResolution = 128;

                    GlobalLightLoopSettings lightLoop = settings.lightLoopSettings;
                    lightLoop.maxLocalVolumetricFogOnScreen = 70;
                    settings.lightLoopSettings = lightLoop;
                }
                else
                {
                    shadow.maxShadowRequests = 128;
                    shadow.directionalShadowsDepthBits = DepthBits.Depth32;
                    shadow.punctualLightShadowAtlas.shadowAtlasResolution = 4096;
                    shadow.punctualLightShadowAtlas.shadowAtlasDepthBits = DepthBits.Depth32;
                    shadow.areaLightShadowAtlas.shadowAtlasResolution = 4096;
                    shadow.areaLightShadowAtlas.shadowAtlasDepthBits = DepthBits.Depth32;
                    shadow.cachedPunctualLightShadowAtlas = 2048;
                    shadow.cachedAreaLightShadowAtlas = 1024;
                    shadow.maxDirectionalShadowMapResolution = 1024;
                    shadow.maxPunctualShadowMapResolution = 1024;
                    shadow.maxAreaShadowMapResolution = 1024;
                }

                settings.hdShadowInitParams = shadow;
                clone.currentPlatformRenderPipelineSettings = settings;

                HDRenderPipelineAsset oldClone = clonedPipelineAsset;
                clonedPipelineAsset = clone;
                clonedShadowQuality = m_setShadowQuality;
                QualitySettings.renderPipeline = clone;

                if (oldClone != null && !ReferenceEquals(oldClone, clone))
                {
                    UnityEngine.Object.Destroy(oldClone);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: ApplyShadowPipeline error: " + e);
            }
        }

        private static void RestoreVanillaPipeline()
        {
            try
            {
                if (clonedPipelineAsset == null)
                {
                    return;
                }

                if (vanillaPipelineAsset != null && ReferenceEquals(QualitySettings.renderPipeline, clonedPipelineAsset))
                {
                    QualitySettings.renderPipeline = vanillaPipelineAsset;
                }

                HDRenderPipelineAsset oldClone = clonedPipelineAsset;
                clonedPipelineAsset = null;
                clonedShadowQuality = -1;
                UnityEngine.Object.Destroy(oldClone);
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: RestoreVanillaPipeline error: " + e);
            }
        }

        private static void ApplyAllCameras()
        {
            try
            {
                UnityEngine.Object[] cameras = Resources.FindObjectsOfTypeAll(typeof(HDAdditionalCameraData));
                if (cameras == null)
                {
                    return;
                }

                for (int i = 0; i < cameras.Length; i++)
                {
                    HDAdditionalCameraData cameraData = cameras[i] as HDAdditionalCameraData;
                    if (cameraData != null)
                    {
                        ApplyCameraSettings(cameraData);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: ApplyAllCameras error: " + e);
            }
        }

        private static bool IsMapCamera(GameObject go)
        {
            try
            {
                if (go == null)
                {
                    return false;
                }
                if (go.name == "MapCamera")
                {
                    return true;
                }

                bool isMapTag = false;
                try
                {
                    isMapTag = go.CompareTag("MapCamera");
                }
                catch (Exception)
                {
                    isMapTag = false;
                }
                if (isMapTag)
                {
                    return true;
                }

                StartOfRound startOfRound = StartOfRound.Instance;
                if (startOfRound != null
                    && startOfRound.mapScreen != null
                    && startOfRound.mapScreen.mapCamera != null
                    && startOfRound.mapScreen.mapCamera.gameObject == go)
                {
                    return true;
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        private static void SetFrameField(HDAdditionalCameraData cameraData, FrameSettingsField field, bool enabled)
        {
            cameraData.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)(int)field] = true;
            cameraData.renderingPathCustomFrameSettings.SetEnabled(field, enabled);
        }

        private static void ApplyCameraSettings(HDAdditionalCameraData cameraData)
        {
            try
            {
                if (cameraData == null)
                {
                    return;
                }

                GameObject go = cameraData.gameObject;
                if (go == null || IsMapCamera(go))
                {
                    return;
                }

                Camera cam = cameraData.GetComponent<Camera>();
                if (cam == null)
                {
                    return;
                }

                int id = cameraData.GetInstanceID();
                if (!cameraSnapshots.ContainsKey(id))
                {
                    CameraSnapshot snapshot = new CameraSnapshot();
                    snapshot.customRenderingSettings = cameraData.customRenderingSettings;
                    snapshot.overrideMask = cameraData.renderingPathCustomFrameSettingsOverrideMask;
                    snapshot.frameSettings = cameraData.renderingPathCustomFrameSettings;
                    snapshot.antialiasing = cameraData.antialiasing;
                    snapshot.smaaQuality = cameraData.SMAAQuality;
                    snapshot.cullingMask = cam.cullingMask;
                    snapshot.farClipPlane = cam.farClipPlane;
                    cameraSnapshots[id] = snapshot;
                }

                cameraData.customRenderingSettings = true;

                SetFrameField(cameraData, FrameSettingsField.CustomPass, m_enablePostProcessing);
                SetFrameField(cameraData, FrameSettingsField.Volumetrics, m_enableFog);
                SetFrameField(cameraData, FrameSettingsField.ShadowMaps, m_setShadowQuality != 0);

                if (m_setLOD != 1)
                {
                    SetFrameField(cameraData, FrameSettingsField.LODBiasMode, true);
                    SetFrameField(cameraData, FrameSettingsField.LODBias, true);
                    cameraData.renderingPathCustomFrameSettings.lodBiasMode = LODBiasMode.OverrideQualitySettings;
                    cameraData.renderingPathCustomFrameSettings.lodBias = (m_setLOD == 0) ? 0.6f : 2.3f;

                    if (m_setLOD == 0 && cam.farClipPlane > 180f)
                    {
                        cam.farClipPlane = 170f;
                    }
                }

                if (!m_enableFoliage)
                {
                    int foliageLayer = LayerMask.NameToLayer("Foliage");
                    if (foliageLayer < 0)
                    {
                        foliageLayer = 10;
                    }
                    int cullingMask = cam.cullingMask;
                    cullingMask &= ~(1 << foliageLayer);
                    if (cullingMask != cam.cullingMask)
                    {
                        cam.cullingMask = cullingMask;
                    }
                }

                if (m_enableAntiAliasing)
                {
                    string goName = go.name;
                    if (goName != "SecurityCamera" && goName != "ShipCamera")
                    {
                        cameraData.antialiasing = HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                        cameraData.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.High;
                        SetFrameField(cameraData, FrameSettingsField.Antialiasing, true);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: ApplyCameraSettings error: " + e);
            }
        }

        private static VolumeParameter<float> GetFogBudgetParameter(Fog fog)
        {
            try
            {
                if (fog == null || fogBudgetField == null)
                {
                    return null;
                }
                return fogBudgetField.GetValue(fog) as VolumeParameter<float>;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static void ApplyFogQuality(Fog fog)
        {
            try
            {
                if (fog == null || fog.quality == null)
                {
                    return;
                }

                int id = fog.GetInstanceID();
                FogSnapshot snapshot;
                if (!fogSnapshots.TryGetValue(id, out snapshot))
                {
                    snapshot = new FogSnapshot();
                    snapshot.qualityValue = fog.quality.value;
                    snapshot.qualityOverrideState = fog.quality.overrideState;

                    VolumeParameter<float> budgetParam = GetFogBudgetParameter(fog);
                    if (budgetParam != null)
                    {
                        snapshot.budgetValue = budgetParam.value;
                        snapshot.budgetOverrideState = budgetParam.overrideState;
                    }

                    if (fog.m_ResolutionDepthRatio != null)
                    {
                        snapshot.depthRatioValue = fog.m_ResolutionDepthRatio.value;
                        snapshot.depthRatioOverrideState = fog.m_ResolutionDepthRatio.overrideState;
                    }

                    fogSnapshots[id] = snapshot;
                }

                if (m_setFogQuality == 1)
                {
                    fog.quality.value = snapshot.qualityValue;
                    fog.quality.overrideState = snapshot.qualityOverrideState;

                    VolumeParameter<float> budgetParam = GetFogBudgetParameter(fog);
                    if (budgetParam != null)
                    {
                        budgetParam.value = snapshot.budgetValue;
                        budgetParam.overrideState = snapshot.budgetOverrideState;
                    }

                    if (fog.m_ResolutionDepthRatio != null)
                    {
                        fog.m_ResolutionDepthRatio.value = snapshot.depthRatioValue;
                        fog.m_ResolutionDepthRatio.overrideState = snapshot.depthRatioOverrideState;
                    }
                    return;
                }

                float budget;
                float depthRatio;
                if (m_setFogQuality <= 0)
                {
                    budget = 0.05f;
                    depthRatio = 0.5f;
                }
                else if (m_setFogQuality == 2)
                {
                    budget = 0.333f;
                    depthRatio = 0.666f;
                }
                else
                {
                    budget = 0.666f;
                    depthRatio = 0.5f;
                }

                fog.quality.Override(3);

                VolumeParameter<float> budgetParameter = GetFogBudgetParameter(fog);
                if (budgetParameter != null)
                {
                    budgetParameter.overrideState = true;
                    budgetParameter.value = budget;
                }
                else
                {
                    fog.volumetricFogBudget = budget;
                }

                if (fog.m_ResolutionDepthRatio != null)
                {
                    fog.m_ResolutionDepthRatio.overrideState = true;
                    fog.m_ResolutionDepthRatio.value = depthRatio;
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: ApplyFogQuality error: " + e);
            }
        }

        private static void SetFogQuality()
        {
            try
            {
                UnityEngine.Object[] volumes = Resources.FindObjectsOfTypeAll(typeof(Volume));
                if (volumes == null || volumes.Length == 0)
                {
                    return;
                }

                for (int i = 0; i < volumes.Length; i++)
                {
                    Volume volume = volumes[i] as Volume;
                    if (volume == null)
                    {
                        continue;
                    }

                    VolumeProfile profile;
                    try
                    {
                        profile = volume.HasInstantiatedProfile() ? volume.profile : volume.sharedProfile;
                    }
                    catch (Exception)
                    {
                        profile = volume.sharedProfile;
                    }

                    if (profile == null)
                    {
                        continue;
                    }

                    Fog fog;
                    if (!profile.TryGet<Fog>(out fog) || fog == null)
                    {
                        continue;
                    }

                    ApplyFogQuality(fog);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: SetFogQuality error: " + e);
            }
        }

        private static void ApplyResolutionFix(RenderTexture texture = null, Camera fallbackCamera = null)
        {
            try
            {
                if (!m_enableResolutionFix || Mathf.Approximately(multiplier, 1f))
                {
                    return;
                }

                RenderTexture rt = texture;
                if (rt == null)
                {
                    IngamePlayerSettings settings = IngamePlayerSettings.Instance;
                    if (settings != null)
                    {
                        rt = settings.playerGameplayScreenTex;
                    }
                }
                if (rt == null && fallbackCamera != null)
                {
                    rt = fallbackCamera.targetTexture;
                }
                if (rt == null)
                {
                    StartOfRound startOfRound = StartOfRound.Instance;
                    if (startOfRound != null && startOfRound.activeCamera != null)
                    {
                        rt = startOfRound.activeCamera.targetTexture;
                    }
                }
                if (rt == null)
                {
                    return;
                }

                int newWidth = (int)Math.Round(m_widthResolution, 0);
                int newHeight = (int)Math.Round(m_heightResolution, 0);
                if (newWidth <= 0 || newHeight <= 0)
                {
                    return;
                }
                if (rt.width == newWidth && rt.height == newHeight)
                {
                    return;
                }

                rt.Release();
                rt.width = newWidth;
                rt.height = newHeight;
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: ApplyResolutionFix error: " + e);
            }
        }

        private static void SetTextureQuality()
        {
            try
            {
                QualitySettings.globalTextureMipmapLimit = Mathf.Clamp(3 - m_setTextureResolution, 0, 3);
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: SetTextureQuality error: " + e);
            }
        }

        private static void RemoveLodFromGameObject(string name)
        {
            try
            {
                UnityEngine.Object[] objects = Resources.FindObjectsOfTypeAll(typeof(LODGroup));
                if (objects == null)
                {
                    return;
                }

                for (int i = 0; i < objects.Length; i++)
                {
                    LODGroup lod = objects[i] as LODGroup;
                    if (lod == null || lod.gameObject == null)
                    {
                        continue;
                    }
                    if (lod.gameObject.name != name)
                    {
                        continue;
                    }
                    if (lod.enabled)
                    {
                        lod.enabled = false;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: RemoveLodFromGameObject error: " + e);
            }
        }

        [HarmonyPatch(typeof(PlayerControllerB), "Start")]
        [HarmonyPostfix]
        private static void PlayerControllerStartPostfix(PlayerControllerB __instance)
        {
            try
            {
                ApplyAllSettings(__instance != null ? __instance.gameplayCamera : null);
                if (m_setLOD == 0)
                {
                    RemoveLodFromGameObject("CatwalkStairs");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: PlayerControllerB.Start postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(StartOfRound), "Start")]
        [HarmonyPostfix]
        private static void StartOfRoundStartPostfix()
        {
            try
            {
                ApplyAllSettings(null);
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: StartOfRound.Start postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(StartOfRound), "SwitchCamera")]
        [HarmonyPostfix]
        private static void StartOfRoundSwitchCameraPostfix(Camera __0)
        {
            try
            {
                if (__0 != null)
                {
                    HDAdditionalCameraData cameraData = __0.GetComponent<HDAdditionalCameraData>();
                    if (cameraData != null)
                    {
                        ApplyCameraSettings(cameraData);
                    }
                    ApplyResolutionFix(null, __0);
                }
                ApplyShadowPipeline();
                SetFogQuality();
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: StartOfRound.SwitchCamera postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(StartOfRound), "ArriveAtLevel")]
        [HarmonyPostfix]
        private static void StartOfRoundArriveAtLevelPostfix()
        {
            try
            {
                ApplyAllSettings(null);
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: StartOfRound.ArriveAtLevel postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(RoundManager), "FinishGeneratingLevel")]
        [HarmonyPostfix]
        private static void RoundManagerFinishGeneratingLevelPostfix()
        {
            try
            {
                ApplyAllSettings(null);
                if (m_setLOD == 0)
                {
                    RemoveLodFromGameObject("CatwalkStairs");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: RoundManager.FinishGeneratingLevel postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(IngamePlayerSettings), "UpdateGameToMatchSettings")]
        [HarmonyPostfix]
        private static void UpdateGameToMatchSettingsPostfix(IngamePlayerSettings __instance)
        {
            try
            {
                RenderTexture rt = __instance != null ? __instance.playerGameplayScreenTex : null;
                ApplyResolutionFix(rt, null);
                ApplyAllCameras();
                ApplyShadowPipeline();
                SetFogQuality();
                SetTextureQuality();
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: IngamePlayerSettings.UpdateGameToMatchSettings postfix error: " + e);
            }
        }

        [HarmonyPatch(typeof(IngamePlayerSettings), "SetPixelResolution")]
        [HarmonyPostfix]
        private static void SetPixelResolutionPostfix(IngamePlayerSettings __instance)
        {
            try
            {
                RenderTexture rt = __instance != null ? __instance.playerGameplayScreenTex : null;
                ApplyResolutionFix(rt, null);
            }
            catch (Exception e)
            {
                Debug.LogError("HDLethalCompany: IngamePlayerSettings.SetPixelResolution postfix error: " + e);
            }
        }
    }
}
