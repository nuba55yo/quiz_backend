param(
  [string]$Tag = "quiz-api:latest"
)

$ErrorActionPreference = "Stop"

docker build -t $Tag -f Dockerfile .
Write-Host "Built image: $Tag"
