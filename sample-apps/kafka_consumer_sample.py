#!/usr/bin/env python3
"""
Sample Kafka Consumer Application
Demonstrates various consumer patterns for testing and validation
"""

import json
import time
import signal
import sys
from kafka import KafkaConsumer, TopicPartition
from kafka.errors import KafkaError
import logging
from threading import Thread
from collections import defaultdict

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class SampleKafkaConsumer:
    def __init__(self, bootstrap_servers='localhost:9092,localhost:9093,localhost:9094'):
        """Initialize Kafka consumer with various configurations"""
        self.bootstrap_servers = bootstrap_servers
        self.consumer = None
        self.running = False
        self.message_count = 0
        self.partition_stats = defaultdict(int)
    
    def setup_consumer(self, group_id, topics, consumer_type='auto_commit'):
        """Setup Kafka consumer with different configurations"""
        try:
            if consumer_type == 'auto_commit':
                self.consumer = KafkaConsumer(
                    *topics,
                    bootstrap_servers=self.bootstrap_servers,
                    group_id=group_id,
                    value_deserializer=lambda m: json.loads(m.decode('utf-8')) if m else None,
                    key_deserializer=lambda k: k.decode('utf-8') if k else None,
                    auto_offset_reset='earliest',
                    enable_auto_commit=True,
                    auto_commit_interval_ms=1000,
                    session_timeout_ms=30000,
                    heartbeat_interval_ms=10000,
                    max_poll_records=500,
                    fetch_min_bytes=1,
                    fetch_max_wait_ms=500
                )
            elif consumer_type == 'manual_commit':
                self.consumer = KafkaConsumer(
                    *topics,
                    bootstrap_servers=self.bootstrap_servers,
                    group_id=group_id,
                    value_deserializer=lambda m: json.loads(m.decode('utf-8')) if m else None,
                    key_deserializer=lambda k: k.decode('utf-8') if k else None,
                    auto_offset_reset='earliest',
                    enable_auto_commit=False,
                    session_timeout_ms=30000,
                    heartbeat_interval_ms=10000,
                    max_poll_records=100
                )
            elif consumer_type == 'manual_partition':
                self.consumer = KafkaConsumer(
                    bootstrap_servers=self.bootstrap_servers,
                    value_deserializer=lambda m: json.loads(m.decode('utf-8')) if m else None,
                    key_deserializer=lambda k: k.decode('utf-8') if k else None,
                    auto_offset_reset='earliest',
                    enable_auto_commit=False
                )
            
            logger.info(f"Kafka consumer initialized with type: {consumer_type}")
            
        except Exception as e:
            logger.error(f"Failed to initialize Kafka consumer: {e}")
            raise
    
    def consume_with_auto_commit(self, group_id, topics, duration=60):
        """Consume messages with automatic offset commit"""
        logger.info(f"Starting auto-commit consumer for topics: {topics}")
        
        self.setup_consumer(group_id, topics, 'auto_commit')
        self.running = True
        start_time = time.time()
        
        try:
            while self.running and (time.time() - start_time) < duration:
                message_batch = self.consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    for message in messages:
                        self.message_count += 1
                        self.partition_stats[message.partition] += 1
                        
                        logger.info(f"Consumed message {self.message_count}: "
                                  f"Topic={message.topic}, Partition={message.partition}, "
                                  f"Offset={message.offset}, Key={message.key}")
                        
                        # Process message
                        self.process_message(message.value, message.topic)
                        
                        if self.message_count % 10 == 0:
                            logger.info(f"Processed {self.message_count} messages so far")
        
        except KeyboardInterrupt:
            logger.info("Consumer interrupted by user")
        except Exception as e:
            logger.error(f"Error in auto-commit consumer: {e}")
        finally:
            self.close()
            self.print_statistics()
    
    def consume_with_manual_commit(self, group_id, topics, duration=60):
        """Consume messages with manual offset commit"""
        logger.info(f"Starting manual-commit consumer for topics: {topics}")
        
        self.setup_consumer(group_id, topics, 'manual_commit')
        self.running = True
        start_time = time.time()
        commit_interval = 5  # Commit every 5 seconds
        last_commit_time = time.time()
        
        try:
            while self.running and (time.time() - start_time) < duration:
                message_batch = self.consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    for message in messages:
                        self.message_count += 1
                        self.partition_stats[message.partition] += 1
                        
                        logger.info(f"Consumed message {self.message_count}: "
                                  f"Topic={message.topic}, Partition={message.partition}, "
                                  f"Offset={message.offset}")
                        
                        # Process message
                        success = self.process_message(message.value, message.topic)
                        
                        if not success:
                            logger.error(f"Failed to process message at offset {message.offset}")
                            # In real scenario, you might want to handle this differently
                
                # Manual commit at intervals
                current_time = time.time()
                if current_time - last_commit_time >= commit_interval:
                    try:
                        self.consumer.commit()
                        logger.info(f"Committed offsets after processing {self.message_count} messages")
                        last_commit_time = current_time
                    except Exception as e:
                        logger.error(f"Failed to commit offsets: {e}")
        
        except KeyboardInterrupt:
            logger.info("Consumer interrupted by user")
        except Exception as e:
            logger.error(f"Error in manual-commit consumer: {e}")
        finally:
            # Final commit
            try:
                self.consumer.commit()
                logger.info("Final offset commit completed")
            except Exception as e:
                logger.error(f"Failed final commit: {e}")
            
            self.close()
            self.print_statistics()
    
    def consume_specific_partitions(self, topics_partitions, duration=60):
        """Consume from specific partitions manually"""
        logger.info(f"Starting partition-specific consumer for: {topics_partitions}")
        
        self.setup_consumer(None, [], 'manual_partition')
        
        # Assign specific partitions
        partitions = []
        for topic, partition_list in topics_partitions.items():
            for partition in partition_list:
                partitions.append(TopicPartition(topic, partition))
        
        self.consumer.assign(partitions)
        
        # Seek to beginning or specific offset
        self.consumer.seek_to_beginning()
        
        self.running = True
        start_time = time.time()
        
        try:
            while self.running and (time.time() - start_time) < duration:
                message_batch = self.consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    for message in messages:
                        self.message_count += 1
                        self.partition_stats[message.partition] += 1
                        
                        logger.info(f"Consumed from assigned partition: "
                                  f"Topic={message.topic}, Partition={message.partition}, "
                                  f"Offset={message.offset}")
                        
                        self.process_message(message.value, message.topic)
                        
                        # Manual commit for specific offset
                        try:
                            self.consumer.commit({topic_partition: message.offset + 1})
                        except Exception as e:
                            logger.error(f"Failed to commit offset for partition {message.partition}: {e}")
        
        except KeyboardInterrupt:
            logger.info("Partition consumer interrupted by user")
        except Exception as e:
            logger.error(f"Error in partition consumer: {e}")
        finally:
            self.close()
            self.print_statistics()
    
    def consume_with_rebalance_listener(self, group_id, topics, duration=60):
        """Consume with rebalance listener for partition assignment monitoring"""
        from kafka import ConsumerRebalanceListener
        
        class RebalanceListener(ConsumerRebalanceListener):
            def __init__(self, consumer_instance):
                self.consumer_instance = consumer_instance
            
            def on_partitions_revoked(self, revoked):
                logger.info(f"Partitions revoked: {[f'{tp.topic}-{tp.partition}' for tp in revoked]}")
                # Commit current offsets before rebalance
                try:
                    self.consumer_instance.consumer.commit()
                    logger.info("Committed offsets before rebalance")
                except Exception as e:
                    logger.error(f"Failed to commit before rebalance: {e}")
            
            def on_partitions_assigned(self, assigned):
                logger.info(f"Partitions assigned: {[f'{tp.topic}-{tp.partition}' for tp in assigned]}")
        
        logger.info(f"Starting consumer with rebalance listener for topics: {topics}")
        
        self.consumer = KafkaConsumer(
            *topics,
            bootstrap_servers=self.bootstrap_servers,
            group_id=group_id,
            value_deserializer=lambda m: json.loads(m.decode('utf-8')) if m else None,
            key_deserializer=lambda k: k.decode('utf-8') if k else None,
            auto_offset_reset='earliest',
            enable_auto_commit=False
        )
        
        # Subscribe with rebalance listener
        rebalance_listener = RebalanceListener(self)
        self.consumer.subscribe(topics, listener=rebalance_listener)
        
        self.running = True
        start_time = time.time()
        
        try:
            while self.running and (time.time() - start_time) < duration:
                message_batch = self.consumer.poll(timeout_ms=1000)
                
                for topic_partition, messages in message_batch.items():
                    for message in messages:
                        self.message_count += 1
                        self.partition_stats[message.partition] += 1
                        
                        logger.info(f"Consumed with rebalance listener: "
                                  f"Topic={message.topic}, Partition={message.partition}, "
                                  f"Offset={message.offset}")
                        
                        self.process_message(message.value, message.topic)
                
                # Periodic commit
                if self.message_count % 20 == 0:
                    try:
                        self.consumer.commit()
                    except Exception as e:
                        logger.error(f"Failed to commit: {e}")
        
        except KeyboardInterrupt:
            logger.info("Rebalance consumer interrupted by user")
        except Exception as e:
            logger.error(f"Error in rebalance consumer: {e}")
        finally:
            self.close()
            self.print_statistics()
    
    def process_message(self, message_data, topic):
        """Process individual message based on topic"""
        try:
            if topic == 'user-events':
                return self.process_user_event(message_data)
            elif topic == 'transactions':
                return self.process_transaction(message_data)
            elif topic == 'sensor-data':
                return self.process_sensor_data(message_data)
            else:
                logger.info(f"Processing generic message: {message_data}")
                return True
        except Exception as e:
            logger.error(f"Error processing message: {e}")
            return False
    
    def process_user_event(self, event_data):
        """Process user event message"""
        if event_data and 'event_type' in event_data:
            event_type = event_data['event_type']
            user_id = event_data.get('user_id', 'unknown')
            logger.info(f"Processing user event: {event_type} for user {user_id}")
            
            # Simulate processing time
            time.sleep(0.01)
            return True
        return False
    
    def process_transaction(self, transaction_data):
        """Process transaction message"""
        if transaction_data and 'transaction_id' in transaction_data:
            txn_id = transaction_data['transaction_id']
            amount = transaction_data.get('amount', 0)
            logger.info(f"Processing transaction: {txn_id} amount ${amount}")
            
            # Simulate processing time
            time.sleep(0.02)
            return True
        return False
    
    def process_sensor_data(self, sensor_data):
        """Process sensor data message"""
        if sensor_data and 'sensor_id' in sensor_data:
            sensor_id = sensor_data['sensor_id']
            temperature = sensor_data.get('temperature', 0)
            logger.info(f"Processing sensor data: {sensor_id} temp {temperature}°C")
            
            # Simulate processing time
            time.sleep(0.005)
            return True
        return False
    
    def print_statistics(self):
        """Print consumption statistics"""
        logger.info("=== Consumption Statistics ===")
        logger.info(f"Total messages consumed: {self.message_count}")
        logger.info("Messages per partition:")
        for partition, count in sorted(self.partition_stats.items()):
            logger.info(f"  Partition {partition}: {count} messages")
    
    def close(self):
        """Close the consumer"""
        self.running = False
        if self.consumer:
            self.consumer.close()
            logger.info("Kafka consumer closed")

def signal_handler(signum, frame):
    """Handle interrupt signals"""
    logger.info("Received interrupt signal, shutting down...")
    sys.exit(0)

def main():
    """Main function to demonstrate various consumer patterns"""
    signal.signal(signal.SIGINT, signal_handler)
    
    # Test different consumer patterns
    consumer = SampleKafkaConsumer()
    
    try:
        # 1. Auto-commit consumer
        logger.info("=== Testing Auto-Commit Consumer ===")
        consumer.consume_with_auto_commit('test-group-auto', ['user-events'], duration=30)
        
        time.sleep(2)
        consumer = SampleKafkaConsumer()  # Reset for next test
        
        # 2. Manual commit consumer
        logger.info("=== Testing Manual-Commit Consumer ===")
        consumer.consume_with_manual_commit('test-group-manual', ['transactions'], duration=30)
        
        time.sleep(2)
        consumer = SampleKafkaConsumer()  # Reset for next test
        
        # 3. Specific partition consumer
        logger.info("=== Testing Specific Partition Consumer ===")
        topics_partitions = {
            'user-events': [0, 1],  # Consume only from partitions 0 and 1
            'sensor-data': [0]      # Consume only from partition 0
        }
        consumer.consume_specific_partitions(topics_partitions, duration=30)
        
        time.sleep(2)
        consumer = SampleKafkaConsumer()  # Reset for next test
        
        # 4. Consumer with rebalance listener
        logger.info("=== Testing Consumer with Rebalance Listener ===")
        consumer.consume_with_rebalance_listener('test-group-rebalance', ['user-events', 'transactions'], duration=30)
        
        logger.info("All consumer tests completed successfully!")
        
    except Exception as e:
        logger.error(f"Consumer test failed: {e}")
    finally:
        consumer.close()

if __name__ == "__main__":
    main()
