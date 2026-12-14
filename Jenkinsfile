pipeline {
    agent any
    environment {
        PROJECT_NAME = 'lab2-vcs'
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
        DOTNET_NOLOGO = '1'
        DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
    }
    stages {
        stage('Checkout') {
            steps {
                echo "Клонирование проекта ${env.PROJECT_NAME}..."
                checkout scm
                bat 'dir'
            }
        }
        stage('Setup') {
            steps {
                echo 'Восстановление зависимостей и сборка...'
                bat 'dotnet --version'
                bat 'dotnet restore CompressionSystem.Tests/CompressionSystem.Tests.csproj'
                bat 'dotnet build CompressionSystem.Tests/CompressionSystem.Tests.csproj --no-restore'
            }
        }
        stage('Lint') {
            steps {
                echo 'Статический анализ (dotnet format)...'
                bat 'dotnet format CompressionSystem.Tests/CompressionSystem.Tests.csproj --verify-no-changes || exit /b 0'
            }
        }
        stage('Test') {
            steps {
                echo 'Запуск тестов...'
                bat 'dotnet test CompressionSystem.Tests/CompressionSystem.Tests.csproj --no-build'
            }
        }
        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                bat 'if not exist artifacts mkdir artifacts'
                bat 'echo Build %BUILD_NUMBER% > artifacts/build.txt'
                bat 'dotnet publish CompressionSystem/CompressionSystem.csproj -c Release -o artifacts/publish'
                archiveArtifacts artifacts: 'artifacts/**', allowEmptyArchive: true
            }
        }
    }
    post {
        always {
            echo "Pipeline завершён. Номер сборки: ${env.BUILD_NUMBER}"
        }
        success {
            echo 'Все этапы прошли успешно!'
        }
        failure {
            echo 'Один из этапов завершился с ошибкой'
        }
    }
}