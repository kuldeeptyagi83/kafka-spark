# Comprehensive Kafka Streaming & Batch Pipeline Test Strategy with Python

## Table of Contents
1. [Test Strategy Overview](#test-strategy-overview)
2. [Python Testing Framework Architecture](#python-testing-framework-architecture)
3. [Kafka Producer Testing](#kafka-producer-testing)
4. [Kafka Consumer Testing](#kafka-consumer-testing)
5. [Partition Strategy Testing](#partition-strategy-testing)
6. [Reliability Testing](#reliability-testing)
7. [Scalability Testing](#scalability-testing)
8. [Performance Testing](#performance-testing)
9. [Streaming Pipeline Validation](#streaming-pipeline-validation)
10. [Batch Pipeline Validation](#batch-pipeline-validation)

---

## Test Strategy Overview

### Multi-Dimensional Testing Approach

```
┌─────────────────────────────────────────────────────────────┐
│                    KAFKA TESTING STRATEGY                  │
├─────────────────────────────────────────────────────────────┤
│  Reliability Testing    │  Scalability Testing  │  Performance Testing │
│  ├─ Fault Tolerance     │  ├─ Throughput Scaling │  ├─ Latency Metrics   │
│  ├─ Data Consistency    │  ├─ Consumer Groups    │  ├─ Resource Usage    │
│  ├─ Recovery Testing    │  ├─ Partition Scaling  │  ├─ Bottleneck ID     │
│  └─ Error Handling      │  └─ Cluster Scaling    │  └─ SLA Validation    │
├─────────────────────────────────────────────────────────────┤
│              STREAMING vs BATCH VALIDATION                 │
│  Streaming Pipelines    │           Batch Pipelines        │
│  ├─ Real-time Processing│  ├─ Batch Job Execution         │
│  ├─ Watermarking        │  ├─ Data Completeness           │
│  ├─ State Management    │  ├─ Processing Windows          │
│  └─ Backpressure        │  └─ Resource Optimization       │
└─────────────────────────────────────────────────────────────┘
```

### Key Testing Principles

1. **Isolation**: Each test runs in isolated environment
2. **Repeatability**: Tests produce consistent results
3. **Observability**: Comprehensive metrics collection
4. **Realistic Load**: Production-like data volumes and patterns
5. **Failure Simulation**: Chaos engineering principles

---

## Python Testing Framework Architecture

### Core Framework Structure

```python
# kafka_test_framework.py
import asyncio
import json
import logging
import time
from abc import ABC, abstractmethod
from concurrent.futures import ThreadPoolExecutor
from dataclasses import dataclass
from typing import Dict, List, Optional, Tuple, Any
from contextlib import contextmanager

import pytest
from kafka import KafkaProducer, KafkaConsumer, KafkaAdminClient
from kafka.admin import ConfigResource, ConfigResourceType, NewTopic
from kafka.errors import KafkaError
import docker
import psutil
import pandas as pd
import numpy as np

@dataclass
class TestMetrics:
    """Container for test execution metrics"""
    throughput_msgs_per_sec: float
    latency_p50: float
    latency_p95: float
    latency_p99: float
    cpu_usage_percent: float
    memory_usage_mb: float
    network_io_mb: float
    error_rate_percent: float
    duration_seconds: float

@dataclass
class KafkaClusterConfig:
    """Kafka cluster configuration for testing"""
    brokers: List[str]
    num_partitions: int
    replication_factor: int
    topics: List[str]
    consumer_groups: List[str]

class KafkaTestFramework:
    """Main testing framework for Kafka pipelines"""
    
    def __init__(self, cluster_config: KafkaClusterConfig):
        self.cluster_config = cluster_config
        self.admin_client = KafkaAdminClient(
            bootstrap_servers=cluster_config.brokers,
            client_id='test_framework'
        )
        self.metrics_collector = MetricsCollector()
        self.docker_client = docker.from_env()
        self.logger = self._setup_logging()
    
    def _setup_logging(self) -> logging.Logger:
        """Setup structured logging for test framework"""
        logger = logging.getLogger('kafka_test_framework')
        logger.setLevel(logging.INFO)
        
        handler = logging.StreamHandler()
        formatter = logging.Formatter(
            '%(asctime)s - %(name)s - %(levelname)s - %(message)s'
        )
        handler.setFormatter(formatter)
        logger.addHandler(handler)
        
        return logger
    
    @contextmanager
    def test_environment(self, test_name: str):
        """Context manager for test environment setup/teardown"""
        self.logger.info(f"Setting up test environment for: {test_name}")
        
        # Setup test topics
        self._create_test_topics()
        
        # Start metrics collection
        self.metrics_collector.start_collection()
        
        try:
            yield self
        finally:
            # Cleanup
            self.metrics_collector.stop_collection()
            self._cleanup_test_topics()
            self.logger.info(f"Cleaned up test environment for: {test_name}")
    
    def _create_test_topics(self):
        """Create test topics with specified configuration"""
        topics = [
            NewTopic(
                name=topic,
                num_partitions=self.cluster_config.num_partitions,
                replication_factor=self.cluster_config.replication_factor
            )
            for topic in self.cluster_config.topics
        ]
        
        try:
            self.admin_client.create_topics(topics, validate_only=False)
            self.logger.info(f"Created topics: {self.cluster_config.topics}")
        except Exception as e:
            self.logger.warning(f"Topic creation warning: {e}")
    
    def _cleanup_test_topics(self):
        """Clean up test topics"""
        try:
            self.admin_client.delete_topics(self.cluster_config.topics)
            self.logger.info(f"Deleted topics: {self.cluster_config.topics}")
        except Exception as e:
            self.logger.warning(f"Topic deletion warning: {e}")

class MetricsCollector:
    """Collects and analyzes performance metrics during tests"""
    
    def __init__(self):
        self.collecting = False
        self.metrics_data = []
        self.start_time = None
    
    def start_collection(self):
        """Start collecting metrics"""
        self.collecting = True
        self.start_time = time.time()
        self.metrics_data = []
    
    def stop_collection(self):
        """Stop collecting metrics"""
        self.collecting = False
    
    def collect_system_metrics(self) -> Dict[str, float]:
        """Collect current system metrics"""
        return {
            'cpu_percent': psutil.cpu_percent(interval=1),
            'memory_mb': psutil.virtual_memory().used / (1024 * 1024),
            'network_sent_mb': psutil.net_io_counters().bytes_sent / (1024 * 1024),
            'network_recv_mb': psutil.net_io_counters().bytes_recv / (1024 * 1024),
            'timestamp': time.time()
        }
    
    def calculate_latency_percentiles(self, latencies: List[float]) -> Dict[str, float]:
        """Calculate latency percentiles"""
        if not latencies:
            return {'p50': 0, 'p95': 0, 'p99': 0}
        
        return {
            'p50': np.percentile(latencies, 50),
            'p95': np.percentile(latencies, 95),
            'p99': np.percentile(latencies, 99)
        }
    
    def generate_test_report(self, test_results: Dict) -> TestMetrics:
        """Generate comprehensive test metrics report"""
        duration = time.time() - self.start_time if self.start_time else 0
        
        return TestMetrics(
            throughput_msgs_per_sec=test_results.get('throughput', 0),
            latency_p50=test_results.get('latency_p50', 0),
            latency_p95=test_results.get('latency_p95', 0),
            latency_p99=test_results.get('latency_p99', 0),
            cpu_usage_percent=test_results.get('avg_cpu', 0),
            memory_usage_mb=test_results.get('avg_memory', 0),
            network_io_mb=test_results.get('network_io', 0),
            error_rate_percent=test_results.get('error_rate', 0),
            duration_seconds=duration
        )
```

---

## Kafka Producer Testing

### Producer Reliability and Performance Testing

```python
# producer_tests.py
import asyncio
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from typing import List, Dict, Any
import uuid

class KafkaProducerTester:
    """Comprehensive Kafka Producer testing suite"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
        self.producer_configs = {
            'bootstrap_servers': framework.cluster_config.brokers,
            'value_serializer': lambda v: json.dumps(v).encode('utf-8'),
            'key_serializer': lambda k: str(k).encode('utf-8') if k else None,
        }
    
    def test_producer_throughput(self, 
                                messages_count: int = 10000,
                                batch_size: int = 100,
                                concurrent_producers: int = 1) -> TestMetrics:
        """Test producer throughput under various loads"""
        
        with self.framework.test_environment("producer_throughput"):
            test_data = self._generate_test_messages(messages_count)
            latencies = []
            errors = 0
            
            start_time = time.time()
            
            # Configure producer for high throughput
            producer_config = {
                **self.producer_configs,
                'batch_size': batch_size * 1024,  # KB
                'linger_ms': 10,  # Wait for batching
                'compression_type': 'snappy',
                'acks': 1,  # Wait for leader acknowledgment
                'retries': 3,
                'max_in_flight_requests_per_connection': 5
            }
            
            if concurrent_producers == 1:
                # Single producer test
                latencies, errors = self._single_producer_test(
                    producer_config, test_data
                )
            else:
                # Multi-producer test
                latencies, errors = self._multi_producer_test(
                    producer_config, test_data, concurrent_producers
                )
            
            end_time = time.time()
            duration = end_time - start_time
            
            # Calculate metrics
            throughput = messages_count / duration
            error_rate = (errors / messages_count) * 100
            latency_stats = self.framework.metrics_collector.calculate_latency_percentiles(latencies)
            
            return self.framework.metrics_collector.generate_test_report({
                'throughput': throughput,
                'error_rate': error_rate,
                **latency_stats,
                'avg_cpu': psutil.cpu_percent(),
                'avg_memory': psutil.virtual_memory().used / (1024 * 1024),
                'network_io': psutil.net_io_counters().bytes_sent / (1024 * 1024)
            })
    
    def _single_producer_test(self, config: Dict, test_data: List[Dict]) -> Tuple[List[float], int]:
        """Execute single producer test"""
        producer = KafkaProducer(**config)
        latencies = []
        errors = 0
        
        try:
            for message in test_data:
                send_start = time.time()
                
                try:
                    future = producer.send(
                        topic='test-topic',
                        key=message['key'],
                        value=message['payload']
                    )
                    
                    # Wait for acknowledgment
                    record_metadata = future.get(timeout=10)
                    send_end = time.time()
                    
                    latencies.append((send_end - send_start) * 1000)  # Convert to ms
                    
                except KafkaError as e:
                    errors += 1
                    self.framework.logger.error(f"Producer error: {e}")
        
        finally:
            producer.flush()
            producer.close()
        
        return latencies, errors
    
    def _multi_producer_test(self, config: Dict, test_data: List[Dict], 
                           num_producers: int) -> Tuple[List[float], int]:
        """Execute multi-producer concurrent test"""
        
        # Split data among producers
        chunk_size = len(test_data) // num_producers
        data_chunks = [
            test_data[i:i + chunk_size] 
            for i in range(0, len(test_data), chunk_size)
        ]
        
        all_latencies = []
        total_errors = 0
        
        with ThreadPoolExecutor(max_workers=num_producers) as executor:
            futures = [
                executor.submit(self._single_producer_test, config, chunk)
                for chunk in data_chunks
            ]
            
            for future in as_completed(futures):
                latencies, errors = future.result()
                all_latencies.extend(latencies)
                total_errors += errors
        
        return all_latencies, total_errors
    
    def test_producer_reliability(self) -> Dict[str, Any]:
        """Test producer reliability under failure conditions"""
        
        with self.framework.test_environment("producer_reliability"):
            results = {}
            
            # Test 1: Network partition simulation
            results['network_partition'] = self._test_network_partition_recovery()
            
            # Test 2: Broker failure simulation
            results['broker_failure'] = self._test_broker_failure_recovery()
            
            # Test 3: Exactly-once semantics
            results['exactly_once'] = self._test_exactly_once_semantics()
            
            # Test 4: Message ordering
            results['message_ordering'] = self._test_message_ordering()
            
            return results
    
    def _test_network_partition_recovery(self) -> Dict[str, Any]:
        """Test producer behavior during network partitions"""
        
        # Configure producer with retries
        producer_config = {
            **self.producer_configs,
            'retries': 10,
            'retry_backoff_ms': 1000,
            'request_timeout_ms': 30000,
            'acks': 'all'
        }
        
        producer = KafkaProducer(**producer_config)
        
        messages_sent_before = 100
        messages_sent_during = 50
        messages_sent_after = 100
        
        results = {
            'messages_before_partition': 0,
            'messages_during_partition': 0,
            'messages_after_partition': 0,
            'total_lost_messages': 0
        }
        
        try:
            # Send messages before partition
            for i in range(messages_sent_before):
                future = producer.send('test-topic', value={'id': i, 'phase': 'before'})
                future.get(timeout=10)
                results['messages_before_partition'] += 1
            
            # Simulate network partition (using Docker network manipulation)
            self._simulate_network_partition(True)
            
            # Send messages during partition
            partition_start = time.time()
            for i in range(messages_sent_during):
                try:
                    future = producer.send('test-topic', value={'id': i, 'phase': 'during'})
                    future.get(timeout=5)
                    results['messages_during_partition'] += 1
                except Exception:
                    pass  # Expected failures during partition
            
            # Restore network
            self._simulate_network_partition(False)
            time.sleep(5)  # Allow recovery
            
            # Send messages after partition
            for i in range(messages_sent_after):
                future = producer.send('test-topic', value={'id': i, 'phase': 'after'})
                future.get(timeout=10)
                results['messages_after_partition'] += 1
            
            # Calculate lost messages
            expected_total = messages_sent_before + messages_sent_during + messages_sent_after
            actual_total = sum(results.values()) - results['total_lost_messages']
            results['total_lost_messages'] = expected_total - actual_total
            
        finally:
            producer.close()
            self._simulate_network_partition(False)  # Ensure network is restored
        
        return results
    
    def _test_exactly_once_semantics(self) -> Dict[str, Any]:
        """Test exactly-once delivery semantics"""
        
        # Configure transactional producer
        producer_config = {
            **self.producer_configs,
            'transactional_id': f'test-transaction-{uuid.uuid4()}',
            'enable_idempotence': True,
            'acks': 'all',
            'retries': 10
        }
        
        producer = KafkaProducer(**producer_config)
        producer.init_transactions()
        
        test_messages = [
            {'id': i, 'data': f'message_{i}'}
            for i in range(100)
        ]
        
        results = {
            'messages_sent': 0,
            'transactions_committed': 0,
            'transactions_aborted': 0,
            'duplicate_test_passed': False
        }
        
        try:
            # Test successful transaction
            producer.begin_transaction()
            
            for message in test_messages:
                producer.send('test-topic', value=message)
                results['messages_sent'] += 1
            
            producer.commit_transaction()
            results['transactions_committed'] += 1
            
            # Test transaction abort
            producer.begin_transaction()
            
            for i in range(10):
                producer.send('test-topic', value={'id': f'abort_{i}'})
            
            producer.abort_transaction()
            results['transactions_aborted'] += 1
            
            # Test duplicate handling (idempotence)
            results['duplicate_test_passed'] = self._test_idempotent_producer()
            
        finally:
            producer.close()
        
        return results
    
    def _generate_test_messages(self, count: int) -> List[Dict]:
        """Generate test messages with realistic payloads"""
        messages = []
        
        for i in range(count):
            message = {
                'key': f'key_{i % 1000}',  # Create key distribution
                'payload': {
                    'id': i,
                    'timestamp': time.time(),
                    'user_id': f'user_{i % 10000}',
                    'event_type': ['login', 'purchase', 'view', 'click'][i % 4],
                    'data': {
                        'amount': round(np.random.uniform(10, 1000), 2),
                        'category': ['electronics', 'books', 'clothing'][i % 3],
                        'metadata': {
                            'session_id': str(uuid.uuid4()),
                            'ip_address': f'192.168.1.{i % 255}',
                            'user_agent': 'test-agent'
                        }
                    }
                }
            }
            messages.append(message)
        
        return messages
    
    def _simulate_network_partition(self, enable: bool):
        """Simulate network partition using Docker network manipulation"""
        try:
            if enable:
                # Block traffic to Kafka brokers
                self.framework.docker_client.containers.run(
                    'nicolaka/netshoot',
                    command='iptables -A OUTPUT -p tcp --dport 9092 -j DROP',
                    privileged=True,
                    network_mode='host',
                    remove=True
                )
            else:
                # Restore traffic
                self.framework.docker_client.containers.run(
                    'nicolaka/netshoot',
                    command='iptables -D OUTPUT -p tcp --dport 9092 -j DROP',
                    privileged=True,
                    network_mode='host',
                    remove=True
                )
        except Exception as e:
            self.framework.logger.warning(f"Network simulation error: {e}")
```

---

## Kafka Consumer Testing

### Consumer Group and Partition Testing

```python
# consumer_tests.py
import threading
import queue
from collections import defaultdict
from typing import Set, Dict, List

class KafkaConsumerTester:
    """Comprehensive Kafka Consumer testing suite"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
        self.consumer_configs = {
            'bootstrap_servers': framework.cluster_config.brokers,
            'value_deserializer': lambda m: json.loads(m.decode('utf-8')),
            'key_deserializer': lambda m: m.decode('utf-8') if m else None,
            'auto_offset_reset': 'earliest',
            'enable_auto_commit': False
        }
    
    def test_consumer_group_coordination(self, 
                                       num_consumers: int = 3,
                                       num_partitions: int = 6,
                                       messages_per_partition: int = 1000) -> Dict[str, Any]:
        """Test consumer group coordination and partition assignment"""
        
        with self.framework.test_environment("consumer_group_coordination"):
            
            # Create topic with specified partitions
            topic_name = 'consumer-group-test'
            self._create_partitioned_topic(topic_name, num_partitions)
            
            # Produce messages to all partitions
            self._produce_partitioned_messages(topic_name, num_partitions, messages_per_partition)
            
            # Test consumer group coordination
            results = self._test_consumer_group_behavior(
                topic_name, num_consumers, num_partitions
            )
            
            return results
    
    def _test_consumer_group_behavior(self, 
                                    topic: str, 
                                    num_consumers: int, 
                                    num_partitions: int) -> Dict[str, Any]:
        """Test consumer group partition assignment and rebalancing"""
        
        consumer_group = f'test-group-{uuid.uuid4()}'
        message_queues = [queue.Queue() for _ in range(num_consumers)]
        consumer_threads = []
        
        results = {
            'partition_assignments': defaultdict(set),
            'messages_consumed_per_consumer': defaultdict(int),
            'rebalance_events': 0,
            'total_messages_consumed': 0,
            'consumer_lag': defaultdict(int)
        }
        
        # Start consumers
        for i in range(num_consumers):
            consumer_config = {
                **self.consumer_configs,
                'group_id': consumer_group,
                'client_id': f'consumer-{i}'
            }
            
            thread = threading.Thread(
                target=self._consumer_worker,
                args=(consumer_config, topic, message_queues[i], results, i)
            )
            thread.daemon = True
            thread.start()
            consumer_threads.append(thread)
        
        # Let consumers run for test duration
        time.sleep(30)
        
        # Test rebalancing by adding/removing consumers
        results['rebalance_events'] += self._test_consumer_rebalancing(
            consumer_group, topic, num_consumers
        )
        
        # Stop all consumers
        for q in message_queues:
            q.put('STOP')
        
        for thread in consumer_threads:
            thread.join(timeout=10)
        
        # Verify partition assignment distribution
        results['partition_distribution_score'] = self._calculate_partition_distribution_score(
            results['partition_assignments'], num_partitions
        )
        
        return results
    
    def _consumer_worker(self, config: Dict, topic: str, message_queue: queue.Queue, 
                        results: Dict, consumer_id: int):
        """Worker function for consumer thread"""
        
        consumer = KafkaConsumer(topic, **config)
        
        try:
            while True:
                try:
                    # Check for stop signal
                    if not message_queue.empty():
                        signal = message_queue.get_nowait()
                        if signal == 'STOP':
                            break
                except queue.Empty:
                    pass
                
                # Poll for messages
                message_batch = consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    # Track partition assignment
                    results['partition_assignments'][consumer_id].add(topic_partition.partition)
                    
                    for message in messages:
                        results['messages_consumed_per_consumer'][consumer_id] += 1
                        results['total_messages_consumed'] += 1
                
                # Commit offsets
                consumer.commit()
                
        except Exception as e:
            self.framework.logger.error(f"Consumer {consumer_id} error: {e}")
        finally:
            consumer.close()
    
    def test_consumer_performance(self, 
                                messages_count: int = 100000,
                                batch_size: int = 500) -> TestMetrics:
        """Test consumer performance and throughput"""
        
        with self.framework.test_environment("consumer_performance"):
            topic_name = 'performance-test'
            
            # Produce test messages
            self._produce_test_messages(topic_name, messages_count)
            
            # Configure high-performance consumer
            consumer_config = {
                **self.consumer_configs,
                'group_id': f'perf-test-{uuid.uuid4()}',
                'fetch_min_bytes': 1024 * 50,  # 50KB minimum fetch
                'fetch_max_wait_ms': 500,
                'max_poll_records': batch_size,
                'session_timeout_ms': 30000,
                'heartbeat_interval_ms': 3000
            }
            
            consumer = KafkaConsumer(topic_name, **consumer_config)
            
            messages_consumed = 0
            latencies = []
            start_time = time.time()
            
            try:
                while messages_consumed < messages_count:
                    poll_start = time.time()
                    message_batch = consumer.poll(timeout_ms=10000)
                    poll_end = time.time()
                    
                    if not message_batch:
                        break
                    
                    batch_size_actual = sum(len(messages) for messages in message_batch.values())
                    messages_consumed += batch_size_actual
                    
                    # Calculate batch processing latency
                    if batch_size_actual > 0:
                        latencies.append((poll_end - poll_start) * 1000)
                    
                    # Commit offsets
                    consumer.commit()
                
            finally:
                consumer.close()
            
            end_time = time.time()
            duration = end_time - start_time
            
            # Calculate performance metrics
            throughput = messages_consumed / duration
            latency_stats = self.framework.metrics_collector.calculate_latency_percentiles(latencies)
            
            return self.framework.metrics_collector.generate_test_report({
                'throughput': throughput,
                'messages_processed': messages_consumed,
                **latency_stats,
                'avg_cpu': psutil.cpu_percent(),
                'avg_memory': psutil.virtual_memory().used / (1024 * 1024)
            })
    
    def test_consumer_lag_monitoring(self) -> Dict[str, Any]:
        """Test consumer lag monitoring and alerting"""
        
        with self.framework.test_environment("consumer_lag_monitoring"):
            topic_name = 'lag-test'
            consumer_group = f'lag-test-group-{uuid.uuid4()}'
            
            # Produce messages continuously
            producer_thread = threading.Thread(
                target=self._continuous_producer,
                args=(topic_name, 100, 0.1)  # 100 msgs/sec
            )
            producer_thread.daemon = True
            producer_thread.start()
            
            # Start slow consumer
            consumer_config = {
                **self.consumer_configs,
                'group_id': consumer_group,
                'max_poll_records': 10  # Process slowly
            }
            
            lag_measurements = []
            
            consumer = KafkaConsumer(topic_name, **consumer_config)
            
            try:
                for _ in range(30):  # Monitor for 30 seconds
                    # Consume some messages slowly
                    message_batch = consumer.poll(timeout_ms=1000)
                    if message_batch:
                        time.sleep(0.5)  # Simulate slow processing
                        consumer.commit()
                    
                    # Measure lag
                    lag_info = self._measure_consumer_lag(topic_name, consumer_group)
                    lag_measurements.append(lag_info)
                    
                    time.sleep(1)
                
            finally:
                consumer.close()
            
            # Analyze lag patterns
            results = self._analyze_lag_patterns(lag_measurements)
            
            return results
    
    def _measure_consumer_lag(self, topic: str, consumer_group: str) -> Dict[str, Any]:
        """Measure consumer lag for specific topic and group"""
        
        # Get topic partitions
        metadata = self.framework.admin_client.describe_topics([topic])
        partitions = list(metadata[topic].partitions.keys())
        
        # Create temporary consumer to get offsets
        temp_consumer = KafkaConsumer(
            bootstrap_servers=self.framework.cluster_config.brokers,
            group_id=None  # Don't join group
        )
        
        try:
            # Get high water marks (latest offsets)
            topic_partitions = [
                TopicPartition(topic, p) for p in partitions
            ]
            high_water_marks = temp_consumer.end_offsets(topic_partitions)
            
            # Get consumer group offsets
            group_offsets = self.framework.admin_client.list_consumer_group_offsets(
                consumer_group
            )
            
            total_lag = 0
            partition_lags = {}
            
            for tp in topic_partitions:
                high_water_mark = high_water_marks[tp]
                consumer_offset = group_offsets.get(tp, 0)
                
                if hasattr(consumer_offset, 'offset'):
                    consumer_offset = consumer_offset.offset
                
                partition_lag = high_water_mark - consumer_offset
                partition_lags[tp.partition] = partition_lag
                total_lag += partition_lag
            
            return {
                'timestamp': time.time(),
                'total_lag': total_lag,
                'partition_lags': partition_lags,
                'avg_lag_per_partition': total_lag / len(partitions) if partitions else 0
            }
            
        finally:
            temp_consumer.close()
```

---

## Scalability Testing

### Horizontal and Vertical Scaling Tests

```python
# scalability_tests.py
import matplotlib.pyplot as plt
import seaborn as sns
from concurrent.futures import ProcessPoolExecutor

class KafkaScalabilityTester:
    """Comprehensive scalability testing for Kafka clusters"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
        self.scaling_results = []
    
    def test_horizontal_scaling(self, 
                              max_producers: int = 20,
                              max_consumers: int = 20,
                              messages_per_test: int = 50000) -> Dict[str, Any]:
        """Test horizontal scaling by increasing producer/consumer count"""
        
        scaling_scenarios = [
            {'producers': p, 'consumers': c}
            for p in range(1, max_producers + 1, 2)
            for c in range(1, max_consumers + 1, 2)
        ]
        
        results = {
            'scenarios': [],
            'throughput_matrix': {},
            'latency_matrix': {},
            'resource_usage_matrix': {}
        }
        
        for scenario in scaling_scenarios:
            self.framework.logger.info(f"Testing scenario: {scenario}")
            
            with self.framework.test_environment(f"scaling_{scenario}"):
                # Run scaling test
                metrics = self._run_scaling_scenario(
                    scenario['producers'], 
                    scenario['consumers'], 
                    messages_per_test
                )
                
                scenario_key = f"P{scenario['producers']}_C{scenario['consumers']}"
                results['scenarios'].append(scenario)
                results['throughput_matrix'][scenario_key] = metrics.throughput_msgs_per_sec
                results['latency_matrix'][scenario_key] = metrics.latency_p95
                results['resource_usage_matrix'][scenario_key] = {
                    'cpu': metrics.cpu_usage_percent,
                    'memory': metrics.memory_usage_mb
                }
        
        # Generate scaling analysis
        results['scaling_analysis'] = self._analyze_scaling_patterns(results)
        
        return results
    
    def _run_scaling_scenario(self, num_producers: int, num_consumers: int, 
                            message_count: int) -> TestMetrics:
        """Execute a specific scaling scenario"""
        
        topic_name = f'scaling-test-{uuid.uuid4()}'
        
        # Create topic with appropriate partitions
        partitions = max(num_consumers, 12)  # Ensure enough partitions
        self._create_topic_with_partitions(topic_name, partitions)
        
        # Start consumers first
        consumer_threads = []
        consumer_results = queue.Queue()
        
        for i in range(num_consumers):
            consumer_config = {
                'bootstrap_servers': self.framework.cluster_config.brokers,
                'group_id': f'scaling-group-{uuid.uuid4()}',
                'client_id': f'consumer-{i}',
                'auto_offset_reset': 'earliest',
                'enable_auto_commit': True,
                'value_deserializer': lambda m: json.loads(m.decode('utf-8'))
            }
            
            thread = threading.Thread(
                target=self._scaling_consumer_worker,
                args=(consumer_config, topic_name, consumer_results, message_count // num_consumers)
            )
            thread.start()
            consumer_threads.append(thread)
        
        time.sleep(2)  # Let consumers initialize
        
        # Start producers
        producer_latencies = []
        start_time = time.time()
        
        with ThreadPoolExecutor(max_workers=num_producers) as executor:
            producer_futures = []
            
            for i in range(num_producers):
                producer_config = {
                    'bootstrap_servers': self.framework.cluster_config.brokers,
                    'client_id': f'producer-{i}',
                    'value_serializer': lambda v: json.dumps(v).encode('utf-8'),
                    'batch_size': 16384,
                    'linger_ms': 5,
                    'compression_type': 'snappy'
                }
                
                messages_per_producer = message_count // num_producers
                future = executor.submit(
                    self._scaling_producer_worker,
                    producer_config, topic_name, messages_per_producer, i
                )
                producer_futures.append(future)
            
            # Collect producer results
            for future in as_completed(producer_futures):
                latencies = future.result()
                producer_latencies.extend(latencies)
        
        end_time = time.time()
        
        # Wait for consumers to finish
        for thread in consumer_threads:
            thread.join(timeout=30)
        
        # Calculate metrics
        duration = end_time - start_time
        throughput = message_count / duration
        
        latency_stats = self.framework.metrics_collector.calculate_latency_percentiles(
            producer_latencies
        )
        
        return TestMetrics(
            throughput_msgs_per_sec=throughput,
            latency_p50=latency_stats['p50'],
            latency_p95=latency_stats['p95'],
            latency_p99=latency_stats['p99'],
            cpu_usage_percent=psutil.cpu_percent(),
            memory_usage_mb=psutil.virtual_memory().used / (1024 * 1024),
            network_io_mb=psutil.net_io_counters().bytes_sent / (1024 * 1024),
            error_rate_percent=0,  # Calculate from actual errors
            duration_seconds=duration
        )
    
    def test_partition_scaling(self, partition_counts: List[int] = [1, 3, 6, 12, 24]) -> Dict[str, Any]:
        """Test impact of partition count on performance"""
        
        results = {
            'partition_performance': {},
            'optimal_partition_count': None,
            'scaling_efficiency': {}
        }
        
        base_message_count = 10000
        
        for partition_count in partition_counts:
            self.framework.logger.info(f"Testing {partition_count} partitions")
            
            with self.framework.test_environment(f"partition_test_{partition_count}"):
                topic_name = f'partition-test-{partition_count}'
                
                # Create topic with specific partition count
                self._create_topic_with_partitions(topic_name, partition_count)
                
                # Test with optimal consumer count (equal to partitions)
                metrics = self._run_partition_test(
                    topic_name, partition_count, base_message_count
                )
                
                results['partition_performance'][partition_count] = {
                    'throughput': metrics.throughput_msgs_per_sec,
                    'latency_p95': metrics.latency_p95,
                    'cpu_usage': metrics.cpu_usage_percent
                }
        
        # Analyze optimal partition count
        results['optimal_partition_count'] = self._find_optimal_partition_count(
            results['partition_performance']
        )
        
        return results
    
    def test_cluster_scaling(self, broker_counts: List[int] = [1, 3, 5]) -> Dict[str, Any]:
        """Test cluster scaling with different broker counts"""
        
        results = {
            'broker_performance': {},
            'replication_impact': {},
            'fault_tolerance_metrics': {}
        }
        
        for broker_count in broker_counts:
            self.framework.logger.info(f"Testing {broker_count} brokers")
            
            # This would require dynamic cluster management
            # For interview purposes, we'll simulate the concept
            cluster_metrics = self._simulate_cluster_scaling_test(broker_count)
            
            results['broker_performance'][broker_count] = cluster_metrics
        
        return results
    
    def _analyze_scaling_patterns(self, results: Dict) -> Dict[str, Any]:
        """Analyze scaling patterns and identify bottlenecks"""
        
        analysis = {
            'linear_scaling_range': None,
            'bottleneck_points': [],
            'optimal_configurations': [],
            'scaling_efficiency': {}
        }
        
        # Convert results to DataFrame for analysis
        data = []
        for scenario in results['scenarios']:
            key = f"P{scenario['producers']}_C{scenario['consumers']}"
            data.append({
                'producers': scenario['producers'],
                'consumers': scenario['consumers'],
                'throughput': results['throughput_matrix'][key],
                'latency': results['latency_matrix'][key],
                'cpu': results['resource_usage_matrix'][key]['cpu'],
                'memory': results['resource_usage_matrix'][key]['memory']
            })
        
        df = pd.DataFrame(data)
        
        # Find linear scaling range
        analysis['linear_scaling_range'] = self._find_linear_scaling_range(df)
        
        # Identify bottlenecks
        analysis['bottleneck_points'] = self._identify_bottlenecks(df)
        
        # Find optimal configurations
        analysis['optimal_configurations'] = self._find_optimal_configs(df)
        
        return analysis
    
    def _find_linear_scaling_range(self, df: pd.DataFrame) -> Dict[str, Any]:
        """Find the range where throughput scales linearly"""
        
        # Calculate scaling efficiency
        df['total_clients'] = df['producers'] + df['consumers']
        df['throughput_per_client'] = df['throughput'] / df['total_clients']
        
        # Find where efficiency drops below threshold
        efficiency_threshold = 0.8
        baseline_efficiency = df['throughput_per_client'].max()
        
        linear_range = df[
            df['throughput_per_client'] >= (baseline_efficiency * efficiency_threshold)
        ]
        
        return {
            'max_linear_clients': linear_range['total_clients'].max(),
            'efficiency_threshold': efficiency_threshold,
            'baseline_efficiency': baseline_efficiency
        }
    
    def _identify_bottlenecks(self, df: pd.DataFrame) -> List[Dict[str, Any]]:
        """Identify performance bottlenecks"""
        
        bottlenecks = []
        
        # CPU bottleneck
        cpu_threshold = 80
        cpu_bottlenecks = df[df['cpu'] > cpu_threshold]
        if not cpu_bottlenecks.empty:
            bottlenecks.append({
                'type': 'CPU',
                'threshold': cpu_threshold,
                'affected_configs': cpu_bottlenecks[['producers', 'consumers']].to_dict('records')
            })
        
        # Memory bottleneck
        memory_threshold = df['memory'].quantile(0.9)
        memory_bottlenecks = df[df['memory'] > memory_threshold]
        if not memory_bottlenecks.empty:
            bottlenecks.append({
                'type': 'Memory',
                'threshold': memory_threshold,
                'affected_configs': memory_bottlenecks[['producers', 'consumers']].to_dict('records')
            })
        
        # Latency bottleneck
        latency_threshold = df['latency'].quantile(0.9)
        latency_bottlenecks = df[df['latency'] > latency_threshold]
        if not latency_bottlenecks.empty:
            bottlenecks.append({
                'type': 'Latency',
                'threshold': latency_threshold,
                'affected_configs': latency_bottlenecks[['producers', 'consumers']].to_dict('records')
            })
        
        return bottlenecks

---

## Performance Testing

### End-to-End Performance Validation

```python
# performance_tests.py
import statistics
from dataclasses import dataclass
from typing import List, Dict, Any, Tuple
import asyncio

@dataclass
class PerformanceTarget:
    """Performance targets for validation"""
    min_throughput_msgs_per_sec: float
    max_latency_p95_ms: float
    max_cpu_usage_percent: float
    max_memory_usage_mb: float
    max_error_rate_percent: float

class KafkaPerformanceTester:
    """Comprehensive performance testing suite"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
        self.performance_targets = {
            'high_throughput': PerformanceTarget(
                min_throughput_msgs_per_sec=10000,
                max_latency_p95_ms=100,
                max_cpu_usage_percent=80,
                max_memory_usage_mb=2048,
                max_error_rate_percent=0.1
            ),
            'low_latency': PerformanceTarget(
                min_throughput_msgs_per_sec=5000,
                max_latency_p95_ms=10,
                max_cpu_usage_percent=70,
                max_memory_usage_mb=1024,
                max_error_rate_percent=0.01
            ),
            'balanced': PerformanceTarget(
                min_throughput_msgs_per_sec=7500,
                max_latency_p95_ms=50,
                max_cpu_usage_percent=75,
                max_memory_usage_mb=1536,
                max_error_rate_percent=0.05
            )
        }
    
    def test_end_to_end_performance(self, 
                                  test_duration_seconds: int = 300,
                                  target_profile: str = 'balanced') -> Dict[str, Any]:
        """Test end-to-end pipeline performance"""
        
        target = self.performance_targets[target_profile]
        
        with self.framework.test_environment("e2e_performance"):
            
            # Setup performance test pipeline
            pipeline_config = self._setup_performance_pipeline()
            
            # Run sustained load test
            results = self._run_sustained_load_test(
                pipeline_config, test_duration_seconds
            )
            
            # Validate against targets
            validation_results = self._validate_performance_targets(results, target)
            
            # Generate performance report
            report = self._generate_performance_report(results, validation_results)
            
            return report
    
    def _setup_performance_pipeline(self) -> Dict[str, Any]:
        """Setup optimized pipeline configuration"""
        
        return {
            'topics': {
                'input_topic': {
                    'partitions': 12,
                    'replication_factor': 3,
                    'config': {
                        'compression.type': 'snappy',
                        'min.insync.replicas': 2
                    }
                },
                'output_topic': {
                    'partitions': 12,
                    'replication_factor': 3,
                    'config': {
                        'compression.type': 'snappy',
                        'min.insync.replicas': 2
                    }
                }
            },
            'producers': {
                'count': 5,
                'config': {
                    'batch_size': 32768,
                    'linger_ms': 10,
                    'compression_type': 'snappy',
                    'acks': 1,
                    'retries': 3,
                    'max_in_flight_requests_per_connection': 5
                }
            },
            'consumers': {
                'count': 8,
                'config': {
                    'fetch_min_bytes': 50000,
                    'fetch_max_wait_ms': 500,
                    'max_poll_records': 1000,
                    'session_timeout_ms': 30000
                }
            }
        }
    
    def _run_sustained_load_test(self, config: Dict, duration_seconds: int) -> Dict[str, Any]:
        """Run sustained load test for specified duration"""
        
        results = {
            'metrics_timeline': [],
            'throughput_samples': [],
            'latency_samples': [],
            'error_events': [],
            'resource_usage': []
        }
        
        # Start metrics collection
        metrics_thread = threading.Thread(
            target=self._collect_continuous_metrics,
            args=(results, duration_seconds)
        )
        metrics_thread.start()
        
        # Start producers
        producer_threads = []
        for i in range(config['producers']['count']):
            thread = threading.Thread(
                target=self._performance_producer_worker,
                args=(config['producers']['config'], results, duration_seconds, i)
            )
            thread.start()
            producer_threads.append(thread)
        
        # Start consumers
        consumer_threads = []
        for i in range(config['consumers']['count']):
            thread = threading.Thread(
                target=self._performance_consumer_worker,
                args=(config['consumers']['config'], results, duration_seconds, i)
            )
            thread.start()
            consumer_threads.append(thread)
        
        # Wait for test completion
        for thread in producer_threads + consumer_threads:
            thread.join()
        
        metrics_thread.join()
        
        return results
    
    def _performance_producer_worker(self, config: Dict, results: Dict, 
                                   duration: int, worker_id: int):
        """High-performance producer worker"""
        
        producer_config = {
            'bootstrap_servers': self.framework.cluster_config.brokers,
            'client_id': f'perf-producer-{worker_id}',
            'value_serializer': lambda v: json.dumps(v).encode('utf-8'),
            **config
        }
        
        producer = KafkaProducer(**producer_config)
        
        start_time = time.time()
        message_count = 0
        
        try:
            while time.time() - start_time < duration:
                # Generate realistic message
                message = self._generate_performance_message(message_count, worker_id)
                
                send_start = time.time()
                
                try:
                    future = producer.send('input_topic', value=message)
                    record_metadata = future.get(timeout=1)
                    
                    send_end = time.time()
                    latency = (send_end - send_start) * 1000
                    
                    results['latency_samples'].append({
                        'timestamp': send_end,
                        'latency_ms': latency,
                        'worker_id': worker_id
                    })
                    
                    message_count += 1
                    
                except Exception as e:
                    results['error_events'].append({
                        'timestamp': time.time(),
                        'error': str(e),
                        'worker_id': worker_id,
                        'type': 'producer'
                    })
                
                # Control message rate
                time.sleep(0.001)  # 1ms between messages
        
        finally:
            producer.flush()
            producer.close()
            
            results['throughput_samples'].append({
                'worker_id': worker_id,
                'type': 'producer',
                'messages_processed': message_count,
                'duration': time.time() - start_time
            })
    
    def _performance_consumer_worker(self, config: Dict, results: Dict, 
                                   duration: int, worker_id: int):
        """High-performance consumer worker"""
        
        consumer_config = {
            'bootstrap_servers': self.framework.cluster_config.brokers,
            'group_id': 'performance-test-group',
            'client_id': f'perf-consumer-{worker_id}',
            'value_deserializer': lambda m: json.loads(m.decode('utf-8')),
            'auto_offset_reset': 'earliest',
            'enable_auto_commit': True,
            **config
        }
        
        consumer = KafkaConsumer('input_topic', **consumer_config)
        
        start_time = time.time()
        message_count = 0
        
        try:
            while time.time() - start_time < duration:
                message_batch = consumer.poll(timeout_ms=1000)
                
                if message_batch:
                    batch_start = time.time()
                    
                    for topic_partition, messages in message_batch.items():
                        for message in messages:
                            # Simulate message processing
                            self._process_performance_message(message.value)
                            message_count += 1
                    
                    batch_end = time.time()
                    processing_time = (batch_end - batch_start) * 1000
                    
                    results['latency_samples'].append({
                        'timestamp': batch_end,
                        'processing_time_ms': processing_time,
                        'batch_size': sum(len(msgs) for msgs in message_batch.values()),
                        'worker_id': worker_id
                    })
        
        except Exception as e:
            results['error_events'].append({
                'timestamp': time.time(),
                'error': str(e),
                'worker_id': worker_id,
                'type': 'consumer'
            })
        
        finally:
            consumer.close()
            
            results['throughput_samples'].append({
                'worker_id': worker_id,
                'type': 'consumer',
                'messages_processed': message_count,
                'duration': time.time() - start_time
            })
    
    def test_stress_conditions(self) -> Dict[str, Any]:
        """Test system behavior under stress conditions"""
        
        stress_tests = {
            'memory_pressure': self._test_memory_pressure(),
            'cpu_saturation': self._test_cpu_saturation(),
            'network_congestion': self._test_network_congestion(),
            'disk_io_pressure': self._test_disk_io_pressure()
        }
        
        return stress_tests
    
    def _test_memory_pressure(self) -> Dict[str, Any]:
        """Test behavior under memory pressure"""
        
        with self.framework.test_environment("memory_pressure"):
            
            # Create large message payloads
            large_messages = [
                {'id': i, 'data': 'x' * 10000}  # 10KB messages
                for i in range(10000)
            ]
            
            # Monitor memory usage during test
            memory_samples = []
            
            def memory_monitor():
                while True:
                    memory_samples.append({
                        'timestamp': time.time(),
                        'memory_mb': psutil.virtual_memory().used / (1024 * 1024),
                        'memory_percent': psutil.virtual_memory().percent
                    })
                    time.sleep(1)
            
            monitor_thread = threading.Thread(target=memory_monitor)
            monitor_thread.daemon = True
            monitor_thread.start()
            
            # Run test with large messages
            start_time = time.time()
            
            producer = KafkaProducer(
                bootstrap_servers=self.framework.cluster_config.brokers,
                value_serializer=lambda v: json.dumps(v).encode('utf-8'),
                batch_size=1024 * 1024,  # 1MB batches
                buffer_memory=64 * 1024 * 1024  # 64MB buffer
            )
            
            try:
                for message in large_messages:
                    producer.send('memory-test-topic', value=message)
                
                producer.flush()
                
            finally:
                producer.close()
            
            end_time = time.time()
            
            return {
                'duration': end_time - start_time,
                'messages_sent': len(large_messages),
                'memory_samples': memory_samples[-60:],  # Last 60 samples
                'peak_memory_mb': max(s['memory_mb'] for s in memory_samples),
                'avg_memory_mb': statistics.mean(s['memory_mb'] for s in memory_samples)
            }

---

## Streaming Pipeline Validation

### Real-time Stream Processing Tests

```python
# streaming_pipeline_tests.py
from kafka.structs import TopicPartition
import asyncio
from datetime import datetime, timedelta

class StreamingPipelineValidator:
    """Validate streaming pipeline behavior and characteristics"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
    
    def test_real_time_processing(self, 
                                processing_window_ms: int = 5000,
                                expected_latency_ms: int = 100) -> Dict[str, Any]:
        """Test real-time stream processing capabilities"""
        
        with self.framework.test_environment("real_time_processing"):
            
            # Setup streaming pipeline
            input_topic = 'stream-input'
            output_topic = 'stream-output'
            
            # Start stream processor (simulated)
            processor_thread = threading.Thread(
                target=self._stream_processor_worker,
                args=(input_topic, output_topic, processing_window_ms)
            )
            processor_thread.start()
            
            # Generate time-series events
            events = self._generate_time_series_events(1000, interval_ms=10)
            
            # Send events and measure end-to-end latency
            latencies = self._measure_streaming_latency(
                input_topic, output_topic, events
            )
            
            processor_thread.join(timeout=30)
            
            # Analyze streaming performance
            results = {
                'avg_latency_ms': statistics.mean(latencies),
                'p95_latency_ms': np.percentile(latencies, 95),
                'p99_latency_ms': np.percentile(latencies, 99),
                'max_latency_ms': max(latencies),
                'events_processed': len(events),
                'latency_sla_compliance': sum(1 for l in latencies if l <= expected_latency_ms) / len(latencies)
            }
            
            return results
    
    def test_watermarking_behavior(self) -> Dict[str, Any]:
        """Test watermarking and late event handling"""
        
        with self.framework.test_environment("watermarking_test"):
            
            # Generate events with various timestamps
            events = []
            base_time = datetime.now()
            
            # Normal events
            for i in range(100):
                events.append({
                    'id': i,
                    'timestamp': (base_time + timedelta(seconds=i)).isoformat(),
                    'value': i * 10,
                    'type': 'normal'
                })
            
            # Late arriving events
            for i in range(10):
                late_time = base_time + timedelta(seconds=i * 5 - 30)  # 30 seconds late
                events.append({
                    'id': f'late_{i}',
                    'timestamp': late_time.isoformat(),
                    'value': i * 100,
                    'type': 'late'
                })
            
            # Out of order events
            for i in range(10):
                ooo_time = base_time + timedelta(seconds=50 + (10 - i))  # Reverse order
                events.append({
                    'id': f'ooo_{i}',
                    'timestamp': ooo_time.isoformat(),
                    'value': i * 50,
                    'type': 'out_of_order'
                })
            
            # Process events through watermarking pipeline
            results = self._test_watermarking_pipeline(events)
            
            return results
    
    def test_state_management(self) -> Dict[str, Any]:
        """Test stateful stream processing"""
        
        with self.framework.test_environment("state_management"):
            
            # Generate user session events
            session_events = self._generate_session_events(100, 10)  # 100 events, 10 users
            
            # Process through stateful pipeline
            state_results = self._test_stateful_processing(session_events)
            
            return state_results
    
    def test_backpressure_handling(self) -> Dict[str, Any]:
        """Test backpressure and flow control"""
        
        with self.framework.test_environment("backpressure_test"):
            
            # Create fast producer and slow consumer scenario
            fast_producer_rate = 1000  # msgs/sec
            slow_consumer_rate = 100   # msgs/sec
            
            results = self._test_backpressure_scenario(
                fast_producer_rate, slow_consumer_rate
            )
            
            return results
    
    def _stream_processor_worker(self, input_topic: str, output_topic: str, 
                               window_ms: int):
        """Simulated stream processor worker"""
        
        consumer = KafkaConsumer(
            input_topic,
            bootstrap_servers=self.framework.cluster_config.brokers,
            group_id='stream-processor',
            value_deserializer=lambda m: json.loads(m.decode('utf-8')),
            auto_offset_reset='earliest'
        )
        
        producer = KafkaProducer(
            bootstrap_servers=self.framework.cluster_config.brokers,
            value_serializer=lambda v: json.dumps(v).encode('utf-8')
        )
        
        window_buffer = []
        last_window_time = time.time()
        
        try:
            for message in consumer:
                event = message.value
                window_buffer.append(event)
                
                current_time = time.time()
                
                # Process window when time threshold reached
                if (current_time - last_window_time) * 1000 >= window_ms:
                    if window_buffer:
                        # Aggregate events in window
                        aggregated = self._aggregate_window_events(window_buffer)
                        
                        # Send aggregated result
                        producer.send(output_topic, value=aggregated)
                        
                        window_buffer = []
                        last_window_time = current_time
        
        finally:
            consumer.close()
            producer.close()
    
    def _measure_streaming_latency(self, input_topic: str, output_topic: str, 
                                 events: List[Dict]) -> List[float]:
        """Measure end-to-end streaming latency"""
        
        # Start output consumer
        output_consumer = KafkaConsumer(
            output_topic,
            bootstrap_servers=self.framework.cluster_config.brokers,
            group_id='latency-measurement',
            value_deserializer=lambda m: json.loads(m.decode('utf-8')),
            auto_offset_reset='earliest'
        )
        
        # Send input events
        input_producer = KafkaProducer(
            bootstrap_servers=self.framework.cluster_config.brokers,
            value_serializer=lambda v: json.dumps(v).encode('utf-8')
        )
        
        event_timestamps = {}
        latencies = []
        
        try:
            # Send events with timestamps
            for event in events:
                send_time = time.time()
                event['send_timestamp'] = send_time
                
                input_producer.send(input_topic, value=event)
                event_timestamps[event['id']] = send_time
            
            input_producer.flush()
            
            # Collect processed events and calculate latencies
            processed_count = 0
            timeout_start = time.time()
            
            while processed_count < len(events) and (time.time() - timeout_start) < 60:
                message_batch = output_consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    for message in messages:
                        processed_event = message.value
                        receive_time = time.time()
                        
                        # Calculate latency if this event has a send timestamp
                        if 'original_event_id' in processed_event:
                            original_id = processed_event['original_event_id']
                            if original_id in event_timestamps:
                                latency = (receive_time - event_timestamps[original_id]) * 1000
                                latencies.append(latency)
                                processed_count += 1
        
        finally:
            input_producer.close()
            output_consumer.close()
        
        return latencies
    
    def _generate_time_series_events(self, count: int, interval_ms: int = 100) -> List[Dict]:
        """Generate time-series events for streaming tests"""
        events = []
        base_time = time.time()
        
        for i in range(count):
            event_time = base_time + (i * interval_ms / 1000.0)
            events.append({
                'id': i,
                'timestamp': event_time,
                'value': np.random.uniform(0, 100),
                'sensor_id': f'sensor_{i % 10}',
                'location': f'location_{i % 5}'
            })
        
        return events
    
    def _aggregate_window_events(self, events: List[Dict]) -> Dict:
        """Aggregate events within a processing window"""
        if not events:
            return {}
        
        # Group by sensor_id and calculate aggregates
        sensor_data = defaultdict(list)
        for event in events:
            sensor_data[event['sensor_id']].append(event['value'])
        
        aggregated = {
            'window_start': min(e['timestamp'] for e in events),
            'window_end': max(e['timestamp'] for e in events),
            'event_count': len(events),
            'sensor_aggregates': {}
        }
        
        for sensor_id, values in sensor_data.items():
            aggregated['sensor_aggregates'][sensor_id] = {
                'count': len(values),
                'avg': statistics.mean(values),
                'min': min(values),
                'max': max(values),
                'sum': sum(values)
            }
        
        # Include original event IDs for latency tracking
        aggregated['original_event_ids'] = [e['id'] for e in events]
        
        return aggregated

---

## Batch Pipeline Validation

### Batch Processing Performance Tests

```python
# batch_pipeline_tests.py
import subprocess
import tempfile
import os
from pathlib import Path

class BatchPipelineValidator:
    """Validate batch processing pipelines and job execution"""
    
    def __init__(self, framework: KafkaTestFramework):
        self.framework = framework
        self.batch_configs = {
            'small_batch': {'size': '1MB', 'records': 10000},
            'medium_batch': {'size': '100MB', 'records': 1000000},
            'large_batch': {'size': '1GB', 'records': 10000000}
        }
    
    def test_batch_job_execution(self, batch_size: str = 'medium_batch') -> Dict[str, Any]:
        """Test batch job execution and resource utilization"""
        
        with self.framework.test_environment("batch_job_execution"):
            
            batch_config = self.batch_configs[batch_size]
            
            # Generate batch data
            batch_data = self._generate_batch_data(
                batch_config['records'], 
                batch_config['size']
            )
            
            # Execute batch processing pipeline
            results = self._execute_batch_pipeline(batch_data)
            
            # Validate batch processing results
            validation_results = self._validate_batch_results(results)
            
            return {
                'batch_config': batch_config,
                'execution_results': results,
                'validation_results': validation_results,
                'performance_metrics': self._calculate_batch_performance_metrics(results)
            }
    
    def test_data_completeness(self) -> Dict[str, Any]:
        """Test data completeness in batch processing"""
        
        with self.framework.test_environment("data_completeness"):
            
            # Generate test dataset with known characteristics
            test_data = self._generate_completeness_test_data()
            
            # Process through batch pipeline
            processed_data = self._process_batch_data(test_data)
            
            # Validate completeness
            completeness_results = self._validate_data_completeness(
                test_data, processed_data
            )
            
            return completeness_results
    
    def test_processing_windows(self) -> Dict[str, Any]:
        """Test batch processing with different time windows"""
        
        window_configs = [
            {'window': '1hour', 'overlap': '0min'},
            {'window': '4hour', 'overlap': '30min'},
            {'window': '1day', 'overlap': '1hour'},
            {'window': '1week', 'overlap': '1day'}
        ]
        
        results = {}
        
        for config in window_configs:
            with self.framework.test_environment(f"window_test_{config['window']}"):
                
                # Generate time-windowed data
                windowed_data = self._generate_windowed_data(config)
                
                # Process with specified window configuration
                window_results = self._process_windowed_batch(windowed_data, config)
                
                results[config['window']] = window_results
        
        return results
    
    def test_resource_optimization(self) -> Dict[str, Any]:
        """Test resource optimization for batch jobs"""
        
        optimization_configs = [
            {'memory': '2GB', 'cores': 2, 'parallelism': 4},
            {'memory': '4GB', 'cores': 4, 'parallelism': 8},
            {'memory': '8GB', 'cores': 8, 'parallelism': 16},
            {'memory': '16GB', 'cores': 16, 'parallelism': 32}
        ]
        
        results = {
            'optimization_results': {},
            'optimal_configuration': None,
            'resource_efficiency': {}
        }
        
        base_dataset = self._generate_optimization_test_data()
        
        for config in optimization_configs:
            config_key = f"mem_{config['memory']}_cores_{config['cores']}"
            
            # Execute batch job with specific resource configuration
            execution_results = self._execute_optimized_batch_job(base_dataset, config)
            
            results['optimization_results'][config_key] = execution_results
        
        # Analyze optimal configuration
        results['optimal_configuration'] = self._find_optimal_batch_configuration(
            results['optimization_results']
        )
        
        return results
    
    def _generate_batch_data(self, record_count: int, target_size: str) -> List[Dict]:
        """Generate realistic batch data for testing"""
        
        # Calculate approximate record size to reach target
        size_bytes = self._parse_size_string(target_size)
        record_size = max(100, size_bytes // record_count)  # Minimum 100 bytes per record
        
        batch_data = []
        
        for i in range(record_count):
            # Generate realistic e-commerce transaction data
            record = {
                'transaction_id': f'txn_{i:08d}',
                'timestamp': time.time() - (record_count - i) * 60,  # 1 minute intervals
                'user_id': f'user_{i % 10000}',
                'product_id': f'prod_{i % 1000}',
                'category': ['electronics', 'clothing', 'books', 'home', 'sports'][i % 5],
                'amount': round(np.random.uniform(10, 500), 2),
                'quantity': np.random.randint(1, 10),
                'payment_method': ['credit', 'debit', 'paypal', 'apple_pay'][i % 4],
                'shipping_address': {
                    'street': f'{i % 9999 + 1} Main St',
                    'city': ['New York', 'Los Angeles', 'Chicago', 'Houston'][i % 4],
                    'state': ['NY', 'CA', 'IL', 'TX'][i % 4],
                    'zip': f'{10000 + (i % 90000):05d}'
                },
                'metadata': {
                    'session_id': str(uuid.uuid4()),
                    'user_agent': 'Mozilla/5.0 (compatible; TestBot/1.0)',
                    'ip_address': f'192.168.{(i // 256) % 256}.{i % 256}',
                    'referrer': f'https://example.com/page_{i % 100}'
                }
            }
            
            # Pad record to reach target size
            if len(json.dumps(record).encode()) < record_size:
                padding_size = record_size - len(json.dumps(record).encode())
                record['padding'] = 'x' * max(0, padding_size - 20)  # Account for JSON overhead
            
            batch_data.append(record)
        
        return batch_data
    
    def _execute_batch_pipeline(self, batch_data: List[Dict]) -> Dict[str, Any]:
        """Execute batch processing pipeline"""
        
        start_time = time.time()
        
        # Write batch data to Kafka topic
        topic_name = 'batch-input'
        self._write_batch_to_kafka(batch_data, topic_name)
        
        # Simulate batch processing job
        processing_results = self._simulate_batch_processing(topic_name, len(batch_data))
        
        end_time = time.time()
        
        return {
            'input_records': len(batch_data),
            'processing_time_seconds': end_time - start_time,
            'output_records': processing_results['records_processed'],
            'errors': processing_results['errors'],
            'resource_usage': processing_results['resource_usage'],
            'throughput_records_per_second': len(batch_data) / (end_time - start_time)
        }
    
    def _simulate_batch_processing(self, input_topic: str, expected_records: int) -> Dict[str, Any]:
        """Simulate batch processing job execution"""
        
        consumer = KafkaConsumer(
            input_topic,
            bootstrap_servers=self.framework.cluster_config.brokers,
            group_id='batch-processor',
            value_deserializer=lambda m: json.loads(m.decode('utf-8')),
            auto_offset_reset='earliest',
            consumer_timeout_ms=30000
        )
        
        processed_records = 0
        errors = 0
        resource_samples = []
        
        try:
            start_time = time.time()
            
            for message in consumer:
                try:
                    # Simulate processing logic
                    record = message.value
                    processed_record = self._process_batch_record(record)
                    processed_records += 1
                    
                    # Collect resource usage periodically
                    if processed_records % 1000 == 0:
                        resource_samples.append({
                            'timestamp': time.time(),
                            'cpu_percent': psutil.cpu_percent(),
                            'memory_mb': psutil.virtual_memory().used / (1024 * 1024),
                            'records_processed': processed_records
                        })
                    
                except Exception as e:
                    errors += 1
                    self.framework.logger.error(f"Batch processing error: {e}")
                
                # Break if we've processed expected number of records
                if processed_records >= expected_records:
                    break
            
            processing_time = time.time() - start_time
            
        finally:
            consumer.close()
        
        return {
            'records_processed': processed_records,
            'errors': errors,
            'resource_usage': resource_samples,
            'processing_time': processing_time
        }
    
    def _process_batch_record(self, record: Dict) -> Dict:
        """Process individual batch record (simulate business logic)"""
        
        # Simulate data transformation and enrichment
        processed_record = record.copy()
        
        # Add calculated fields
        processed_record['total_value'] = record['amount'] * record['quantity']
        processed_record['processing_timestamp'] = time.time()
        
        # Categorize transaction
        if processed_record['total_value'] > 1000:
            processed_record['transaction_tier'] = 'high_value'
        elif processed_record['total_value'] > 100:
            processed_record['transaction_tier'] = 'medium_value'
        else:
            processed_record['transaction_tier'] = 'low_value'
        
        # Add geographic region
        state_to_region = {
            'NY': 'Northeast', 'CA': 'West', 
            'IL': 'Midwest', 'TX': 'South'
        }
        processed_record['region'] = state_to_region.get(
            record['shipping_address']['state'], 'Unknown'
        )
        
        # Simulate processing delay
        time.sleep(0.001)  # 1ms processing time per record
        
        return processed_record
    
    def _validate_data_completeness(self, input_data: List[Dict], 
                                  output_data: List[Dict]) -> Dict[str, Any]:
        """Validate data completeness after batch processing"""
        
        input_ids = {record['transaction_id'] for record in input_data}
        output_ids = {record['transaction_id'] for record in output_data}
        
        missing_records = input_ids - output_ids
        extra_records = output_ids - input_ids
        
        # Validate data integrity
        integrity_checks = []
        for input_record in input_data:
            output_record = next(
                (r for r in output_data if r['transaction_id'] == input_record['transaction_id']), 
                None
            )
            
            if output_record:
                # Check if core fields are preserved
                core_fields = ['user_id', 'product_id', 'amount', 'quantity']
                for field in core_fields:
                    if input_record[field] != output_record[field]:
                        integrity_checks.append({
                            'transaction_id': input_record['transaction_id'],
                            'field': field,
                            'input_value': input_record[field],
                            'output_value': output_record[field]
                        })
        
        return {
            'input_record_count': len(input_data),
            'output_record_count': len(output_data),
            'missing_records': len(missing_records),
            'extra_records': len(extra_records),
            'data_completeness_percentage': (len(output_ids & input_ids) / len(input_ids)) * 100,
            'integrity_violations': len(integrity_checks),
            'integrity_details': integrity_checks[:10]  # First 10 violations
        }
    
    def _parse_size_string(self, size_str: str) -> int:
        """Parse size string (e.g., '1MB', '1GB') to bytes"""
        size_str = size_str.upper()
        
        if size_str.endswith('KB'):
            return int(size_str[:-2]) * 1024
        elif size_str.endswith('MB'):
            return int(size_str[:-2]) * 1024 * 1024
        elif size_str.endswith('GB'):
            return int(size_str[:-2]) * 1024 * 1024 * 1024
        else:
            return int(size_str)

---

## Complete Test Execution Framework

### Main Test Runner and Reporting

```python
# test_runner.py
import argparse
import yaml
from typing import Dict, Any, List
import matplotlib.pyplot as plt
import seaborn as sns

class KafkaTestRunner:
    """Main test runner for comprehensive Kafka testing"""
    
    def __init__(self, config_file: str):
        self.config = self._load_config(config_file)
        self.framework = KafkaTestFramework(
            KafkaClusterConfig(**self.config['cluster'])
        )
        
        # Initialize test suites
        self.producer_tester = KafkaProducerTester(self.framework)
        self.consumer_tester = KafkaConsumerTester(self.framework)
        self.scalability_tester = KafkaScalabilityTester(self.framework)
        self.performance_tester = KafkaPerformanceTester(self.framework)
        self.streaming_validator = StreamingPipelineValidator(self.framework)
        self.batch_validator = BatchPipelineValidator(self.framework)
        
        self.test_results = {}
    
    def run_comprehensive_test_suite(self) -> Dict[str, Any]:
        """Run complete test suite based on configuration"""
        
        test_suite = self.config.get('test_suite', {})
        
        if test_suite.get('producer_tests', True):
            self.framework.logger.info("Running Producer Tests...")
            self.test_results['producer'] = self._run_producer_tests()
        
        if test_suite.get('consumer_tests', True):
            self.framework.logger.info("Running Consumer Tests...")
            self.test_results['consumer'] = self._run_consumer_tests()
        
        if test_suite.get('scalability_tests', True):
            self.framework.logger.info("Running Scalability Tests...")
            self.test_results['scalability'] = self._run_scalability_tests()
        
        if test_suite.get('performance_tests', True):
            self.framework.logger.info("Running Performance Tests...")
            self.test_results['performance'] = self._run_performance_tests()
        
        if test_suite.get('streaming_tests', True):
            self.framework.logger.info("Running Streaming Tests...")
            self.test_results['streaming'] = self._run_streaming_tests()
        
        if test_suite.get('batch_tests', True):
            self.framework.logger.info("Running Batch Tests...")
            self.test_results['batch'] = self._run_batch_tests()
        
        # Generate comprehensive report
        report = self._generate_comprehensive_report()
        
        return report
    
    def _run_producer_tests(self) -> Dict[str, Any]:
        """Execute producer test suite"""
        
        producer_config = self.config.get('producer_tests', {})
        
        results = {
            'throughput_test': self.producer_tester.test_producer_throughput(
                messages_count=producer_config.get('message_count', 10000),
                batch_size=producer_config.get('batch_size', 100),
                concurrent_producers=producer_config.get('concurrent_producers', 1)
            ),
            'reliability_test': self.producer_tester.test_producer_reliability()
        }
        
        return results
    
    def _run_consumer_tests(self) -> Dict[str, Any]:
        """Execute consumer test suite"""
        
        consumer_config = self.config.get('consumer_tests', {})
        
        results = {
            'group_coordination': self.consumer_tester.test_consumer_group_coordination(
                num_consumers=consumer_config.get('num_consumers', 3),
                num_partitions=consumer_config.get('num_partitions', 6)
            ),
            'performance_test': self.consumer_tester.test_consumer_performance(
                messages_count=consumer_config.get('message_count', 100000)
            ),
            'lag_monitoring': self.consumer_tester.test_consumer_lag_monitoring()
        }
        
        return results
    
    def _run_scalability_tests(self) -> Dict[str, Any]:
        """Execute scalability test suite"""
        
        scalability_config = self.config.get('scalability_tests', {})
        
        results = {
            'horizontal_scaling': self.scalability_tester.test_horizontal_scaling(
                max_producers=scalability_config.get('max_producers', 10),
                max_consumers=scalability_config.get('max_consumers', 10)
            ),
            'partition_scaling': self.scalability_tester.test_partition_scaling()
        }
        
        return results
    
    def _run_performance_tests(self) -> Dict[str, Any]:
        """Execute performance test suite"""
        
        performance_config = self.config.get('performance_tests', {})
        
        results = {
            'end_to_end_performance': self.performance_tester.test_end_to_end_performance(
                test_duration_seconds=performance_config.get('duration', 300),
                target_profile=performance_config.get('profile', 'balanced')
            ),
            'stress_conditions': self.performance_tester.test_stress_conditions()
        }
        
        return results
    
    def _run_streaming_tests(self) -> Dict[str, Any]:
        """Execute streaming pipeline tests"""
        
        streaming_config = self.config.get('streaming_tests', {})
        
        results = {
            'real_time_processing': self.streaming_validator.test_real_time_processing(
                processing_window_ms=streaming_config.get('window_ms', 5000)
            ),
            'watermarking': self.streaming_validator.test_watermarking_behavior(),
            'state_management': self.streaming_validator.test_state_management(),
            'backpressure': self.streaming_validator.test_backpressure_handling()
        }
        
        return results
    
    def _run_batch_tests(self) -> Dict[str, Any]:
        """Execute batch pipeline tests"""
        
        batch_config = self.config.get('batch_tests', {})
        
        results = {
            'job_execution': self.batch_validator.test_batch_job_execution(
                batch_size=batch_config.get('batch_size', 'medium_batch')
            ),
            'data_completeness': self.batch_validator.test_data_completeness(),
            'processing_windows': self.batch_validator.test_processing_windows(),
            'resource_optimization': self.batch_validator.test_resource_optimization()
        }
        
        return results
    
    def _generate_comprehensive_report(self) -> Dict[str, Any]:
        """Generate comprehensive test report with analysis"""
        
        report = {
            'test_summary': self._generate_test_summary(),
            'performance_analysis': self._analyze_performance_results(),
            'reliability_assessment': self._assess_reliability(),
            'scalability_analysis': self._analyze_scalability(),
            'recommendations': self._generate_recommendations(),
            'detailed_results': self.test_results
        }
        
        # Generate visualizations
        self._generate_performance_charts()
        self._generate_scalability_charts()
        
        return report
    
    def _generate_test_summary(self) -> Dict[str, Any]:
        """Generate high-level test summary"""
        
        summary = {
            'total_tests_run': 0,
            'tests_passed': 0,
            'tests_failed': 0,
            'overall_health_score': 0,
            'critical_issues': [],
            'performance_grade': 'A'
        }
        
        # Analyze each test category
        for category, results in self.test_results.items():
            category_summary = self._analyze_category_results(category, results)
            summary['total_tests_run'] += category_summary['tests_run']
            summary['tests_passed'] += category_summary['tests_passed']
            summary['tests_failed'] += category_summary['tests_failed']
            
            if category_summary['critical_issues']:
                summary['critical_issues'].extend(category_summary['critical_issues'])
        
        # Calculate overall health score
        if summary['total_tests_run'] > 0:
            pass_rate = summary['tests_passed'] / summary['total_tests_run']
            summary['overall_health_score'] = pass_rate * 100
            
            # Assign performance grade
            if pass_rate >= 0.95:
                summary['performance_grade'] = 'A'
            elif pass_rate >= 0.85:
                summary['performance_grade'] = 'B'
            elif pass_rate >= 0.75:
                summary['performance_grade'] = 'C'
            else:
                summary['performance_grade'] = 'F'
        
        return summary
    
    def _load_config(self, config_file: str) -> Dict[str, Any]:
        """Load test configuration from YAML file"""
        
        with open(config_file, 'r') as f:
            return yaml.safe_load(f)

# Example configuration file (kafka_test_config.yaml)
EXAMPLE_CONFIG = """
cluster:
  brokers: ["localhost:9092"]
  num_partitions: 6
  replication_factor: 1
  topics: ["test-topic-1", "test-topic-2"]
  consumer_groups: ["test-group-1", "test-group-2"]

test_suite:
  producer_tests: true
  consumer_tests: true
  scalability_tests: true
  performance_tests: true
  streaming_tests: true
  batch_tests: true

producer_tests:
  message_count: 50000
  batch_size: 100
  concurrent_producers: 3

consumer_tests:
  num_consumers: 4
  num_partitions: 8
  message_count: 100000

scalability_tests:
  max_producers: 15
  max_consumers: 15

performance_tests:
  duration: 300
  profile: "balanced"

streaming_tests:
  window_ms: 5000

batch_tests:
  batch_size: "medium_batch"
"""

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description='Kafka Test Suite Runner')
    parser.add_argument('--config', required=True, help='Path to test configuration file')
    parser.add_argument('--output', default='test_results.json', help='Output file for results')
    
    args = parser.parse_args()
    
    # Run comprehensive test suite
    runner = KafkaTestRunner(args.config)
    results = runner.run_comprehensive_test_suite()
    
    # Save results
    with open(args.output, 'w') as f:
        json.dump(results, f, indent=2, default=str)
    
    print(f"Test suite completed. Results saved to {args.output}")
    print(f"Overall Health Score: {results['test_summary']['overall_health_score']:.1f}%")
    print(f"Performance Grade: {results['test_summary']['performance_grade']}")
```

---

## Interview Strategy and Key Points

### How to Present This Framework in Interview

**1. Start with Strategy Overview:**
- "I approach Kafka testing with a multi-dimensional strategy covering reliability, scalability, and performance"
- "The framework uses Python for flexibility and comprehensive metrics collection"
- "Each test is isolated, repeatable, and provides actionable insights"

**2. Demonstrate Technical Depth:**
- Walk through the producer reliability testing with exactly-once semantics
- Explain consumer group coordination and partition assignment testing
- Show how you measure end-to-end latency in streaming pipelines

**3. Highlight Real-World Scenarios:**
- Network partition simulation using Docker
- Memory pressure testing with large payloads
- Backpressure handling in streaming scenarios
- Batch processing optimization

**4. Emphasize Observability:**
- Comprehensive metrics collection (latency percentiles, throughput, resource usage)
- Performance visualization and trend analysis
- Automated bottleneck identification

**5. Show Leadership Understanding:**
- Framework is designed for team adoption
- Configuration-driven testing for different environments
- Clear reporting for stakeholder communication

### Key Interview Talking Points:

1. **"How do you test Kafka producer reliability?"**
   - Show the network partition recovery test
   - Explain exactly-once semantics validation
   - Demonstrate idempotence testing

2. **"How do you validate consumer group behavior?"**
   - Walk through partition assignment testing
   - Show rebalancing simulation
   - Explain lag monitoring implementation

3. **"How do you test streaming pipeline performance?"**
   - Demonstrate end-to-end latency measurement
   - Show watermarking and late event handling
   - Explain state management validation

4. **"How do you ensure scalability?"**
   - Show horizontal scaling test matrix
   - Explain partition scaling analysis
   - Demonstrate bottleneck identification

This comprehensive framework demonstrates deep technical knowledge, practical experience, and leadership capability in designing robust testing strategies for distributed data systems.
