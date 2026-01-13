# ------------------------------------------
# PowerShell Script: Rebuild + Load Image
# ------------------------------------------

$ImageName = "admin-api"
$Tag = "latest"
$DockerfilePath = "Admin.Core.API/Dockerfile"
$DeploymentName = "admin-core-api"
$LabelName = "app=admin-core-api"

Write-Host "STEP 1: Building Docker image..." -ForegroundColor Cyan
docker build -t "${ImageName}:${Tag}" -f $DockerfilePath .

Write-Host "STEP 2: Switching Docker to Minikube environment..." -ForegroundColor Cyan
$envCmd = minikube -p minikube docker-env | Out-String
Invoke-Expression $envCmd

Write-Host "STEP 3: Removing old image from Minikube..." -ForegroundColor Cyan
$existingImages = docker images "$ImageName" -q

if ($existingImages) {
    docker rmi $existingImages -f
    Write-Host "Old image removed." -ForegroundColor Yellow
} else {
    Write-Host "No old image found in Minikube." -ForegroundColor DarkYellow
}

Write-Host "STEP 4: Rebuilding image inside Minikube..." -ForegroundColor Cyan
docker build -t "${ImageName}:${Tag}" -f $DockerfilePath .

Write-Host "STEP 5: Restarting Kubernetes deployment..." -ForegroundColor Cyan
kubectl rollout restart deployment $DeploymentName

Write-Host "`nDeployment restarted! Waiting for pods to start..." -ForegroundColor Green
kubectl wait --for=condition=Ready pod -l $LabelName --timeout=120s

Write-Host "`nStreaming logs from the newest pod..." -ForegroundColor Cyan
$pod = kubectl get pods -l $LabelName -o jsonpath="{.items[0].metadata.name}"
kubectl logs $pod -f
