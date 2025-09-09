#!/bin/bash

# Stop Services Script for Kafka and Spark Testing Environment
# This script gracefully stops all services and cleans up resources

set -e

echo "🛑 Stopping Kafka and Spark Testing Environment..."

# Function to stop and remove containers
cleanup_containers() {
    echo "📦 Stopping Docker containers..."
    docker-compose down
    
    echo "🧹 Removing stopped containers..."
    docker container prune -f
    
    echo "🗑️ Removing unused networks..."
    docker network prune -f
}

# Function to clean up volumes (optional)
cleanup_volumes() {
    read -p "Do you want to remove all data volumes? This will delete all Kafka topics and Spark checkpoints (y/N): " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Yy]$ ]]; then
        echo "🗂️ Removing data volumes..."
        docker-compose down -v
        docker volume prune -f
        echo "✅ All data volumes removed"
    else
        echo "📁 Data volumes preserved"
    fi
}

# Function to clean up images (optional)
cleanup_images() {
    read -p "Do you want to remove unused Docker images? (y/N): " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Yy]$ ]]; then
        echo "🖼️ Removing unused images..."
        docker image prune -f
        echo "✅ Unused images removed"
    else
        echo "🖼️ Images preserved"
    fi
}

# Main cleanup process
cleanup_containers

echo ""
echo "🔧 Additional cleanup options:"
cleanup_volumes
cleanup_images

echo ""
echo "✅ Environment stopped successfully!"
echo ""
echo "💡 Tips:"
echo "   - To start again: ./scripts/start-services.sh"
echo "   - To view logs: docker-compose logs [service-name]"
echo "   - To remove everything: docker-compose down -v --rmi all"
