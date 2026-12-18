param([string]$OutputDir = "$PSScriptRoot\..\ZMSYSTEM\bin\x64\Debug")
$ErrorActionPreference = 'Stop'
$dir = (Resolve-Path -LiteralPath $OutputDir).Path
[void][Reflection.Assembly]::LoadFrom((Join-Path $dir "Seprays.Model.dll"))
$app = [Reflection.Assembly]::LoadFrom((Join-Path $dir "ZMQX.exe"))
$lang = [Seprays.Model.Localization.Lang]
$culture = [Globalization.CultureInfo]::CurrentCulture.Name
$keys = '第二块产品入料完成','偏差超限','左平台等待右平台Mark识别释放超时(30s)','基准铣刀高度','MessageBox|重试'
$codes = @(Get-ChildItem "$PSScriptRoot\..\ZMSYSTEM\Languages" -Filter '*.json' | ForEach-Object BaseName)
if ($codes.Count -ne 13) {throw 'Expected 13 external language packs'}
foreach ($mode in 'embedded','external') {
    if ($mode -eq 'embedded') {
        $lang::Initialize((Join-Path $dir ([Guid]::NewGuid().ToString())), 'zh-CN', $app)
    } else {
        foreach ($code in $codes) {
            $copy = Join-Path $dir "Languages\$code.json"
            $src = Join-Path $PSScriptRoot "..\ZMSYSTEM\Languages\$code.json"
            if ((Get-FileHash $copy).Hash -ne (Get-FileHash $src).Hash) {throw "Output pack mismatch $code"}
        }
        $lang::Initialize((Join-Path $dir 'Languages'), 'zh-CN', $app)
    }
    foreach ($code in $codes) {
        if (!$lang::Switch($code) -or $lang::CurrentCode -ne $code) {throw "Failed to switch to $code"}
        $source = Get-Content -LiteralPath "$PSScriptRoot\..\ZMSYSTEM\Languages\$code.json" -Raw -Encoding UTF8 | ConvertFrom-Json -AsHashtable
        foreach ($key in $keys) {
            if ($lang::T($key) -cne $source.translations[$key]) {throw "Translation mismatch ($mode, $code) $key"}
        }
        $fmt = '阻挡气缸:io {0},value {1}'
        if ($lang::F($fmt, [object[]]@(17, 5)) -cne ($source.translations[$fmt] -f 17,5)) {throw "Format error $code"}
        if ([Globalization.CultureInfo]::CurrentCulture.Name -ne $culture) {throw 'Culture changed'}
    }
    if (!$lang::Switch('zh-CN') -or $lang::T($keys[0]) -cne $keys[0]) {throw 'Chinese fallback failed'}
    Write-Output "$mode OK ($($codes.Count) languages + zh-CN)"
}
