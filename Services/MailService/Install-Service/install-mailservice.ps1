param (
    [string]$serviceExePath,
    [string]$serviceName = "BHV-EmailService",
    [string]$displayName = "BHV Email Service",
    [string]$description = "A worker service to process email and messages from RabbitMQ"
)

if (-not (Test-Path $serviceExePath)) {
    Write-Host "Service executable not found at path: $serviceExePath" -ForegroundColor Red
    exit 1
}

$service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue
if ($service) {
    Write-Host "Service $serviceName already exists. Removing existing service..." -ForegroundColor Yellow
    sc.exe delete $serviceName
    Start-Sleep -Seconds 5
}

# Create the service
$createServiceCommand = "sc.exe create $serviceName binPath= `"$serviceExePath`" DisplayName= `"$displayName`" start= auto"
Write-Host "Running command: $createServiceCommand" -ForegroundColor Cyan
Invoke-Expression $createServiceCommand

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to create the service." -ForegroundColor Red
    exit $LASTEXITCODE
}

# Set the service description
$descriptionCommand = "sc.exe description $serviceName `"$description`""
Write-Host "Running command: $descriptionCommand" -ForegroundColor Cyan
Invoke-Expression $descriptionCommand

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to set the service description." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Service $serviceName installed successfully." -ForegroundColor Green

# Start the service
Start-Service -Name $serviceName
if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to start the service." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Service $serviceName started successfully." -ForegroundColor Green