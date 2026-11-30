# Run with Windows PowerShell 5.1 after building Release.
$ErrorActionPreference = 'Stop'
$bin = Join-Path $PSScriptRoot '..\baitaplon\bin\Release'
$assembly = [Reflection.Assembly]::LoadFrom((Join-Path $bin 'baitaplon.exe'))
$serviceType = $assembly.GetType('baitaplon.BUS.NhatKyHoatDongBUS', $true)
$service = [Activator]::CreateInstance($serviceType)
$today = [DateTime]::Today
try {
    $null = $service.GetAll($today, $today, '', $null, $null, $true)
    throw 'Audit query accepted a caller without a session.'
} catch [System.Management.Automation.MethodInvocationException] {
    if ($_.Exception.InnerException -isnot [UnauthorizedAccessException]) { throw }
}
$formType = $assembly.GetType('baitaplon.GUI.FormNhatKy', $true)
$form = [Activator]::CreateInstance($formType)
try {
    foreach ($name in 'cmbNguoiDung', 'chkLichSuDangNhap', 'btnDocLogFile', 'dgvHieuSuat') {
        if ($form.Controls.Find($name, $true).Length -ne 1) { throw "Missing control: $name" }
    }
} finally { $form.Dispose() }
'PASS: audit permission guard and form controls'
