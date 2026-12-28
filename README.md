
# WebApp KubeApp

## Overview

WebApp KubeApp is a .NET 11 Web API project created to learn and implement containerization, CI/CD automation, Docker Hub integration, and local deployment using Docker Desktop.

The project demonstrates how to automate the complete application deployment process using GitHub Actions and a self-hosted runner.

## Technologies Used

- C#
- .NET 11 Web API
- Docker
- Docker Desktop
- Docker Hub
- GitHub Actions
- Self-hosted GitHub Actions Runner
- YAML

## Project Architecture

Developer
    |
    v
GitHub Repository
    |
    v
GitHub Actions
    |
    v
Self-hosted Windows Runner
    |
    v
Build .NET Application
    |
    v
Build Docker Image
    |
    v
Push Image to Docker Hub
    |
    v
Pull Image from Docker Hub
    |
    v
Deploy Container to Local Docker Desktop

## Docker Configuration

### Build Docker Image

```powershell
docker build -t webapp-kubeapp:v1 .
```

### Tag Docker Image

```powershell
docker tag webapp-kubeapp:v1 madhavbmr7575/webapp-kubeapp:v1
```

### Login to Docker Hub

```powershell
docker login
```

### Push Image to Docker Hub

```powershell
docker push madhavbmr7575/webapp-kubeapp:v1
```

### Pull Image from Docker Hub

```powershell
docker pull madhavbmr7575/webapp-kubeapp:v1
```

### Run Docker Container

```powershell
docker run -d `
  --name webapp-kubeapp `
  -p 8080:8080 `
  madhavbmr7575/webapp-kubeapp:v1
```

## Application URL

http://localhost:8080/swagger

## CI/CD Pipeline

The GitHub Actions workflow automates the following steps:

1. Checkout source code from GitHub.
2. Restore NuGet dependencies.
3. Build the .NET application.
4. Authenticate with Docker Hub.
5. Build Docker image.
6. Push image to Docker Hub.
7. Pull the latest image.
8. Remove the existing container.
9. Deploy the new container to local Docker Desktop.

## GitHub Secrets

Configure the following repository secrets:

| Secret | Description |
|---|---|
| DOCKERHUB_USERNAME | Docker Hub username |
| DOCKERHUB_TOKEN | Docker Hub access token |

Never store access tokens or passwords directly in the source code.

## Run Locally

```powershell
docker ps
docker images
docker logs webapp-kubeapp
```

## Future Enhancements

- Kubernetes deployment using Docker Desktop Kubernetes.
- Infrastructure provisioning using Terraform.
- Azure container deployment.
- Monitoring and logging.
- Health checks and zero-downtime deployments.

## Author

Madhava
