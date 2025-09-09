#!/usr/bin/env python3
"""
Sample Kafka Producer Application
Demonstrates various producer patterns for testing and validation
"""

import json
import time
import random
from datetime import datetime
from kafka import KafkaProducer
from kafka.errors import KafkaError
import logging

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class SampleKafkaProducer:
    def __init__(self, bootstrap_servers='localhost:9092,localhost:9093,localhost:9094'):
        """Initialize Kafka producer with various configurations"""
        self.bootstrap_servers = bootstrap_servers
        self.producer = None
        self.setup_producer()
    
    def setup_producer(self):
        """Setup Kafka producer with reliability configurations"""
        try:
            self.producer = KafkaProducer(
                bootstrap_servers=self.bootstrap_servers,
                value_serializer=lambda v: json.dumps(v).encode('utf-8'),
                key_serializer=lambda k: str(k).encode('utf-8') if k else None,
                # Reliability settings
                acks='all',  # Wait for all replicas
                retries=3,
                retry_backoff_ms=100,
                # Performance settings
                batch_size=16384,
                linger_ms=10,
                buffer_memory=33554432,
                # Idempotence for exactly-once semantics
                enable_idempotence=True,
                # Compression
                compression_type='snappy'
            )
            logger.info("Kafka producer initialized successfully")
        except Exception as e:
            logger.error(f"Failed to initialize Kafka producer: {e}")
            raise
    
    def generate_sample_data(self, record_type='user_event'):
        """Generate sample data for different use cases"""
        base_data = {
            'timestamp': datetime.now().isoformat(),
            'producer_id': 'sample_producer',
            'record_id': random.randint(1000, 9999)
        }
        
        if record_type == 'user_event':
            return {
                **base_data,
                'event_type': random.choice(['login', 'logout', 'purchase', 'view', 'click']),
                'user_id': f"user_{random.randint(1, 1000)}",
                'session_id': f"session_{random.randint(10000, 99999)}",
                'metadata': {
                    'browser': random.choice(['Chrome', 'Firefox', 'Safari', 'Edge']),
                    'platform': random.choice(['web', 'mobile', 'tablet'])
                }
            }
        elif record_type == 'transaction':
            return {
                **base_data,
                'transaction_id': f"txn_{random.randint(100000, 999999)}",
                'amount': round(random.uniform(10.0, 1000.0), 2),
                'currency': random.choice(['USD', 'EUR', 'GBP', 'JPY']),
                'merchant_id': f"merchant_{random.randint(1, 100)}",
                'status': random.choice(['pending', 'completed', 'failed'])
            }
        elif record_type == 'sensor_data':
            return {
                **base_data,
                'sensor_id': f"sensor_{random.randint(1, 50)}",
                'temperature': round(random.uniform(15.0, 35.0), 1),
                'humidity': round(random.uniform(30.0, 80.0), 1),
                'pressure': round(random.uniform(980.0, 1020.0), 1),
                'location': {
                    'lat': round(random.uniform(-90.0, 90.0), 6),
                    'lon': round(random.uniform(-180.0, 180.0), 6)
                }
            }
        
        return base_data
    
    def send_single_message(self, topic, data, key=None):
        """Send a single message to Kafka topic"""
        try:
            future = self.producer.send(topic, value=data, key=key)
            record_metadata = future.get(timeout=10)
            logger.info(f"Message sent to {record_metadata.topic} partition {record_metadata.partition} offset {record_metadata.offset}")
            return record_metadata
        except KafkaError as e:
            logger.error(f"Failed to send message: {e}")
            raise
    
    def send_batch_messages(self, topic, count=100, record_type='user_event', delay=0.1):
        """Send multiple messages in batch"""
        logger.info(f"Sending {count} messages to topic '{topic}'")
        
        for i in range(count):
            data = self.generate_sample_data(record_type)
            key = f"key_{i % 10}"  # Distribute across 10 keys for partitioning
            
            try:
                self.producer.send(topic, value=data, key=key)
                
                if delay > 0:
                    time.sleep(delay)
                    
                if (i + 1) % 10 == 0:
                    logger.info(f"Sent {i + 1}/{count} messages")
                    
            except Exception as e:
                logger.error(f"Error sending message {i}: {e}")
        
        # Flush to ensure all messages are sent
        self.producer.flush()
        logger.info(f"Successfully sent {count} messages to topic '{topic}'")
    
    def send_high_throughput_messages(self, topic, duration_seconds=60, target_rate=1000):
        """Send messages at high throughput for performance testing"""
        logger.info(f"Starting high throughput test: {target_rate} msg/sec for {duration_seconds} seconds")
        
        start_time = time.time()
        message_count = 0
        interval = 1.0 / target_rate
        
        while time.time() - start_time < duration_seconds:
            data = self.generate_sample_data('user_event')
            key = f"perf_key_{message_count % 100}"
            
            try:
                self.producer.send(topic, value=data, key=key)
                message_count += 1
                
                if message_count % 1000 == 0:
                    elapsed = time.time() - start_time
                    current_rate = message_count / elapsed
                    logger.info(f"Sent {message_count} messages, current rate: {current_rate:.1f} msg/sec")
                
                time.sleep(interval)
                
            except Exception as e:
                logger.error(f"Error in high throughput test: {e}")
        
        self.producer.flush()
        total_time = time.time() - start_time
        actual_rate = message_count / total_time
        logger.info(f"High throughput test completed: {message_count} messages in {total_time:.1f}s (rate: {actual_rate:.1f} msg/sec)")
    
    def send_with_custom_partitioning(self, topic, count=50):
        """Demonstrate custom partitioning strategies"""
        logger.info(f"Sending {count} messages with custom partitioning")
        
        for i in range(count):
            data = self.generate_sample_data('transaction')
            
            # Custom partitioning based on transaction amount
            amount = data['amount']
            if amount < 100:
                partition_key = 'small_transactions'
            elif amount < 500:
                partition_key = 'medium_transactions'
            else:
                partition_key = 'large_transactions'
            
            try:
                future = self.producer.send(topic, value=data, key=partition_key)
                record_metadata = future.get(timeout=5)
                logger.info(f"Transaction ${amount} sent to partition {record_metadata.partition}")
                
            except Exception as e:
                logger.error(f"Error sending transaction: {e}")
        
        self.producer.flush()
        logger.info("Custom partitioning test completed")
    
    def close(self):
        """Close the producer"""
        if self.producer:
            self.producer.close()
            logger.info("Kafka producer closed")

def main():
    """Main function to demonstrate various producer patterns"""
    producer = SampleKafkaProducer()
    
    try:
        # Test topics
        topics = {
            'user-events': 'user_event',
            'transactions': 'transaction',
            'sensor-data': 'sensor_data'
        }
        
        # 1. Send single messages
        logger.info("=== Testing Single Message Sending ===")
        for topic, record_type in topics.items():
            data = producer.generate_sample_data(record_type)
            producer.send_single_message(topic, data, key=f"test_key_{topic}")
        
        time.sleep(2)
        
        # 2. Send batch messages
        logger.info("=== Testing Batch Message Sending ===")
        producer.send_batch_messages('user-events', count=50, record_type='user_event', delay=0.05)
        
        time.sleep(2)
        
        # 3. Custom partitioning
        logger.info("=== Testing Custom Partitioning ===")
        producer.send_with_custom_partitioning('transactions', count=30)
        
        time.sleep(2)
        
        # 4. High throughput test (optional - uncomment to run)
        # logger.info("=== Testing High Throughput ===")
        # producer.send_high_throughput_messages('user-events', duration_seconds=30, target_rate=500)
        
        logger.info("All producer tests completed successfully!")
        
    except Exception as e:
        logger.error(f"Producer test failed: {e}")
    finally:
        producer.close()

if __name__ == "__main__":
    main()
