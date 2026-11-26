<#
.SYNOPSIS
    Gera o pacote AAB assinado do Pro Orçamento (OrçaFácil) para a Google Play, já com a próxima versão.

.DESCRIPTION
    Só pede a senha do keystore. O resto é automático:

    - Versão: lê ApplicationVersion (versionCode) e ApplicationDisplayVersion (versão da loja) do OrcaFacil.csproj,
      soma 1 ao versionCode e ao último número da versão (1.0 -> 1.1, 1.0.1 -> 1.0.2) e compila com esses valores. Se o build
      der certo, grava a nova versão no csproj, para a próxima execução partir dela. Faça commit do csproj depois.
    - Keystore: usa %USERPROFILE%\minhachave.keystore (ou -Keystore). Ele precisa ficar FORA do repositório.
    - Alias: se o keystore tiver uma única chave, o script descobre o alias sozinho com o keytool (o que também
      valida a senha antes do build). Com mais de uma chave, informe -Alias.

    A senha não aparece na tela. Vai para o build via arquivo temporário (file:), porque o prefixo env: não
    funciona na assinatura de AAB; o arquivo é sobrescrito e apagado no fim.

    Na Google Play (assinatura de apps pelo Google), esta é a chave de UPLOAD; a chave que assina o app para os
    usuários fica com o Google. No primeiro envio, a Play Console registra esta chave como a de upload do app
    com.pitthan.orcafacil — depois disso só aceita pacotes assinados com ela. Guarde uma cópia do keystore e da
    senha em local seguro.

.EXAMPLE
    .\tools\build-aab.ps1

.EXAMPLE
    .\tools\build-aab.ps1 -VersionName 1.1.0
    Muda a versão da loja para 1.1.0 (o versionCode continua somando 1 sozinho).

.EXAMPLE
    .\tools\build-aab.ps1 -VersionCode 7
    Força o versionCode, por exemplo para alinhar com o último enviado à Google Play.
#>
param(
    [string] $Keystore = "$env:USERPROFILE\minhachave.keystore",
    # Opcional. Sem ele, o script usa o único alias do keystore (via keytool).
    [string] $Alias = "",
    # Opcional. Sem ele, usa o versionCode do csproj + 1. A Google Play recusa número repetido ou menor.
    [int] $VersionCode = 0,
    # Opcional. Sem ela, soma 1 ao último número da versão do csproj (1.0 -> 1.1, 1.0.1 -> 1.0.2).
    [string] $VersionName = "",
    [string] $OutDir = ""
)

$ErrorActionPreference = "Stop"
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$project = Join-Path $repoRoot "OrcaFacil\OrcaFacil.csproj"
if (-not $OutDir) { $OutDir = Join-Path $repoRoot "artifacts" }

# Versão atual gravada no csproj: @{ Code = 1; Name = "1.0" }
function Get-AppVersion([string] $csprojPath) {
    $text = [IO.File]::ReadAllText($csprojPath)
    $code = [regex]::Match($text, '<ApplicationVersion>\s*(\d+)\s*</ApplicationVersion>')
    $name = [regex]::Match($text, '<ApplicationDisplayVersion>\s*([^<\s]+)\s*</ApplicationDisplayVersion>')
    if (-not $code.Success -or -not $name.Success) {
        throw "ApplicationVersion ou ApplicationDisplayVersion não encontrados em $csprojPath."
    }
    return @{ Code = [int]$code.Groups[1].Value; Name = $name.Groups[1].Value }
}

# Próxima versão da loja: soma 1 ao último número do csproj, sem acrescentar números (1.0 -> 1.1, 1.0.1 -> 1.0.2)
function Step-VersionName([string] $version) {
    if ($version -notmatch '^\d+(\.\d+){1,2}$') { throw "Versão '$version' do csproj fora do formato 1.0 ou 1.0.0." }
    $parts = $version.Split('.')
    $last = $parts.Length - 1
    $parts[$last] = [string]([int]$parts[$last] + 1)
    return ($parts -join '.')
}

# Grava a versão no csproj, sem mexer no resto do arquivo (mantém codificação e quebras de linha)
function Set-AppVersion([string] $csprojPath, [int] $code, [string] $name) {
    $bytes = [IO.File]::ReadAllBytes($csprojPath)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $text = [IO.File]::ReadAllText($csprojPath)
    $text = ([regex]'<ApplicationVersion>[^<]*</ApplicationVersion>').Replace($text, "<ApplicationVersion>$code</ApplicationVersion>", 1)
    $text = ([regex]'<ApplicationDisplayVersion>[^<]*</ApplicationDisplayVersion>').Replace($text, "<ApplicationDisplayVersion>$name</ApplicationDisplayVersion>", 1)
    [IO.File]::WriteAllText($csprojPath, $text, (New-Object System.Text.UTF8Encoding($hasBom)))
}

# keytool vem com o JDK do workload Android (Microsoft OpenJDK) ou com o Java instalado
function Find-Keytool {
    $noPath = Get-Command keytool -ErrorAction SilentlyContinue
    if ($noPath) { return $noPath.Source }
    if ($env:JAVA_HOME) {
        $doJavaHome = Join-Path $env:JAVA_HOME "bin\keytool.exe"
        if (Test-Path $doJavaHome) { return $doJavaHome }
    }
    $candidatos = @(
        "C:\Program Files\Microsoft\jdk-*\bin\keytool.exe",
        "C:\Program Files\Android\jdk*\bin\keytool.exe",
        "C:\Program Files\Java\*\bin\keytool.exe",
        "C:\Program Files\Eclipse Adoptium\*\bin\keytool.exe"
    )
    foreach ($padrao in $candidatos) {
        $achado = Get-ChildItem $padrao -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1
        if ($achado) { return $achado.FullName }
    }
    throw "keytool não encontrado. Instale um JDK ou informe o alias com -Alias."
}

# O mesmo jarsigner que o build Android usa (OpenJDK que vem com o workload).
function Find-Jarsigner {
    $candidatos = @(
        "C:\Program Files\Android\openjdk\*\bin\jarsigner.exe",
        "C:\Program Files\Microsoft\jdk-*\bin\jarsigner.exe",
        "C:\Program Files\Java\*\bin\jarsigner.exe",
        "C:\Program Files\Eclipse Adoptium\*\bin\jarsigner.exe"
    )
    foreach ($padrao in $candidatos) {
        $achado = Get-ChildItem $padrao -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1
        if ($achado) { return $achado.FullName }
    }
    throw "jarsigner não encontrado."
}

# Alias e algoritmo da chave. Também prova que a senha do keystore está certa.
function Get-KeyInfo([string] $keytool, [string] $keystorePath, [string] $storePass) {
    $anterior = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $saida = @(& $keytool -list -v -keystore $keystorePath -storepass $storePass 2>&1 | ForEach-Object { "$_" })
    $codigo = $LASTEXITCODE
    $ErrorActionPreference = $anterior
    if ($codigo -ne 0) {
        throw "Não foi possível abrir o keystore (senha incorreta ou arquivo inválido): $($saida -join ' ')"
    }
    $aliases = @($saida | Select-String '^(Alias name|Nome do alias)\s*:\s*(.+?)\s*$' | ForEach-Object { $_.Matches[0].Groups[2].Value })
    if ($aliases.Count -eq 0) {
        $aliases = @($saida | Select-String '^([^,]+),.*PrivateKeyEntry' | ForEach-Object { $_.Matches[0].Groups[1].Value.Trim() })
    }
    $publica = ($saida | Select-String -Pattern 'Public Key Algorithm|chave p.blica' | Select-Object -First 1).Line
    $sigAlg = "SHA256withRSA"
    if ($publica -match 'ECDSA|\bEC\b') { $sigAlg = "SHA256withECDSA" }
    elseif ($publica -match '\bDSA\b') { $sigAlg = "SHA256withDSA" }
    return @{ Aliases = $aliases; SigAlg = $sigAlg }
}

# Assina um jar mínimo com o mesmo jarsigner e o mesmo arquivo de senha do build.
# O MSBuild só mostra "jarsigner.exe saiu com código 1" e esconde o motivo.
function Test-AssinaturaJar([string] $jarsigner, [string] $keystorePath, [string] $alias, [string] $storeFile, [string] $keyFile, [string] $sigAlg) {
    $work = Join-Path ([IO.Path]::GetTempPath()) ("orca-probe-" + [Guid]::NewGuid().ToString("n"))
    New-Item -ItemType Directory -Path $work | Out-Null
    $anterior = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        [IO.File]::WriteAllText((Join-Path $work "a.txt"), "a")
        $jar = Join-Path (Split-Path $jarsigner) "jar.exe"
        & $jar cf (Join-Path $work "a.jar") -C $work a.txt | Out-Null
        $saida = @(& $jarsigner -keystore $keystorePath "-storepass:file" $storeFile "-keypass:file" $keyFile -sigalg $sigAlg -digestalg SHA-256 -signedjar (Join-Path $work "s.jar") (Join-Path $work "a.jar") $alias 2>&1 | ForEach-Object { "$_" })
        return @{ Ok = ($LASTEXITCODE -eq 0); Texto = (($saida | Where-Object { $_ }) -join "`n").Trim() }
    }
    finally {
        $ErrorActionPreference = $anterior
        Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
    }
}

if (-not (Test-Path $Keystore)) {
    throw "Keystore não encontrado: $Keystore. Informe o caminho com -Keystore."
}
$keystorePath = (Resolve-Path $Keystore).Path
if ($keystorePath.StartsWith($repoRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw "O keystore está dentro do repositório. Mova-o para uma pasta fora de $repoRoot."
}

$current = Get-AppVersion $project
if ($VersionCode -eq 0) {
    $VersionCode = $current.Code + 1
}
elseif ($VersionCode -le $current.Code) {
    throw "VersionCode $VersionCode precisa ser maior que o atual do csproj ($($current.Code))."
}
if (-not $VersionName) { $VersionName = Step-VersionName $current.Name }
if ($VersionName -notmatch '^\d+(\.\d+){1,2}$') { throw "VersionName deve ser como 1.0 ou 1.0.0." }

Write-Host ""
Write-Host "Versão atual: $($current.Name) (código $($current.Code))"
Write-Host "Nova versão:  $VersionName (código $VersionCode)"
Write-Host "Keystore:     $keystorePath"
Write-Host ""

$publishDir = Join-Path $OutDir "publish"
$secure = Read-Host -Prompt "Senha do keystore (não será exibida nem gravada)" -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
# A assinatura de AAB NÃO aceita o prefixo env: (só file: ou a senha em claro).
# Ver: https://learn.microsoft.com/dotnet/maui/android/deployment/publish-cli
$passFile = Join-Path ([IO.Path]::GetTempPath()) ("orca-ks-" + [Guid]::NewGuid().ToString("n") + ".tmp")
$keyPassFile = $null
try {
    # Keystore PKCS12 (padrão do keytool atual): a senha da chave é a mesma do keystore
    $storePass = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
    [IO.File]::WriteAllText($passFile, $storePass, [Text.UTF8Encoding]::new($false))

    $keyPassFile = Join-Path ([IO.Path]::GetTempPath()) ("orca-kp-" + [Guid]::NewGuid().ToString("n") + ".tmp")
    $info = Get-KeyInfo (Find-Keytool) $keystorePath $storePass
    if (-not $Alias) {
        if ($info.Aliases.Count -eq 0) { throw "Nenhuma chave privada no keystore $keystorePath." }
        if ($info.Aliases.Count -gt 1) {
            throw "O keystore tem mais de uma chave ($($info.Aliases -join ', ')). Informe qual usar com -Alias."
        }
        $Alias = $info.Aliases[0]
        Write-Host "Alias da chave: $Alias (única do keystore)"
    }
    Write-Host "Assinatura:     $($info.SigAlg)"
    # A senha da chave começa igual à do keystore (PKCS12). Se o jarsigner recusar, pedimos a outra.
    [IO.File]::WriteAllText($keyPassFile, $storePass, [Text.UTF8Encoding]::new($false))
    $storePass = $null

    $jarsigner = Find-Jarsigner
    $prova = Test-AssinaturaJar $jarsigner $keystorePath $Alias $passFile $keyPassFile $info.SigAlg
    if (-not $prova.Ok -and $prova.Texto -match 'keypass|recover key|senha da chave') {
        $secureChave = Read-Host -Prompt "Senha da chave (diferente da senha do keystore)" -AsSecureString
        $bstrChave = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureChave)
        try {
            $keyPass = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstrChave)
            [IO.File]::WriteAllText($keyPassFile, $keyPass, [Text.UTF8Encoding]::new($false))
            $keyPass = $null
        }
        finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstrChave) }
        $prova = Test-AssinaturaJar $jarsigner $keystorePath $Alias $passFile $keyPassFile $info.SigAlg
    }
    if (-not $prova.Ok) {
        throw @"
O jarsigner recusou o keystore. A versão do csproj não foi alterada.
$($prova.Texto)
"@
    }

    # AAB + APK, R8 e mapping.txt vêm do OrcaFacil.csproj (Release Android)
    dotnet publish $project -f net10.0-android -c Release `
        -p:AndroidKeyStore=true `
        "-p:AndroidSigningKeyStore=$keystorePath" `
        "-p:AndroidSigningKeyAlias=$Alias" `
        "-p:AndroidSigningStorePass=file:$passFile" `
        "-p:AndroidSigningKeyPass=file:$keyPassFile" `
        "-p:AndroidApkSigningAlgorithm=$($info.SigAlg)" `
        "-p:ApplicationVersion=$VersionCode" `
        "-p:ApplicationDisplayVersion=$VersionName" `
        -o $publishDir
    if ($LASTEXITCODE -ne 0) {
        $motivo = $prova.Texto
        $unsigned = Get-ChildItem (Join-Path $repoRoot "OrcaFacil\obj\Release\net10.0-android\android\bin") -Filter "*.aab" -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -notlike "*-Signed.aab" } | Select-Object -First 1
        if ($unsigned) {
            $anterior = $ErrorActionPreference
            $ErrorActionPreference = "Continue"
            $saidaAab = @(& $jarsigner -keystore $keystorePath "-storepass:file" $passFile "-keypass:file" $keyPassFile -sigalg $info.SigAlg -digestalg SHA-256 -signedjar ($unsigned.FullName + ".signed-probe") $unsigned.FullName $Alias 2>&1 | ForEach-Object { "$_" })
            $ErrorActionPreference = $anterior
            $motivo = (($saidaAab | Where-Object { $_ }) -join "`n").Trim()
            Remove-Item ($unsigned.FullName + ".signed-probe") -Force -ErrorAction SilentlyContinue
        }
        throw @"
O build falhou (código $LASTEXITCODE). A versão do csproj não foi alterada.
$motivo
"@
    }
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
    foreach ($arquivo in @($passFile, $keyPassFile)) {
        if ($arquivo -and (Test-Path $arquivo)) {
            # Sobrescreve antes de apagar, para a senha não ficar residual no disco
            [IO.File]::WriteAllBytes($arquivo, (New-Object byte[] 64))
            Remove-Item $arquivo -Force -ErrorAction SilentlyContinue
        }
    }
}

# Build certo: o csproj passa a registrar a versão deste pacote, e a próxima execução soma a partir dela
Set-AppVersion $project $VersionCode $VersionName

$aab = Get-ChildItem $publishDir -Filter "*-Signed.aab" | Select-Object -First 1
if (-not $aab) { throw "Pacote assinado (*-Signed.aab) não encontrado em $publishDir." }
$target = Join-Path $OutDir "orcafacil-$VersionName-$VersionCode.aab"
Copy-Item $aab.FullName $target -Force

# APK assinado com a mesma chave: para instalar direto num aparelho de teste (a Play recebe só o AAB)
$apk = Get-ChildItem $publishDir -Filter "*-Signed.apk" | Select-Object -First 1
$apkTarget = ""
if ($apk) {
    $apkTarget = Join-Path $OutDir "orcafacil-$VersionName-$VersionCode.apk"
    Copy-Item $apk.FullName $apkTarget -Force
}

# Mapa do R8: a Play Console usa para desofuscar os relatórios de falha desta versão
$mapping = @($publishDir, (Join-Path $repoRoot "OrcaFacil\bin\Release\net10.0-android")) |
    ForEach-Object { Join-Path $_ "mapping.txt" } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $mapping) {
    $mapping = Get-ChildItem (Join-Path $repoRoot "OrcaFacil\obj\Release\net10.0-android") -Filter "mapping.txt" -Recurse -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $mapping) { throw "mapping.txt do R8 não encontrado. Confira AndroidLinkTool=r8 no OrcaFacil.csproj." }
$mappingTarget = Join-Path $OutDir "orcafacil-$VersionName-$VersionCode-mapping.txt"
Copy-Item $mapping $mappingTarget -Force

Write-Host ""
Write-Host "AAB (Play):    $target"
if ($apkTarget) { Write-Host "APK (teste):   $apkTarget" }
Write-Host "Mapa do R8:    $mappingTarget"
Write-Host "               Na Play Console: Explorador de pacotes > versão $VersionCode > Downloads > Arquivo de desofuscação"
Write-Host "Versão $VersionName (código $VersionCode) gravada em OrcaFacil\OrcaFacil.csproj: faça commit dele."
Write-Host "Envie o AAB na Google Play Console (comece pelo teste interno)."
