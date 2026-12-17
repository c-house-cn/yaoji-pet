$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try{
$null=New-Item -ItemType Directory -Path '便携版' -Force
$cc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if($args -contains '-Art'){
  & $cc /nologo /codepage:65001 /optimize+ /platform:x64 /out:Bake.exe /r:System.Drawing.dll .\源码\Bake.cs
  if($LASTEXITCODE -ne 0){throw '无法编译模型'}
  & .\Bake.exe .\美术
  if($LASTEXITCODE -ne 0){throw '离线渲染失败'}
}
if(($args -contains '-Art') -or ($args -contains '-Soil')){
  $inc=(Get-ChildItem -LiteralPath '源码/土团' -Filter *.cs -File).FullName
  & $cc /nologo /codepage:65001 /utf8output /optimize+ /platform:x64 /out:Soil.exe /r:System.Drawing.dll @inc
  if($LASTEXITCODE -ne 0){throw '土团生成器编译失败'}
  & .\Soil.exe '美术'
  if($LASTEXITCODE -ne 0){throw '土团生成失败'}
}
$img=[IO.File]::ReadAllBytes((Join-Path $PSScriptRoot '美术\food5.png'))
$ico=[IO.BinaryWriter]::new([IO.File]::Create((Join-Path $PSScriptRoot '美术\窑鸡.ico')))
try{
 $ico.Write([byte[]](0,0,1,0,1,0,222,156,0,0,1,0,32,0))
 $ico.Write([int]$img.Length)
 $ico.Write([int]22)
 $ico.Write($img)
}finally{$ico.Dispose()}
$resources=Get-ChildItem -LiteralPath 美术 -File | Where-Object { $_.Extension -in '.jpg','.mask','.png' } | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
if($resources.Count -ne 47){ throw '素材不完整' }
$code=Get-ChildItem -LiteralPath 源码 -Filter *.cs -File | Where-Object {$_.Name -ne 'Bake.cs'} | ForEach-Object {$_.FullName}
& $cc /nologo /codepage:65001 /utf8output /unsafe /optimize+ /platform:x64 /target:winexe /win32icon:美术\窑鸡.ico /out:便携版\窑鸡模拟器.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll @resources @code
if($LASTEXITCODE -ne 0){throw '桌宠编译失败'}

}finally{Pop-Location}

