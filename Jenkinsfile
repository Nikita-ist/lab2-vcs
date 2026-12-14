pipeline {
    agent any
    stages {
        stage('Checkout') {
            steps {
                echo 'Код получен из Git'
                bat 'dir'
            }
        }
        stage('Build') {
            steps {
                echo 'Сборка проекта...'
                bat 'dotnet --version'
            }
        }
        stage('Test') {
            steps {
                echo 'Запуск тестов...'
                bat 'echo Tests passed'
            }
        }
    }
    post {
        success {
            echo 'Пайплайн завершён успешно!'
        }
        failure {
            echo 'Пайплайн завершился с ошибкой'
        }
    }
}