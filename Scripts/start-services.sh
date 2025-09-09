#!/bin/bash

# Start Services Script for Kafka and Spark Testing Environment
# This script starts all services in the correct order and waits for them to be ready

set -e

echo "🚀 Starting Kafka and Spark Testing Environment..."

# Function to check if a service is ready
check_service() {
    local service_name=$1
    local check_command=$2
    local max_attempts=30
    local attempt=1
    
    echo "⏳ Waiting for $service_name to be ready..."
    
    while [ $attempt -le $max_attempts ]; do
        if eval $check_command > /dev/null 2>&1; then
            echo "✅ $service_name is ready!"
            return 0
        fi
        
        echo "   Attempt $attempt/$max_attempts - $service_name not ready yet..."
        sleep 10
        attempt=$((attempt + 1))
    done
    
    echo "❌ $service_name failed to start within expected time"
    return 1
}

# Start all services
echo "📦 Starting Docker containers..."
docker-compose up -d

echo ""
echo "🔍 Checking service health..."

# Check Zookeeper
check_service "Zookeeper" "docker exec kafka-spark-test_zookeeper_1 zkServer.sh status"

# Check Kafka brokers
check_service "Kafka Broker 1" "docker exec kafka-spark-test_kafka1_1 kafka-topics.sh --bootstrap-server localhost:9092 --list"
check_service "Kafka Broker 2" "docker exec kafka-spark-test_kafka2_1 kafka-topics.sh --bootstrap-server localhost:9093 --list"
check_service "Kafka Broker 3" "docker exec kafka-spark-test_kafka3_1 kafka-topics.sh --bootstrap-server localhost:9094 --list"

# Check Schema Registry
check_service "Schema Registry" "curl -f http://localhost:8081/subjects"

# Check Spark Master
check_service "Spark Master" "curl -f http://localhost:8080"

# Check Spark Workers
check_service "Spark Worker 1" "curl -f http://localhost:8081"
check_service "Spark Worker 2" "curl -f http://localhost:8082"

# Check Kafka UI
check_service "Kafka UI" "curl -f http://localhost:8080"

# Check PostgreSQL
check_service "PostgreSQL" "docker exec kafka-spark-test_postgres_1 pg_isready -U testuser -d testdb"

# Check Redis
check_service "Redis" "docker exec kafka-spark-test_redis_1 redis-cli ping"

echo ""
echo "🎉 All services are ready!"
echo ""
echo "📊 Service URLs:"
echo "   Kafka UI:        http://localhost:8080"
echo "   Spark Master UI: http://localhost:8080"
echo "   Schema Registry: http://localhost:8081"
echo "   KSQL Server:     http://localhost:8088"
echo ""
echo "🔗 Connection Details:"
echo "   Kafka Brokers:   localhost:9092,localhost:9093,localhost:9094"
echo "   Spark Master:    spark://localhost:7077"
echo "   PostgreSQL:      localhost:5432 (testuser/testpass/testdb)"
echo "   Redis:           localhost:6379"
echo ""
echo "🧪 Ready for testing! Run your test scripts now."
