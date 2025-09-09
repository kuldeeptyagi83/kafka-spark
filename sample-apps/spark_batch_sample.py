#!/usr/bin/env python3
"""
Sample Spark Batch Processing Application
Demonstrates various batch processing patterns for testing and validation
"""

import os
import sys
from pyspark.sql import SparkSession
from pyspark.sql.functions import *
from pyspark.sql.types import *
from pyspark.sql.window import Window
import logging
from datetime import datetime, timedelta
import random

# Configure logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class SparkBatchProcessingApp:
    def __init__(self, app_name="SparkBatchProcessingTest"):
        """Initialize Spark session for batch processing"""
        self.app_name = app_name
        self.spark = None
        self.setup_spark_session()
    
    def setup_spark_session(self):
        """Setup Spark session with batch processing configurations"""
        try:
            self.spark = SparkSession.builder \
                .appName(self.app_name) \
                .config("spark.sql.adaptive.enabled", "true") \
                .config("spark.sql.adaptive.coalescePartitions.enabled", "true") \
                .config("spark.sql.adaptive.skewJoin.enabled", "true") \
                .config("spark.serializer", "org.apache.spark.serializer.KryoSerializer") \
                .config("spark.sql.execution.arrow.pyspark.enabled", "true") \
                .config("spark.sql.parquet.compression.codec", "snappy") \
                .getOrCreate()
            
            self.spark.sparkContext.setLogLevel("WARN")
            logger.info(f"Spark session initialized: {self.app_name}")
            
        except Exception as e:
            logger.error(f"Failed to initialize Spark session: {e}")
            raise
    
    def generate_sample_datasets(self):
        """Generate sample datasets for batch processing"""
        logger.info("Generating sample datasets...")
        
        # Generate user data
        users_data = []
        for i in range(1000):
            users_data.append({
                'user_id': f'user_{i}',
                'name': f'User {i}',
                'age': random.randint(18, 80),
                'city': random.choice(['New York', 'London', 'Tokyo', 'Sydney', 'Berlin']),
                'country': random.choice(['USA', 'UK', 'Japan', 'Australia', 'Germany']),
                'registration_date': (datetime.now() - timedelta(days=random.randint(1, 365))).strftime('%Y-%m-%d'),
                'is_premium': random.choice([True, False])
            })
        
        users_schema = StructType([
            StructField("user_id", StringType(), True),
            StructField("name", StringType(), True),
            StructField("age", IntegerType(), True),
            StructField("city", StringType(), True),
            StructField("country", StringType(), True),
            StructField("registration_date", StringType(), True),
            StructField("is_premium", BooleanType(), True)
        ])
        
        users_df = self.spark.createDataFrame(users_data, users_schema)
        
        # Generate orders data
        orders_data = []
        for i in range(5000):
            user_id = f'user_{random.randint(0, 999)}'
            orders_data.append({
                'order_id': f'order_{i}',
                'user_id': user_id,
                'product_category': random.choice(['Electronics', 'Clothing', 'Books', 'Home', 'Sports']),
                'amount': round(random.uniform(10.0, 1000.0), 2),
                'order_date': (datetime.now() - timedelta(days=random.randint(1, 90))).strftime('%Y-%m-%d'),
                'status': random.choice(['completed', 'pending', 'cancelled', 'refunded'])
            })
        
        orders_schema = StructType([
            StructField("order_id", StringType(), True),
            StructField("user_id", StringType(), True),
            StructField("product_category", StringType(), True),
            StructField("amount", DoubleType(), True),
            StructField("order_date", StringType(), True),
            StructField("status", StringType(), True)
        ])
        
        orders_df = self.spark.createDataFrame(orders_data, orders_schema)
        
        # Generate product data
        products_data = []
        categories = ['Electronics', 'Clothing', 'Books', 'Home', 'Sports']
        for i in range(200):
            products_data.append({
                'product_id': f'product_{i}',
                'product_name': f'Product {i}',
                'category': random.choice(categories),
                'price': round(random.uniform(5.0, 500.0), 2),
                'stock_quantity': random.randint(0, 1000),
                'supplier': f'Supplier {random.randint(1, 20)}'
            })
        
        products_schema = StructType([
            StructField("product_id", StringType(), True),
            StructField("product_name", StringType(), True),
            StructField("category", StringType(), True),
            StructField("price", DoubleType(), True),
            StructField("stock_quantity", IntegerType(), True),
            StructField("supplier", StringType(), True)
        ])
        
        products_df = self.spark.createDataFrame(products_data, products_schema)
        
        return users_df, orders_df, products_df
    
    def demonstrate_basic_transformations(self, users_df, orders_df):
        """Demonstrate basic DataFrame transformations"""
        logger.info("=== Basic Transformations Demo ===")
        
        # Filter operations
        premium_users = users_df.filter(col("is_premium") == True)
        logger.info(f"Premium users count: {premium_users.count()}")
        
        # Select and rename columns
        user_summary = users_df.select(
            col("user_id"),
            col("name"),
            col("age"),
            col("city").alias("location"),
            col("is_premium").alias("premium_status")
        )
        
        logger.info("User summary sample:")
        user_summary.show(10)
        
        # Add computed columns
        orders_with_tax = orders_df.withColumn(
            "tax_amount", 
            col("amount") * 0.1
        ).withColumn(
            "total_amount",
            col("amount") + col("tax_amount")
        )
        
        logger.info("Orders with tax calculation:")
        orders_with_tax.select("order_id", "amount", "tax_amount", "total_amount").show(10)
        
        # Group by and aggregations
        category_stats = orders_df.groupBy("product_category").agg(
            count("*").alias("order_count"),
            sum("amount").alias("total_revenue"),
            avg("amount").alias("avg_order_value"),
            min("amount").alias("min_order"),
            max("amount").alias("max_order")
        ).orderBy(desc("total_revenue"))
        
        logger.info("Category statistics:")
        category_stats.show()
        
        return user_summary, orders_with_tax, category_stats
    
    def demonstrate_joins_and_relationships(self, users_df, orders_df, products_df):
        """Demonstrate various join operations"""
        logger.info("=== Joins and Relationships Demo ===")
        
        # Inner join - users with their orders
        user_orders = users_df.join(
            orders_df,
            users_df.user_id == orders_df.user_id,
            "inner"
        ).select(
            users_df.user_id,
            users_df.name,
            users_df.city,
            users_df.is_premium,
            orders_df.order_id,
            orders_df.amount,
            orders_df.order_date,
            orders_df.status
        )
        
        logger.info(f"User-Orders join result count: {user_orders.count()}")
        user_orders.show(10)
        
        # Left join - all users with their order counts (including users with no orders)
        user_order_counts = users_df.join(
            orders_df.groupBy("user_id").agg(
                count("*").alias("order_count"),
                sum("amount").alias("total_spent")
            ),
            "user_id",
            "left"
        ).fillna(0, ["order_count", "total_spent"])
        
        logger.info("Users with order counts (including zero orders):")
        user_order_counts.select("user_id", "name", "order_count", "total_spent").show(15)
        
        # Complex join with multiple conditions
        premium_user_large_orders = users_df.join(
            orders_df,
            (users_df.user_id == orders_df.user_id) & 
            (users_df.is_premium == True) & 
            (orders_df.amount > 100),
            "inner"
        )
        
        logger.info(f"Premium users with large orders: {premium_user_large_orders.count()}")
        
        return user_orders, user_order_counts, premium_user_large_orders
    
    def demonstrate_window_functions(self, orders_df):
        """Demonstrate window functions for advanced analytics"""
        logger.info("=== Window Functions Demo ===")
        
        # Convert order_date to proper date type
        orders_with_date = orders_df.withColumn(
            "order_date_parsed",
            to_date(col("order_date"), "yyyy-MM-dd")
        )
        
        # Window specification for user-based calculations
        user_window = Window.partitionBy("user_id").orderBy("order_date_parsed")
        
        # Add row numbers, ranks, and running totals
        orders_with_window = orders_with_date.withColumn(
            "order_sequence", row_number().over(user_window)
        ).withColumn(
            "order_rank", rank().over(user_window)
        ).withColumn(
            "running_total", sum("amount").over(user_window)
        ).withColumn(
            "previous_order_amount", lag("amount", 1).over(user_window)
        ).withColumn(
            "next_order_amount", lead("amount", 1).over(user_window)
        )
        
        logger.info("Orders with window functions:")
        orders_with_window.select(
            "user_id", "order_id", "amount", "order_date",
            "order_sequence", "running_total", "previous_order_amount"
        ).show(20)
        
        # Category-based window for percentiles
        category_window = Window.partitionBy("product_category")
        
        orders_with_percentiles = orders_with_date.withColumn(
            "category_percentile",
            percent_rank().over(category_window.orderBy("amount"))
        ).withColumn(
            "category_avg",
            avg("amount").over(category_window)
        )
        
        logger.info("Orders with category percentiles:")
        orders_with_percentiles.select(
            "order_id", "product_category", "amount", 
            "category_percentile", "category_avg"
        ).show(15)
        
        return orders_with_window, orders_with_percentiles
    
    def demonstrate_advanced_aggregations(self, users_df, orders_df):
        """Demonstrate advanced aggregation patterns"""
        logger.info("=== Advanced Aggregations Demo ===")
        
        # Multi-level grouping with rollup
        rollup_stats = orders_df.rollup("product_category", "status").agg(
            count("*").alias("order_count"),
            sum("amount").alias("total_amount"),
            avg("amount").alias("avg_amount")
        ).orderBy("product_category", "status")
        
        logger.info("Rollup statistics (category and status):")
        rollup_stats.show(30)
        
        # Cube for multi-dimensional analysis
        cube_stats = orders_df.cube("product_category", "status").agg(
            count("*").alias("order_count"),
            sum("amount").alias("total_amount")
        ).orderBy("product_category", "status")
        
        logger.info("Cube statistics:")
        cube_stats.show(40)
        
        # Pivot table
        pivot_stats = orders_df.groupBy("product_category").pivot("status").agg(
            count("*").alias("count"),
            sum("amount").alias("revenue")
        )
        
        logger.info("Pivot table (category vs status):")
        pivot_stats.show()
        
        # Complex aggregations with multiple conditions
        user_segments = users_df.join(
            orders_df.groupBy("user_id").agg(
                count("*").alias("total_orders"),
                sum("amount").alias("total_spent"),
                avg("amount").alias("avg_order_value"),
                countDistinct("product_category").alias("categories_purchased")
            ),
            "user_id",
            "left"
        ).fillna(0).withColumn(
            "customer_segment",
            when((col("total_spent") > 500) & (col("total_orders") > 5), "VIP")
            .when((col("total_spent") > 200) & (col("total_orders") > 2), "Regular")
            .otherwise("New")
        )
        
        logger.info("Customer segmentation:")
        user_segments.groupBy("customer_segment").agg(
            count("*").alias("customer_count"),
            avg("total_spent").alias("avg_spent"),
            avg("total_orders").alias("avg_orders")
        ).show()
        
        return rollup_stats, cube_stats, pivot_stats, user_segments
    
    def demonstrate_data_quality_checks(self, users_df, orders_df):
        """Demonstrate data quality and validation checks"""
        logger.info("=== Data Quality Checks Demo ===")
        
        # Check for null values
        logger.info("Null value analysis for users:")
        for column in users_df.columns:
            null_count = users_df.filter(col(column).isNull()).count()
            total_count = users_df.count()
            null_percentage = (null_count / total_count) * 100
            logger.info(f"  {column}: {null_count} nulls ({null_percentage:.2f}%)")
        
        # Check for duplicates
        total_users = users_df.count()
        distinct_users = users_df.distinct().count()
        logger.info(f"Users - Total: {total_users}, Distinct: {distinct_users}, Duplicates: {total_users - distinct_users}")
        
        # Data validation rules
        invalid_ages = users_df.filter((col("age") < 0) | (col("age") > 120)).count()
        logger.info(f"Users with invalid ages: {invalid_ages}")
        
        invalid_amounts = orders_df.filter(col("amount") <= 0).count()
        logger.info(f"Orders with invalid amounts: {invalid_amounts}")
        
        # Referential integrity check
        users_with_orders = orders_df.select("user_id").distinct()
        all_users = users_df.select("user_id")
        
        orphaned_orders = users_with_orders.join(all_users, "user_id", "left_anti").count()
        logger.info(f"Orders with non-existent users: {orphaned_orders}")
        
        # Statistical outliers
        amount_stats = orders_df.select("amount").describe()
        logger.info("Order amount statistics:")
        amount_stats.show()
        
        # Identify outliers using IQR method
        quantiles = orders_df.approxQuantile("amount", [0.25, 0.75], 0.05)
        if len(quantiles) == 2:
            q1, q3 = quantiles
            iqr = q3 - q1
            lower_bound = q1 - 1.5 * iqr
            upper_bound = q3 + 1.5 * iqr
            
            outliers = orders_df.filter(
                (col("amount") < lower_bound) | (col("amount") > upper_bound)
            ).count()
            
            logger.info(f"Statistical outliers in order amounts: {outliers}")
    
    def demonstrate_performance_optimizations(self, orders_df):
        """Demonstrate performance optimization techniques"""
        logger.info("=== Performance Optimizations Demo ===")
        
        # Cache frequently used DataFrames
        orders_df.cache()
        logger.info("DataFrame cached for repeated operations")
        
        # Repartitioning for better parallelism
        original_partitions = orders_df.rdd.getNumPartitions()
        logger.info(f"Original partitions: {original_partitions}")
        
        # Repartition by a column for better join performance
        repartitioned_orders = orders_df.repartition(col("product_category"))
        new_partitions = repartitioned_orders.rdd.getNumPartitions()
        logger.info(f"Repartitioned by category: {new_partitions} partitions")
        
        # Coalesce to reduce partitions
        coalesced_orders = orders_df.coalesce(2)
        coalesced_partitions = coalesced_orders.rdd.getNumPartitions()
        logger.info(f"Coalesced partitions: {coalesced_partitions}")
        
        # Broadcast join simulation (for small lookup tables)
        category_mapping = self.spark.createDataFrame([
            ("Electronics", "ELEC"),
            ("Clothing", "CLTH"),
            ("Books", "BOOK"),
            ("Home", "HOME"),
            ("Sports", "SPRT")
        ], ["category", "category_code"])
        
        # Broadcast the small DataFrame
        from pyspark.sql.functions import broadcast
        orders_with_codes = orders_df.join(
            broadcast(category_mapping),
            orders_df.product_category == category_mapping.category,
            "left"
        ).select(orders_df["*"], category_mapping.category_code)
        
        logger.info("Orders with broadcasted category codes:")
        orders_with_codes.select("order_id", "product_category", "category_code").show(10)
        
        # Explain query plan
        logger.info("Query execution plan:")
        orders_with_codes.explain(True)
    
    def demonstrate_file_operations(self, users_df, orders_df):
        """Demonstrate file I/O operations"""
        logger.info("=== File Operations Demo ===")
        
        output_path = "/tmp/spark_batch_output"
        
        try:
            # Write to Parquet (columnar format, good for analytics)
            logger.info("Writing data to Parquet format...")
            users_df.write.mode("overwrite").parquet(f"{output_path}/users_parquet")
            
            # Write to JSON
            logger.info("Writing data to JSON format...")
            orders_df.limit(100).write.mode("overwrite").json(f"{output_path}/orders_json")
            
            # Write to CSV with headers
            logger.info("Writing data to CSV format...")
            users_df.limit(50).write.mode("overwrite").option("header", "true").csv(f"{output_path}/users_csv")
            
            # Read back from Parquet
            logger.info("Reading back from Parquet...")
            users_from_parquet = self.spark.read.parquet(f"{output_path}/users_parquet")
            logger.info(f"Users read from Parquet: {users_from_parquet.count()}")
            
            # Partitioned write (useful for large datasets)
            logger.info("Writing partitioned data...")
            orders_df.write.mode("overwrite").partitionBy("product_category").parquet(f"{output_path}/orders_partitioned")
            
            # Read specific partition
            electronics_orders = self.spark.read.parquet(f"{output_path}/orders_partitioned/product_category=Electronics")
            logger.info(f"Electronics orders: {electronics_orders.count()}")
            
        except Exception as e:
            logger.error(f"File operations error: {e}")
    
    def run_comprehensive_batch_analysis(self):
        """Run a comprehensive batch analysis workflow"""
        logger.info("=== Comprehensive Batch Analysis Workflow ===")
        
        try:
            # Generate sample data
            users_df, orders_df, products_df = self.generate_sample_datasets()
            
            # Basic transformations
            user_summary, orders_with_tax, category_stats = self.demonstrate_basic_transformations(users_df, orders_df)
            
            # Joins and relationships
            user_orders, user_order_counts, premium_large_orders = self.demonstrate_joins_and_relationships(
                users_df, orders_df, products_df
            )
            
            # Window functions
            orders_with_window, orders_with_percentiles = self.demonstrate_window_functions(orders_df)
            
            # Advanced aggregations
            rollup_stats, cube_stats, pivot_stats, user_segments = self.demonstrate_advanced_aggregations(
                users_df, orders_df
            )
            
            # Data quality checks
            self.demonstrate_data_quality_checks(users_df, orders_df)
            
            # Performance optimizations
            self.demonstrate_performance_optimizations(orders_df)
            
            # File operations
            self.demonstrate_file_operations(users_df, orders_df)
            
            logger.info("Comprehensive batch analysis completed successfully!")
            
        except Exception as e:
            logger.error(f"Batch analysis failed: {e}")
            raise
    
    def stop(self):
        """Stop Spark session"""
        if self.spark:
            self.spark.stop()
            logger.info("Spark session stopped")

def main():
    """Main function to run batch processing examples"""
    app = SparkBatchProcessingApp("SparkBatchTestSuite")
    
    try:
        app.run_comprehensive_batch_analysis()
        
    except Exception as e:
        logger.error(f"Batch processing application failed: {e}")
        sys.exit(1)
    finally:
        app.stop()

if __name__ == "__main__":
    main()
