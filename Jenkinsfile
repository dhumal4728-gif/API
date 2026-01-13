pipeline {
    agent any

    tools {
        dotnetsdk '.Net-7.0'
    }

 stages {
        
        // Stage to dynamically set ASPNETCORE_ENVIRONMENT based on branch
        stage('Verify Branch') {
            steps {
                script {
                    // Debugging: print the actual branch name
                    echo "Branch name: ${env.BRANCH_NAME}"

                    // Dynamically set ASPNETCORE_ENVIRONMENT based on branch name
                    if (env.BRANCH_NAME == 'Development') {
                        env.ASPNETCORE_ENVIRONMENT = 'Development'
                    } else if (env.BRANCH_NAME == 'UAT') {
                        env.ASPNETCORE_ENVIRONMENT = 'staging'
                    } else {
                        env.ASPNETCORE_ENVIRONMENT = 'Production'
                    }

                    // Output the environment being used
                    echo "Deploying from branch: ${env.BRANCH_NAME}"
                    echo "Using environment: ${env.ASPNETCORE_ENVIRONMENT}"
                }
            }
        }

        // Manual approval before deployment
        stage('Deployment Approval') {
            input {
                message "Do you want to proceed with deployment?"
            }
            steps {
                echo "Initiating deployment"
            }
        }

        // Restore .NET dependencies
        stage('Restore') {
            steps {
                dir("./Admin.Core.API/") {
                    script {
                        sh 'dotnet restore'
                    }
                }
            }
        }

        // Build .NET project
        stage('Build') {
            steps {
                dir("./Admin.Core.API/") {
                    script {
                        // Display the environment being used
                        echo "Building for environment: ${env.ASPNETCORE_ENVIRONMENT}"
                    }
                    sh "dotnet build --no-restore"
                }
            }
        }

        // Publish .NET project
        stage('Publish') {
            steps {
                dir("./Admin.Core.API/") {
                    script {
                        // Use the ASPNETCORE_ENVIRONMENT variable in the publish command
                        sh "dotnet publish --configuration Release -p:EnvironmentName=${env.ASPNETCORE_ENVIRONMENT} -o ./out"
                        sh 'rm -r ./out/appsettings.development.json ./out/appsettings.json ./out/appsettings.preprod.json ./out/appsettings.production.json ./out/appsettings.staging.json'
                    }
                }
            }
        }
        stage('deploy'){
            steps{
            dir("./Admin.Core.API/"){
                script{
                    if (env.BRANCH_NAME == 'UAT'){
                        sh 'scp -i /var/lib/jenkins/.ssh/id_rsa -r ./out/*  rushi_y@192.168.1.241:D://Projects//AdminCore_API'
                    } else if (env.BRANCH_NAME == 'Development'){
                    sh 'scp -i /var/lib/jenkins/.ssh/id_rsa -r ./out/* jenkins_dev@192.168.1.243:D://Projects//Testing//AdminCoreAPI'
                    } else if (env.BRANCH_NAME == 'master'){
                    sh 'scp -i /var/lib/jenkins/.ssh/id_rsa -r ./out/* jenkins_inhouse@192.168.1.230:D://Projects//AdminCoreAPI'
                    }
                }
            }
        }
        }
    }
    post {
        success { 
             mail to: 'devteam@acplcargo.com, inhousesupport@acplcargo.com',
             subject: "✅ Build Succeeded for In-house Application ${env.JOB_NAME}",
             body: """
                The build for branch ${env.BRANCH_NAME} has succeeded!
                Build URL: ${env.BUILD_URL}
                Commit: ${env.GIT_COMMIT}
             """
        
        }
        failure {
             
             mail to: 'devteam@acplcargo.com, inhousesupport@acplcargo.com',
             subject: "❌ Build Failed for In-house Application ${env.JOB_NAME}",
             body: """
                The build for branch ${env.BRANCH_NAME} has failed.
                Build URL: ${env.BUILD_URL}
                Commit: ${env.GIT_COMMIT}
             """
        }

    }
}