# Kafka and Spark Testing Environment

A comprehensive Docker-based testing environment for Apache Kafka and Apache Spark with Python test frameworks, designed for Lead QA engineers working with data platforms.

## 🏗️ Architecture Overview

This environment provides:
- **3-broker Kafka cluster** with Zookeeper coordination
- **Spark cluster** (1 master + 2 workers)
- **Schema Registry** for Avro schema management
- **Kafka Connect** for data integration
- **KSQL Server** for stream processing
- **Kafka UI** for cluster monitoring
- **PostgreSQL** and **Redis** for data storage
- **Python testing framework** with comprehensive test suites

## 📋 Prerequisites

- Docker and Docker Compose installed
- Python 3.8+ installed
- At least 8GB RAM available for Docker
- Ports 7077, 8080-8088, 9092-9094, 5432, 6379 available

## 🚀 Quick Start

### 1. Clone and Setup

```bash
git clone <repository-url>
cd kafka-spark-testing-environment
```

### 2. Install Python Dependencies

```bash
pip install -r requirements.txt
```

### 3. Start the Environment

```bash
# Make scripts executable (Linux/Mac)
chmod +x scripts/*.sh

# Start all services
./scripts/start-services.sh
```

### 4. Verify Installation

The startup script will automatically check all services. You should see:
- ✅ All services ready
- 📊 Service URLs displayed
- 🔗 Connection details provided

## 🔧 Service URLs and Ports

| Service | URL | Purpose |
|---------|-----|---------|
| Kafka UI | http://localhost:8080 | Kafka cluster monitoring |
| Spark Master UI | http://localhost:8080 | Spark cluster monitoring |
| Schema Registry | http://localhost:8081 | Schema management |
| KSQL Server | http://localhost:8088 | Stream processing queries |

## 🧪 Running Tests

### Sample Applications

#### Kafka Producer
```bash
cd sample-apps
python kafka_producer_sample.py
```

#### Kafka Consumer
```bash
cd sample-apps
python kafka_consumer_sample.py
```

#### Kafka Partitioning
```bash
cd sample-apps
python kafka_partitioning_sample.py
```

#### Spark Streaming
```bash
cd sample-apps
# For streaming mode
python spark_streaming_sample.py streaming

# For batch mode
python spark_streaming_sample.py batch
```

#### Spark Batch Processing
```bash
cd sample-apps
python spark_batch_sample.py
```

### Test Framework

```bash
# Run all tests
pytest

# Run specific test categories
pytest -m kafka          # Kafka tests only
pytest -m spark          # Spark tests only
pytest -m performance    # Performance tests
pytest -m integration    # Integration tests

# Run with verbose output
pytest -v --tb=long
```

## 📁 Project Structure

```
├── docker-compose.yml              # Main Docker orchestration
├── requirements.txt                # Python dependencies
├── README.md                      # This file
│
├── kafka-config/                  # Kafka configuration
│   └── server.properties         # Kafka broker settings
│
├── spark-config/                  # Spark configuration
│   └── spark-defaults.conf       # Spark default settings
│
├── scripts/                       # Utility scripts
│   ├── start-services.sh         # Start all services
│   └── stop-services.sh          # Stop and cleanup
│
├── sample-apps/                   # Sample applications
│   ├── kafka_producer_sample.py  # Kafka producer examples
│   ├── kafka_consumer_sample.py  # Kafka consumer examples
│   ├── kafka_partitioning_sample.py # Kafka partitioning strategies
│   ├── spark_streaming_sample.py # Spark streaming examples
│   └── spark_batch_sample.py     # Spark batch processing examples
│
├── test-config/                   # Test configuration
│   └── pytest.ini               # Pytest configuration
│
└── tests/                        # Test suites (to be created)
    ├── unit/                     # Unit tests
    ├── integration/              # Integration tests
    └── performance/              # Performance tests
```

## 🔍 Testing Strategies

### Kafka Testing
- **Producer Testing**: Throughput, reliability, partitioning
- **Consumer Testing**: Group coordination, offset management
- **Broker Testing**: Replication, fault tolerance
- **Schema Testing**: Evolution, compatibility

### Spark Testing
- **Streaming Testing**: Watermarking, state management
- **Batch Testing**: Large dataset processing
- **Performance Testing**: Scalability, resource utilization
- **Fault Tolerance**: Recovery, checkpointing

## 📊 Monitoring and Observability

### Kafka Monitoring
- **Kafka UI**: http://localhost:8080
  - Topic management
  - Consumer group monitoring
  - Message browsing
  - Cluster health

### Spark Monitoring
- **Spark Master UI**: http://localhost:8080
  - Application monitoring
  - Resource utilization
  - Job execution details
  - Worker status

### Logs
```bash
# View all service logs
docker-compose logs

# View specific service logs
docker-compose logs kafka1
docker-compose logs spark-master
docker-compose logs spark-worker-1

# Follow logs in real-time
docker-compose logs -f kafka1
```

## 🛠️ Configuration

### Kafka Configuration
- **Brokers**: 3 brokers for high availability
- **Replication Factor**: 3 for fault tolerance
- **Partitions**: 3 default partitions per topic
- **Retention**: 7 days default retention

### Spark Configuration
- **Master**: 1 master node
- **Workers**: 2 worker nodes
- **Memory**: 1GB per executor
- **Cores**: 2 cores per executor

## 🧩 Advanced Usage

### Creating Custom Topics
```bash
# Create topic with specific configuration
docker exec kafka-spark-test_kafka1_1 kafka-topics.sh \
  --bootstrap-server localhost:9092 \
  --create \
  --topic my-test-topic \
  --partitions 6 \
  --replication-factor 3
```

### Running Custom Spark Jobs
```bash
# Submit Spark job
docker exec kafka-spark-test_spark-master_1 spark-submit \
  --master spark://spark-master:7077 \
  --packages org.apache.spark:spark-sql-kafka-0-10_2.12:3.3.0 \
  /path/to/your/spark/job.py
```

### Schema Registry Operations
```bash
# List all schemas
curl http://localhost:8081/subjects

# Register new schema
curl -X POST -H "Content-Type: application/vnd.schemaregistry.v1+json" \
  --data '{"schema": "{\"type\": \"record\", \"name\": \"User\", \"fields\": [{\"name\": \"id\", \"type\": \"int\"}, {\"name\": \"name\", \"type\": \"string\"}]}"}' \
  http://localhost:8081/subjects/user-value/versions
```

## 🔧 Troubleshooting

### Common Issues

#### Services Not Starting
```bash
# Check Docker resources
docker system df
docker system prune  # Clean up if needed

# Check port conflicts
netstat -tulpn | grep :9092
```

#### Kafka Connection Issues
```bash
# Test Kafka connectivity
docker exec kafka-spark-test_kafka1_1 kafka-topics.sh \
  --bootstrap-server localhost:9092 \
  --list
```

#### Spark Connection Issues
```bash
# Check Spark master status
curl http://localhost:8080/json/
```

### Performance Tuning

#### For High Throughput Testing
```yaml
# In docker-compose.yml, increase resources:
services:
  kafka1:
    environment:
      KAFKA_HEAP_OPTS: "-Xmx2G -Xms2G"
  
  spark-master:
    environment:
      SPARK_MASTER_OPTS: "-Xmx2g"
```

#### For Large Dataset Testing
```bash
# Increase Spark executor memory
export SPARK_EXECUTOR_MEMORY=2g
export SPARK_DRIVER_MEMORY=2g
```

## 🛑 Stopping the Environment

```bash
# Graceful shutdown
./scripts/stop-services.sh

# Force stop and cleanup
docker-compose down -v --rmi all
```

## 📚 Additional Resources

### Interview Preparation
- `Interview_Preparation_Guide_Lead_QA_Data_Platforms.md` - Comprehensive interview guide
- `Kafka_Streaming_Test_Strategy_Python.md` - Detailed testing strategies

### Documentation
- [Apache Kafka Documentation](https://kafka.apache.org/documentation/)
- [Apache Spark Documentation](https://spark.apache.org/docs/latest/)
- [Pytest Documentation](https://docs.pytest.org/)

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Add tests for new functionality
4. Ensure all tests pass
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For issues and questions:
1. Check the troubleshooting section
2. Review service logs
3. Create an issue with detailed error information

---

**Happy Testing! 🚀**

This environment provides everything needed for comprehensive Kafka and Spark testing, from basic functionality to advanced performance and reliability testing scenarios.
