#!/usr/bin/env python3
"""
Sample Kafka Partitioning Application
Demonstrates various partitioning strategies and partition management for testing
"""

import json
import time
import random
import hashlib
from datetime import datetime
from kafka import KafkaProducer, KafkaConsumer, KafkaAdminClient
from kafka.admin import ConfigResource, ConfigResourceType, NewTopic
from kafka.errors import KafkaError, TopicAlreadyExistsError
import logging
from collections import defaultdict

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class KafkaPartitioningDemo:
    def __init__(self, bootstrap_servers='localhost:9092,localhost:9093,localhost:9094'):
        """Initialize Kafka partitioning demo"""
        self.bootstrap_servers = bootstrap_servers
        self.producer = None
        self.admin_client = None
        self.setup_clients()
    
    def setup_clients(self):
        """Setup Kafka producer and admin client"""
        try:
            # Producer with custom partitioner
            self.producer = KafkaProducer(
                bootstrap_servers=self.bootstrap_servers,
                value_serializer=lambda v: json.dumps(v).encode('utf-8'),
                key_serializer=lambda k: str(k).encode('utf-8') if k else None,
                acks='all',
                retries=3,
                enable_idempotence=True,
                compression_type='snappy'
            )
            
            # Admin client for topic management
            self.admin_client = KafkaAdminClient(
                bootstrap_servers=self.bootstrap_servers,
                client_id='partitioning_demo_admin'
            )
            
            logger.info("Kafka clients initialized successfully")
            
        except Exception as e:
            logger.error(f"Failed to initialize Kafka clients: {e}")
            raise
    
    def create_test_topics(self):
        """Create test topics with different partition configurations"""
        topics = [
            NewTopic(name="partition-test-3", num_partitions=3, replication_factor=3),
            NewTopic(name="partition-test-6", num_partitions=6, replication_factor=3),
            NewTopic(name="partition-test-12", num_partitions=12, replication_factor=3),
            NewTopic(name="user-regions", num_partitions=4, replication_factor=3),
            NewTopic(name="order-status", num_partitions=8, replication_factor=3)
        ]
        
        try:
            result = self.admin_client.create_topics(topics, validate_only=False)
            
            for topic, future in result.items():
                try:
                    future.result()
                    logger.info(f"Topic '{topic}' created successfully")
                except TopicAlreadyExistsError:
                    logger.info(f"Topic '{topic}' already exists")
                except Exception as e:
                    logger.error(f"Failed to create topic '{topic}': {e}")
                    
        except Exception as e:
            logger.error(f"Error creating topics: {e}")
    
    def demonstrate_default_partitioning(self, topic="partition-test-3", count=30):
        """Demonstrate default partitioning behavior"""
        logger.info(f"=== Default Partitioning Demo on {topic} ===")
        
        partition_counts = defaultdict(int)
        
        for i in range(count):
            data = {
                'message_id': i,
                'timestamp': datetime.now().isoformat(),
                'data': f'Default partitioning message {i}'
            }
            
            # Send without key - uses round-robin or random partitioning
            future = self.producer.send(topic, value=data)
            record_metadata = future.get(timeout=10)
            
            partition_counts[record_metadata.partition] += 1
            logger.info(f"Message {i} sent to partition {record_metadata.partition}")
        
        self.producer.flush()
        
        logger.info("Default partitioning results:")
        for partition, count in sorted(partition_counts.items()):
            logger.info(f"  Partition {partition}: {count} messages")
    
    def demonstrate_key_based_partitioning(self, topic="partition-test-6", count=60):
        """Demonstrate key-based partitioning"""
        logger.info(f"=== Key-Based Partitioning Demo on {topic} ===")
        
        partition_counts = defaultdict(int)
        key_partition_mapping = {}
        
        # Use different keys to see partitioning
        keys = ['user_1', 'user_2', 'user_3', 'user_4', 'user_5', 'user_6', 'user_7', 'user_8']
        
        for i in range(count):
            key = keys[i % len(keys)]
            data = {
                'message_id': i,
                'user_id': key,
                'timestamp': datetime.now().isoformat(),
                'action': random.choice(['login', 'logout', 'purchase', 'view'])
            }
            
            future = self.producer.send(topic, key=key, value=data)
            record_metadata = future.get(timeout=10)
            
            partition_counts[record_metadata.partition] += 1
            key_partition_mapping[key] = record_metadata.partition
            
            logger.info(f"Message {i} with key '{key}' sent to partition {record_metadata.partition}")
        
        self.producer.flush()
        
        logger.info("Key-based partitioning results:")
        for partition, count in sorted(partition_counts.items()):
            logger.info(f"  Partition {partition}: {count} messages")
        
        logger.info("Key to partition mapping:")
        for key, partition in sorted(key_partition_mapping.items()):
            logger.info(f"  Key '{key}' -> Partition {partition}")
    
    def demonstrate_custom_partitioning_by_region(self, topic="user-regions", count=40):
        """Demonstrate custom partitioning based on user region"""
        logger.info(f"=== Custom Region-Based Partitioning Demo on {topic} ===")
        
        # Define regions and their partition mapping
        region_partition_map = {
            'north': 0,
            'south': 1,
            'east': 2,
            'west': 3
        }
        
        partition_counts = defaultdict(int)
        
        for i in range(count):
            region = random.choice(list(region_partition_map.keys()))
            data = {
                'message_id': i,
                'user_id': f'user_{i}',
                'region': region,
                'timestamp': datetime.now().isoformat(),
                'event': random.choice(['signup', 'login', 'purchase', 'logout'])
            }
            
            # Use region as key to ensure consistent partitioning
            partition_key = f"region_{region}"
            
            future = self.producer.send(topic, key=partition_key, value=data)
            record_metadata = future.get(timeout=10)
            
            partition_counts[record_metadata.partition] += 1
            
            logger.info(f"Message {i} for region '{region}' sent to partition {record_metadata.partition}")
        
        self.producer.flush()
        
        logger.info("Region-based partitioning results:")
        for partition, count in sorted(partition_counts.items()):
            region_name = [k for k, v in region_partition_map.items() if v == partition]
            region_name = region_name[0] if region_name else 'unknown'
            logger.info(f"  Partition {partition} ({region_name}): {count} messages")
    
    def demonstrate_hash_based_partitioning(self, topic="partition-test-12", count=120):
        """Demonstrate hash-based custom partitioning"""
        logger.info(f"=== Hash-Based Partitioning Demo on {topic} ===")
        
        partition_counts = defaultdict(int)
        
        for i in range(count):
            # Create data with various attributes
            customer_id = f"customer_{random.randint(1, 20)}"
            product_category = random.choice(['electronics', 'clothing', 'books', 'home', 'sports'])
            
            data = {
                'message_id': i,
                'customer_id': customer_id,
                'product_category': product_category,
                'order_amount': round(random.uniform(10.0, 500.0), 2),
                'timestamp': datetime.now().isoformat()
            }
            
            # Use customer_id for partitioning to ensure all orders from same customer go to same partition
            partition_key = customer_id
            
            future = self.producer.send(topic, key=partition_key, value=data)
            record_metadata = future.get(timeout=10)
            
            partition_counts[record_metadata.partition] += 1
            
            if i % 10 == 0:
                logger.info(f"Message {i} for {customer_id} sent to partition {record_metadata.partition}")
        
        self.producer.flush()
        
        logger.info("Hash-based partitioning results:")
        for partition, count in sorted(partition_counts.items()):
            logger.info(f"  Partition {partition}: {count} messages")
    
    def demonstrate_time_based_partitioning(self, topic="order-status", count=80):
        """Demonstrate time-based partitioning strategy"""
        logger.info(f"=== Time-Based Partitioning Demo on {topic} ===")
        
        partition_counts = defaultdict(int)
        
        # Simulate orders from different time periods
        base_time = datetime.now()
        
        for i in range(count):
            # Create time-based partition key (hour of day)
            hour_offset = random.randint(0, 23)
            order_time = base_time.replace(hour=hour_offset)
            
            # Partition based on hour (0-7 hours map to 8 partitions)
            time_partition_key = f"hour_{hour_offset % 8}"
            
            data = {
                'message_id': i,
                'order_id': f'order_{i}',
                'order_time': order_time.isoformat(),
                'status': random.choice(['pending', 'processing', 'shipped', 'delivered']),
                'amount': round(random.uniform(20.0, 200.0), 2)
            }
            
            future = self.producer.send(topic, key=time_partition_key, value=data)
            record_metadata = future.get(timeout=10)
            
            partition_counts[record_metadata.partition] += 1
            
            if i % 10 == 0:
                logger.info(f"Order {i} at hour {hour_offset} sent to partition {record_metadata.partition}")
        
        self.producer.flush()
        
        logger.info("Time-based partitioning results:")
        for partition, count in sorted(partition_counts.items()):
            logger.info(f"  Partition {partition}: {count} messages")
    
    def analyze_partition_distribution(self, topic, sample_size=100):
        """Analyze partition distribution by consuming messages"""
        logger.info(f"=== Analyzing Partition Distribution for {topic} ===")
        
        consumer = KafkaConsumer(
            topic,
            bootstrap_servers=self.bootstrap_servers,
            auto_offset_reset='earliest',
            enable_auto_commit=False,
            consumer_timeout_ms=10000,  # 10 second timeout
            value_deserializer=lambda m: json.loads(m.decode('utf-8')) if m else None
        )
        
        partition_stats = defaultdict(lambda: {'count': 0, 'keys': set(), 'sample_data': []})
        total_messages = 0
        
        try:
            for message in consumer:
                partition = message.partition
                key = message.key.decode('utf-8') if message.key else None
                
                partition_stats[partition]['count'] += 1
                if key:
                    partition_stats[partition]['keys'].add(key)
                
                # Store sample data
                if len(partition_stats[partition]['sample_data']) < 3:
                    partition_stats[partition]['sample_data'].append({
                        'offset': message.offset,
                        'key': key,
                        'value_preview': str(message.value)[:100] + '...' if message.value else None
                    })
                
                total_messages += 1
                
                if total_messages >= sample_size:
                    break
        
        except Exception as e:
            logger.error(f"Error analyzing partition distribution: {e}")
        finally:
            consumer.close()
        
        # Print analysis results
        logger.info(f"Partition distribution analysis for topic '{topic}':")
        logger.info(f"Total messages analyzed: {total_messages}")
        
        for partition in sorted(partition_stats.keys()):
            stats = partition_stats[partition]
            percentage = (stats['count'] / total_messages) * 100 if total_messages > 0 else 0
            
            logger.info(f"\nPartition {partition}:")
            logger.info(f"  Messages: {stats['count']} ({percentage:.1f}%)")
            logger.info(f"  Unique keys: {len(stats['keys'])}")
            logger.info(f"  Sample keys: {list(stats['keys'])[:5]}")
            
            for i, sample in enumerate(stats['sample_data']):
                logger.info(f"  Sample {i+1}: Offset={sample['offset']}, Key={sample['key']}")
    
    def demonstrate_partition_rebalancing_simulation(self):
        """Simulate partition rebalancing scenarios"""
        logger.info("=== Partition Rebalancing Simulation ===")
        
        topic = "partition-test-6"
        
        # Create multiple consumer groups
        consumer_groups = ['group_a', 'group_b', 'group_c']
        
        for group in consumer_groups:
            logger.info(f"Simulating consumer group: {group}")
            
            # Create consumer
            consumer = KafkaConsumer(
                topic,
                bootstrap_servers=self.bootstrap_servers,
                group_id=group,
                auto_offset_reset='latest',
                enable_auto_commit=True,
                consumer_timeout_ms=5000
            )
            
            # Get partition assignment
            consumer.poll(timeout_ms=1000)  # Trigger partition assignment
            assigned_partitions = consumer.assignment()
            
            logger.info(f"  Assigned partitions: {[f'{tp.topic}-{tp.partition}' for tp in assigned_partitions]}")
            
            # Consume a few messages to establish position
            message_count = 0
            try:
                for message in consumer:
                    message_count += 1
                    logger.info(f"  Group {group} consumed from partition {message.partition}")
                    if message_count >= 3:
                        break
            except Exception:
                pass  # Timeout is expected
            
            consumer.close()
            time.sleep(1)
    
    def get_topic_metadata(self, topic):
        """Get detailed metadata about a topic's partitions"""
        logger.info(f"=== Topic Metadata for {topic} ===")
        
        try:
            metadata = self.producer.partitions_for(topic)
            if metadata:
                logger.info(f"Topic '{topic}' has {len(metadata)} partitions: {sorted(metadata)}")
            else:
                logger.warning(f"No metadata found for topic '{topic}'")
                
            # Get topic configuration
            resource = ConfigResource(ConfigResourceType.TOPIC, topic)
            configs = self.admin_client.describe_configs([resource])
            
            for resource, config_response in configs.items():
                if not config_response.error:
                    logger.info(f"Topic configuration for {resource.name}:")
                    for config_name, config_entry in config_response.configs.items():
                        if config_entry.value:
                            logger.info(f"  {config_name}: {config_entry.value}")
                            
        except Exception as e:
            logger.error(f"Error getting topic metadata: {e}")
    
    def cleanup_test_topics(self):
        """Clean up test topics"""
        test_topics = [
            "partition-test-3", "partition-test-6", "partition-test-12",
            "user-regions", "order-status"
        ]
        
        try:
            result = self.admin_client.delete_topics(test_topics)
            for topic, future in result.items():
                try:
                    future.result()
                    logger.info(f"Topic '{topic}' deleted successfully")
                except Exception as e:
                    logger.warning(f"Could not delete topic '{topic}': {e}")
        except Exception as e:
            logger.error(f"Error deleting topics: {e}")
    
    def close(self):
        """Close all clients"""
        if self.producer:
            self.producer.close()
        if self.admin_client:
            self.admin_client.close()
        logger.info("Kafka clients closed")

def main():
    """Main function to run partitioning demonstrations"""
    demo = KafkaPartitioningDemo()
    
    try:
        # Create test topics
        logger.info("Creating test topics...")
        demo.create_test_topics()
        time.sleep(5)  # Wait for topics to be created
        
        # Run partitioning demonstrations
        demo.demonstrate_default_partitioning()
        time.sleep(2)
        
        demo.demonstrate_key_based_partitioning()
        time.sleep(2)
        
        demo.demonstrate_custom_partitioning_by_region()
        time.sleep(2)
        
        demo.demonstrate_hash_based_partitioning()
        time.sleep(2)
        
        demo.demonstrate_time_based_partitioning()
        time.sleep(2)
        
        # Analyze partition distributions
        demo.analyze_partition_distribution("partition-test-6")
        demo.analyze_partition_distribution("user-regions")
        
        # Get topic metadata
        demo.get_topic_metadata("partition-test-6")
        
        # Simulate rebalancing
        demo.demonstrate_partition_rebalancing_simulation()
        
        logger.info("All partitioning demonstrations completed successfully!")
        
        # Optionally cleanup (uncomment to delete test topics)
        # demo.cleanup_test_topics()
        
    except Exception as e:
        logger.error(f"Partitioning demo failed: {e}")
    finally:
        demo.close()

if __name__ == "__main__":
    main()
