#!/usr/bin/env python3
"""
Sample Spark Streaming Application
Demonstrates various streaming patterns with Kafka integration for testing and validation
"""

import os
import sys
from pyspark.sql import SparkSession
from pyspark.sql.functions import *
from pyspark.sql.types import *
import logging

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class SparkKafkaStreamingApp:
    def __init__(self, app_name="KafkaSparkStreamingTest"):
        """Initialize Spark session with Kafka integration"""
        self.app_name = app_name
        self.spark = None
        self.setup_spark_session()
    
    def setup_spark_session(self):
        """Setup Spark session with required configurations"""
        try:
            self.spark = SparkSession.builder \
                .appName(self.app_name) \
                .config("spark.sql.streaming.checkpointLocation", "/tmp/spark-checkpoints") \
                .config("spark.sql.adaptive.enabled", "true") \
                .config("spark.sql.adaptive.coalescePartitions.enabled", "true") \
                .config("spark.serializer", "org.apache.spark.serializer.KryoSerializer") \
                .getOrCreate()
            
            self.spark.sparkContext.setLogLevel("WARN")
            logger.info(f"Spark session initialized: {self.app_name}")
            
        except Exception as e:
            logger.error(f"Failed to initialize Spark session: {e}")
            raise
    
    def create_kafka_stream(self, topics, kafka_servers="localhost:9092,localhost:9093,localhost:9094"):
        """Create a Kafka streaming DataFrame"""
        try:
            df = self.spark \
                .readStream \
                .format("kafka") \
                .option("kafka.bootstrap.servers", kafka_servers) \
                .option("subscribe", topics) \
                .option("startingOffsets", "latest") \
                .option("failOnDataLoss", "false") \
                .load()
            
            logger.info(f"Kafka stream created for topics: {topics}")
            return df
            
        except Exception as e:
            logger.error(f"Failed to create Kafka stream: {e}")
            raise
    
    def process_user_events(self):
        """Process user events stream with various transformations"""
        logger.info("Starting user events processing...")
        
        # Define schema for user events
        user_event_schema = StructType([
            StructField("timestamp", StringType(), True),
            StructField("producer_id", StringType(), True),
            StructField("record_id", IntegerType(), True),
            StructField("event_type", StringType(), True),
            StructField("user_id", StringType(), True),
            StructField("session_id", StringType(), True),
            StructField("metadata", StructType([
                StructField("browser", StringType(), True),
                StructField("platform", StringType(), True)
            ]), True)
        ])
        
        # Create Kafka stream
        kafka_df = self.create_kafka_stream("user-events")
        
        # Parse JSON and apply schema
        parsed_df = kafka_df.select(
            col("key").cast("string").alias("message_key"),
            from_json(col("value").cast("string"), user_event_schema).alias("data"),
            col("topic"),
            col("partition"),
            col("offset"),
            col("timestamp").alias("kafka_timestamp")
        ).select("message_key", "data.*", "topic", "partition", "offset", "kafka_timestamp")
        
        # Add processing timestamp
        enriched_df = parsed_df.withColumn("processing_time", current_timestamp())
        
        # Windowed aggregations
        windowed_counts = enriched_df \
            .withWatermark("processing_time", "10 minutes") \
            .groupBy(
                window(col("processing_time"), "5 minutes", "1 minute"),
                col("event_type"),
                col("metadata.platform")
            ) \
            .agg(
                count("*").alias("event_count"),
                countDistinct("user_id").alias("unique_users"),
                countDistinct("session_id").alias("unique_sessions")
            )
        
        # Output to console
        query1 = enriched_df.writeStream \
            .outputMode("append") \
            .format("console") \
            .option("truncate", False) \
            .option("numRows", 10) \
            .trigger(processingTime='30 seconds') \
            .start()
        
        # Output windowed aggregations
        query2 = windowed_counts.writeStream \
            .outputMode("update") \
            .format("console") \
            .option("truncate", False) \
            .trigger(processingTime='60 seconds') \
            .start()
        
        return [query1, query2]
    
    def process_transactions(self):
        """Process transaction stream with fraud detection logic"""
        logger.info("Starting transaction processing with fraud detection...")
        
        # Define schema for transactions
        transaction_schema = StructType([
            StructField("timestamp", StringType(), True),
            StructField("producer_id", StringType(), True),
            StructField("record_id", IntegerType(), True),
            StructField("transaction_id", StringType(), True),
            StructField("amount", DoubleType(), True),
            StructField("currency", StringType(), True),
            StructField("merchant_id", StringType(), True),
            StructField("status", StringType(), True)
        ])
        
        # Create Kafka stream
        kafka_df = self.create_kafka_stream("transactions")
        
        # Parse JSON
        parsed_df = kafka_df.select(
            col("key").cast("string").alias("message_key"),
            from_json(col("value").cast("string"), transaction_schema).alias("data"),
            col("timestamp").alias("kafka_timestamp")
        ).select("message_key", "data.*", "kafka_timestamp")
        
        # Add processing timestamp and convert timestamp
        enriched_df = parsed_df \
            .withColumn("processing_time", current_timestamp()) \
            .withColumn("transaction_time", to_timestamp(col("timestamp")))
        
        # Fraud detection logic
        fraud_detected_df = enriched_df \
            .withColumn("is_high_amount", when(col("amount") > 1000, True).otherwise(False)) \
            .withColumn("is_suspicious", 
                when((col("amount") > 500) & (col("status") == "pending"), True)
                .otherwise(False)
            )
        
        # Windowed aggregations for merchant analysis
        merchant_stats = enriched_df \
            .withWatermark("processing_time", "15 minutes") \
            .groupBy(
                window(col("processing_time"), "10 minutes", "5 minutes"),
                col("merchant_id"),
                col("currency")
            ) \
            .agg(
                count("*").alias("transaction_count"),
                sum("amount").alias("total_amount"),
                avg("amount").alias("avg_amount"),
                max("amount").alias("max_amount"),
                countDistinct("transaction_id").alias("unique_transactions")
            )
        
        # Output fraud alerts
        fraud_query = fraud_detected_df \
            .filter(col("is_suspicious") == True) \
            .writeStream \
            .outputMode("append") \
            .format("console") \
            .option("truncate", False) \
            .queryName("fraud_alerts") \
            .trigger(processingTime='15 seconds') \
            .start()
        
        # Output merchant statistics
        merchant_query = merchant_stats.writeStream \
            .outputMode("update") \
            .format("console") \
            .option("truncate", False) \
            .queryName("merchant_stats") \
            .trigger(processingTime='60 seconds') \
            .start()
        
        return [fraud_query, merchant_query]
    
    def process_sensor_data(self):
        """Process sensor data stream with anomaly detection"""
        logger.info("Starting sensor data processing with anomaly detection...")
        
        # Define schema for sensor data
        sensor_schema = StructType([
            StructField("timestamp", StringType(), True),
            StructField("producer_id", StringType(), True),
            StructField("record_id", IntegerType(), True),
            StructField("sensor_id", StringType(), True),
            StructField("temperature", DoubleType(), True),
            StructField("humidity", DoubleType(), True),
            StructField("pressure", DoubleType(), True),
            StructField("location", StructType([
                StructField("lat", DoubleType(), True),
                StructField("lon", DoubleType(), True)
            ]), True)
        ])
        
        # Create Kafka stream
        kafka_df = self.create_kafka_stream("sensor-data")
        
        # Parse JSON
        parsed_df = kafka_df.select(
            col("key").cast("string").alias("message_key"),
            from_json(col("value").cast("string"), sensor_schema).alias("data"),
            col("timestamp").alias("kafka_timestamp")
        ).select("message_key", "data.*", "kafka_timestamp")
        
        # Add processing timestamp
        enriched_df = parsed_df.withColumn("processing_time", current_timestamp())
        
        # Anomaly detection (simple threshold-based)
        anomaly_df = enriched_df \
            .withColumn("temp_anomaly", 
                when((col("temperature") < 0) | (col("temperature") > 50), True).otherwise(False)
            ) \
            .withColumn("humidity_anomaly",
                when((col("humidity") < 0) | (col("humidity") > 100), True).otherwise(False)
            ) \
            .withColumn("pressure_anomaly",
                when((col("pressure") < 900) | (col("pressure") > 1100), True).otherwise(False)
            ) \
            .withColumn("has_anomaly",
                col("temp_anomaly") | col("humidity_anomaly") | col("pressure_anomaly")
            )
        
        # Windowed statistics per sensor
        sensor_stats = enriched_df \
            .withWatermark("processing_time", "20 minutes") \
            .groupBy(
                window(col("processing_time"), "15 minutes", "5 minutes"),
                col("sensor_id")
            ) \
            .agg(
                count("*").alias("reading_count"),
                avg("temperature").alias("avg_temperature"),
                avg("humidity").alias("avg_humidity"),
                avg("pressure").alias("avg_pressure"),
                min("temperature").alias("min_temperature"),
                max("temperature").alias("max_temperature")
            )
        
        # Output anomalies
        anomaly_query = anomaly_df \
            .filter(col("has_anomaly") == True) \
            .writeStream \
            .outputMode("append") \
            .format("console") \
            .option("truncate", False) \
            .queryName("sensor_anomalies") \
            .trigger(processingTime='30 seconds') \
            .start()
        
        # Output sensor statistics
        stats_query = sensor_stats.writeStream \
            .outputMode("update") \
            .format("console") \
            .option("truncate", False) \
            .queryName("sensor_stats") \
            .trigger(processingTime='120 seconds') \
            .start()
        
        return [anomaly_query, stats_query]
    
    def run_multi_stream_processing(self):
        """Run multiple stream processing jobs concurrently"""
        logger.info("Starting multi-stream processing...")
        
        all_queries = []
        
        try:
            # Start user events processing
            user_queries = self.process_user_events()
            all_queries.extend(user_queries)
            
            # Start transaction processing
            transaction_queries = self.process_transactions()
            all_queries.extend(transaction_queries)
            
            # Start sensor data processing
            sensor_queries = self.process_sensor_data()
            all_queries.extend(sensor_queries)
            
            logger.info(f"Started {len(all_queries)} streaming queries")
            
            # Wait for all queries to terminate
            for query in all_queries:
                query.awaitTermination()
                
        except KeyboardInterrupt:
            logger.info("Stopping all streaming queries...")
            for query in all_queries:
                if query.isActive:
                    query.stop()
        except Exception as e:
            logger.error(f"Error in multi-stream processing: {e}")
            for query in all_queries:
                if query.isActive:
                    query.stop()
            raise
    
    def run_batch_processing_example(self):
        """Example of batch processing with Kafka data"""
        logger.info("Running batch processing example...")
        
        try:
            # Read from Kafka as batch
            batch_df = self.spark.read \
                .format("kafka") \
                .option("kafka.bootstrap.servers", "localhost:9092,localhost:9093,localhost:9094") \
                .option("subscribe", "user-events") \
                .option("startingOffsets", "earliest") \
                .option("endingOffsets", "latest") \
                .load()
            
            # Parse and analyze
            parsed_df = batch_df.select(
                col("key").cast("string").alias("message_key"),
                col("value").cast("string").alias("json_data"),
                col("topic"),
                col("partition"),
                col("offset"),
                col("timestamp")
            )
            
            # Show sample data
            logger.info("Sample batch data:")
            parsed_df.show(10, truncate=False)
            
            # Basic statistics
            total_messages = parsed_df.count()
            partitions = parsed_df.select("partition").distinct().count()
            
            logger.info(f"Total messages: {total_messages}")
            logger.info(f"Number of partitions: {partitions}")
            
            # Partition distribution
            partition_stats = parsed_df.groupBy("partition").count().orderBy("partition")
            logger.info("Messages per partition:")
            partition_stats.show()
            
        except Exception as e:
            logger.error(f"Error in batch processing: {e}")
            raise
    
    def stop(self):
        """Stop Spark session"""
        if self.spark:
            self.spark.stop()
            logger.info("Spark session stopped")

def main():
    """Main function to run Spark streaming examples"""
    app = SparkKafkaStreamingApp("KafkaSparkTestSuite")
    
    try:
        # Choose processing mode
        import sys
        if len(sys.argv) > 1:
            mode = sys.argv[1].lower()
        else:
            mode = "streaming"
        
        if mode == "batch":
            app.run_batch_processing_example()
        elif mode == "streaming":
            app.run_multi_stream_processing()
        else:
            logger.error("Invalid mode. Use 'batch' or 'streaming'")
            sys.exit(1)
            
    except Exception as e:
        logger.error(f"Application failed: {e}")
        sys.exit(1)
    finally:
        app.stop()

if __name__ == "__main__":
    main()
