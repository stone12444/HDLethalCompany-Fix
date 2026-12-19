# HDLethalCompany-Fix V1.5.8 - Sligili | CLIENT SIDE 🎈

## COMPATIBILITY ✅
HDLethalCompany-Fix updated for the current Lethal Company Steam installation:
- Steam buildid `22825947`, Unity `2022.3.62f2`, HDRP `14.0.12`, Mono
- BepInEx `5.4.23.x` (Harmony `2.9.0`)
- Fork repository: [HDLethalCompany-Fix](https://github.com/stone12444/HDLethalCompany-Fix)

> **Deployment note:** Only `HDLethalCompanyRemake.dll` is required in `BepInEx\plugins` (a prebuilt Release DLL is also available in this repository at `release/HDLethalCompanyRemake.dll`). The old external `HDLethalCompany/hdlethalcompany` AssetBundle is no longer needed; shadow quality is applied at runtime from the current game HDRP pipeline asset.

## AI DISCLOSURE 🤖
Parts of this repair package were created with the assistance of an **AI coding assistant (Generative AI)**, including:
- Compatibility repair code and refactoring for the current Lethal Company version
- Chinese translations and descriptions for configuration options
- Documentation updates (README / CHANGELOG)

The original HDLethalCompany mod and its design are by Sligili. The mod icon was provided by the package uploader.

## INSTALLATION 🛠
### Copy `HDLethalCompanyRemake.dll` into `BepInEx\plugins` (where `BepInEx` is installed for `Lethal Company.exe`). No additional AssetBundle folder is required.

## CONFIGURATION ⚙
### Open ```BepInEx/config/HDLethalCompany.cfg``` with a text editor.

📃*This mod maintains the vanilla rendering aspect ratio ***to avoid breaking any HUD elements***.  
Calculate the value equivalent to your desired resolution -> ```DesiredResolutionWidth/860```*

- **RESOLUTION FIX:** Set ```EnableRes``` to ```true``` or ```false``` - if false, disables my custom resolution method so you can use another resolution mod with a different solution like [this one](https://www.nexusmods.com/lethalcompany/mods/8) or use any WideScreen fix

- **RESOLUTION SCALE:** Set ```value``` to any number between ```1.000``` (*or lower*) - ```4.500``` (Current vanilla viewport/corner scan-node positioning handles arbitrary resolution multipliers; this mod no longer overrides `UpdateScanNodes`)
  - ***0.923*** -> ***800x480*** (*Increases performance*)
  - ***1.000*** -> ***860x520*** (*Vanilla resolution*)
  - ***1.488*** -> ***1280x720*** 
  - ***2.233*** -> ***1920x1080*** (*Default mod resolution*)
  - ***2.977*** -> ***2560x1440*** 
  - ***4.465*** -> ***3840x2060*** 

- **TEXTURE QUALITY:** Set ```TextureQuality``` to any of the following values ```0``` ```1``` ```2``` ```3``` - modifies texture resolution
  - ***0*** -> ***VERY LOW*** (*Eight resolution*)
  - ***1*** -> ***LOW*** (*Quarter resolution*)
  - ***2*** -> ***MEDIUM*** (*Half resolution*)
  - ***3*** -> ***HIGH*** (*Full resolution - Vanilla and default mod value*)

- **VOLUMETRIC FOG QUALITY:** Set ```FogQuality``` to any of the following values ```0``` ```1``` ```2``` ```3``` - modifies the volumetric fog budget
  - ***0*** -> ***VERY LOW*** (*Lower than the Vanilla preset, increases performance*)
  - ***1*** -> ***LOW*** (*Vanilla preset and the default mod value*)
  - ***2*** -> ***MEDIUM*** 
  - ***3*** -> ***HIGH*** (*Can really impact performance at high resolutions*)

- **LEVEL OF DETAIL:** Set ```LOD``` to any of the following values ```0``` ```1``` ```2``` - modifies the distance at which models decrease their poly count/disappear
  - ***0*** -> ***LOW*** (*half distance*)
  - ***1*** -> ***MEDIUM*** (*Vanilla distance - Default mod value*)
  - ***2*** -> ***HIGH*** (*Twice the distance*)

- **SHADOW QUALITY:** Set ```ShadowQuality``` to any of the following values ```0``` ```1``` ```2``` ```3``` - modifies the maximum resolution they can reach
  - ***0*** -> ***VERY LOW*** (*disables shadows*)
  - ***1*** -> ***LOW*** (*256 max resolution*)
  - ***2*** -> ***MEDIUM*** (*1024 max resolution*)
  - ***3*** -> ***HIGH*** (*2048 max resolution - Vanilla and default mod value*)

- **POST-PROCESSING:** Set ```EnablePP``` to ```true``` or ```false``` - if false, disables the HDRP CustomPass camera frame setting. Note: the game's Volume-based post-processing (gamma, motion blur, depth of field, screen filters, etc.) is independent and remains controlled by the game's own settings

- **VOLUMETRIC FOG:** Set ```EnableFOG``` to ```true``` or ```false``` - if false, disables the HDRP Volumetric Fog. **Use this as a last resource in case lowering the fog quality is not enough to get decent performance**

- **ANTI-ALIASING:** Set ```EnableAA``` to ```true``` or ```false``` - if true, enables built-in SMAA

- **FOLIAGE TOGGLE:** Set ```EnableF``` to ```true``` or ```false``` - if false, disables the "Foliage" layer (trees won't be affected, only most bushes and grass)

## CHANGELOG 🕗

- ***v1.5.8 (Fix):***
     - Removed plugin `OnDestroy` self-unpatch and cleanup (`UnpatchSelf` / `Cleanup`) to use the standard BepInEx 5 `Awake` plugin lifecycle
     - Added AI disclosure documentation and assembly metadata (`AI_Assisted_Creation`, `AI_Model_Vendor`)
     - Version bump to 1.5.8
- ***v1.5.7 (Fix):***
     - Updated compatibility for Lethal Company buildid 22825947 (Unity 2022.3.62f2 / HDRP 14.0.12 / BepInEx 5.4.23.x)
     - Scanner HUD now uses current vanilla viewport/corner positioning (`UpdateScanNodes` postfix removed)
     - Shadow quality uses a runtime clone of the current HDRP pipeline asset (VeryLow/Medium presets, no external AssetBundle required)
     - Fixed fog overrides, resolution hooks and LOD handling for the current game version
     - Added Chinese text to configuration option descriptions
     - Rebranded as HDLethalCompany-Fix
- ***v1.5.6:***
     - Medium and high fog quality settings now work again
- ***v1.5.5:***
     - Fixed black screen with lod 0 👉👈
- ***v1.5.4:***
     - LOD setting now decreases draw distance too
     - Holded a null exception when no volumes where found
- ***v1.5.3:***
     - Fixed dark radar, now fully compatible with [Minimap](https://thunderstore.io/c/lethal-company/p/Tyzeron/Minimap/)
     - Shadow quality default value wasn't supposed to be 2
- ***v1.5.2:***
     - Now fully compatible with [r2modman](https://thunderstore.io/c/lethal-company/p/ebkr/r2modman/) or any mod manager
- ***v1.5.1:***
     - Added a new parameter **Foliage**
     - Fog Quality won't be overridden by the weather system anymore
     - Fixed invisible stairs with LOD set to 0
     - Fixed some settings being reset after leaving a game and joining another
- ***v1.5.0:***
     - Added a new parameter **Resolution Fix**
     - Now the spectator camera gets all settings applied. Ship cameras only apply lower settings.
     - Removed LC_API dependency because of bugs
     - Tweaked the icon
- ***v1.4.1:***
     - Mod has a [GitHub](https://github.com/Sligili/HDLethalCompany) now
     - New icon
- ***v1.4.0:***
     - Added two new parameters **Level Of Detail** and **Shadow Quality**
     - LC_API now required
     - Texture Quality instructions now included
- ***v1.3.0:***
     - The scanner should work now
     - Added a new parameter **Texture Quality** 
     - The DLL has been renamed
- ***v1.2.0:***
     - SMAA actually works now (UwU)
     - Added a new parameter **Fog Quality** 
     - Now the resolution scale multiplier value can go up to ```4.500``` without breaking the scanner (too much)
- ***v1.1.2:*** 
     - Read Me formatting :P
- ***v1.1.1:*** 
     - Fixed some typos