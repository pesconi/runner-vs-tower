<#
RT-9a: builds the Play bundle (AAB) signed with YOUR upload key, for the RT-9b upload. Run it yourself in PowerShell
(the AI never runs it and never sees the passwords):

    powershell -ExecutionPolicy Bypass -File Tools\store\build-signed-aab.ps1 -Keystore C:\Users\<you>\keys\gigabolt-upload.jks

It asks for the two passwords without showing them, passes them to this one Unity build only (process environment,
cleared at the end; nothing is written to the repository or to ProjectSettings: see ClaybreakBuild.UploadKeyScope),
builds C:\temp\rt9b\Gigabolt-<version>-<code>.aab and prints the certificate of the key that signed it (the SHA-1 is
the upload key's: the Firebase key restriction needs it next to the app signing key's SHA-1 from the Play Console).
Close the Unity Editor of this project first.
#>
param(
    [Parameter(Mandatory = $true)][string]$Keystore,
    [string]$Alias = "upload",
    [string]$OutDir = "C:\temp\rt9b",
    [string]$Unity = "C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe"
)
$ErrorActionPreference = "Stop"
$project = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
# The build, the password handling and the clean-up are the kit's (studiokit Tools~\store\signed-aab.ps1, K.v4e):
# the repositories sit side by side. This script keeps only this game's values.
$kit = Join-Path $project "..\studiokit\com.jungledegree.studiokit\Tools~\store\signed-aab.ps1"
if (-not (Test-Path $kit -PathType Leaf)) { throw "The kit's script was not found: $kit (the studiokit repository must sit beside this one)." }

# Growth plan F9 = B: the interstitial is on, so the store bundle needs its AdMob unit in the private IDs file (outside
# the repository). Checked here first, so a missing unit stops before the passwords and the build; the build checks
# the IDs fully again (ClaybreakAdMob.Load).
$ids = $env:CLAYBREAK_ADMOB_IDS
if (-not $ids) { $ids = Join-Path $project "..\_privado\runner-vs-tower\admob-ids.json" }
if (-not (Test-Path $ids -PathType Leaf)) { throw "The AdMob IDs file was not found: $ids (docs/store/passo-a-passo-console.md, step 4)." }
$idsJson = Get-Content -Raw $ids | ConvertFrom-Json
if (-not $idsJson.interstitialAdUnitId) {
    throw "The interstitial is on (growth plan F9 = B), but $ids has no interstitialAdUnitId. Create the interstitial unit in AdMob and add its ID to that file (docs/store/passo-a-passo-crescimento.md)."
}

# The build always rewrites these four files (render settings, resolver list, keystore name): the ones that have no
# change of yours now are put back as committed at the end, so the build leaves the repository as it found it.
$buildTouched = @("Assets/Settings/Mobile_RPAsset.asset", "Assets/Settings/UniversalRenderPipelineGlobalSettings.asset",
    "ProjectSettings/AndroidResolverDependencies.xml", "ProjectSettings/ProjectSettings.asset")

& $kit -Project $project -Keystore $Keystore -Alias $Alias -OutDir $OutDir -Unity $Unity -Name "Gigabolt" `
    -BuildMethod "Claybreak.Editor.ClaybreakBuild.BuildAndroidAndQuit" -OutputArgument "-claybreakAab" `
    -EnvPrefix "CLAYBREAK" -PassMarker "[ClaybreakBuild] PASS" -BuildTouched $buildTouched
