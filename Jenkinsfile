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
                echo 'Статический анализ (Sonar, StyleCop, SecurityCodeScan)...'
                bat 'dotnet build CompressionSystem/CompressionSystem.csproj --no-incremental > analysis_ci.txt || exit /b 0'
                bat 'dotnet format CompressionSystem/CompressionSystem.csproj --verify-no-changes || exit /b 0'
                powershell '''
                    $w = Get-Content analysis_ci.txt | Select-String ': warning [A-Za-z]+\\d+:' | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique
                    Write-Host "Static analysis warnings: $($w.Count)"
                '''
            }
            post {
                always {
                    archiveArtifacts artifacts: 'analysis_ci.txt', allowEmptyArchive: true
                }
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
        stage('Smoke Test') {
            steps {
                echo 'Smoke test: запуск собранного приложения...'
                bat 'dotnet artifacts/publish/CompressionSystem.dll'
                echo 'Smoke test: проверка доступности Prometheus...'
                bat 'curl.exe -f http://localhost:9091/-/healthy || exit 1'
            }
        }
        stage('Monitoring Check') {
            steps {
                echo 'Проверка метрик: все цели Prometheus должны быть up...'
                bat 'curl.exe -f "http://localhost:9091/api/v1/query?query=up" || exit 1'
                powershell '''
                    $r = Invoke-RestMethod -Uri 'http://localhost:9091/api/v1/query?query=min(up)'
                    if ($r.data.result.Count -eq 0) { Write-Host 'Нет данных по метрике up'; exit 1 }
                    $v = [double]$r.data.result[0].value[1]
                    Write-Host "min(up) = $v"
                    if ($v -lt 1) { Write-Host 'Есть цель с up = 0, пайплайн падает'; exit 1 }
                '''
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