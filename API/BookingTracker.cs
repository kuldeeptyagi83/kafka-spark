using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Shared utility for tracking booking IDs created during test execution
    /// This eliminates code duplication between different test classes
    /// </summary>
    public static class BookingTracker
    {
        // Static collection to track all booking IDs created during test execution
        private static readonly List<(string TestName, string EnvelopeType, string BookingId, DateTime CreatedAt)> _allBookingIds = new();
        private static readonly object _bookingIdsLock = new object();

        /// <summary>
        /// Track a booking ID created during test execution
        /// </summary>
        /// <param name="testName">Name of the test that created the booking</param>
        /// <param name="envelopeType">Type of envelope used</param>
        /// <param name="bookingId">The booking ID that was created</param>
        public static void TrackBookingId(string testName, string envelopeType, string bookingId)
        {
            lock (_bookingIdsLock)
            {
                _allBookingIds.Add((testName, envelopeType, bookingId, DateTime.Now));
            }
        }

        /// <summary>
        /// Get all tracked booking IDs
        /// </summary>
        /// <returns>List of all tracked bookings</returns>
        public static List<(string TestName, string EnvelopeType, string BookingId, DateTime CreatedAt)> GetAllBookingIds()
        {
            lock (_bookingIdsLock)
            {
                return new List<(string, string, string, DateTime)>(_allBookingIds);
            }
        }

        /// <summary>
        /// Clear all tracked booking IDs (useful for test cleanup)
        /// </summary>
        public static void ClearAllBookingIds()
        {
            lock (_bookingIdsLock)
            {
                _allBookingIds.Clear();
            }
        }

        /// <summary>
        /// Get the count of tracked booking IDs
        /// </summary>
        /// <returns>Number of tracked bookings</returns>
        public static int GetBookingCount()
        {
            lock (_bookingIdsLock)
            {
                return _allBookingIds.Count;
            }
        }

        /// <summary>
        /// Log all booking IDs created during test execution
        /// </summary>
        public static void LogAllBookingIds()
        {
            lock (_bookingIdsLock)
            {
                if (_allBookingIds.Count == 0)
                {
                    TestContext.Out.WriteLine("=== BOOKING IDS SUMMARY ===");
                    TestContext.Out.WriteLine("No booking IDs were created during this test run.");
                    TestContext.Out.WriteLine("============================");
                    return;
                }

                TestContext.Out.WriteLine("=== BOOKING IDS SUMMARY ===");
                TestContext.Out.WriteLine($"Total bookings created: {_allBookingIds.Count}");
                TestContext.Out.WriteLine("============================");

                // Group by test name for better organization
                var groupedBookings = _allBookingIds.GroupBy(b => b.TestName).OrderBy(g => g.Key);

                foreach (var testGroup in groupedBookings)
                {
                    TestContext.Out.WriteLine($"\n[{testGroup.Key}]");
                    foreach (var booking in testGroup.OrderBy(b => b.CreatedAt))
                    {
                        TestContext.Out.WriteLine($"  {booking.EnvelopeType}: {booking.BookingId} (Created: {booking.CreatedAt:yyyy-MM-dd HH:mm:ss})");
                    }
                }

                TestContext.Out.WriteLine("\n=== ALL BOOKING IDS (Chronological) ===");
                foreach (var booking in _allBookingIds.OrderBy(b => b.CreatedAt))
                {
                    TestContext.Out.WriteLine($"{booking.CreatedAt:yyyy-MM-dd HH:mm:ss} | {booking.TestName} | {booking.EnvelopeType} | {booking.BookingId}");
                }

                TestContext.Out.WriteLine("\n=== BOOKING IDS ONLY (for easy copy/paste) ===");
                var bookingIdsOnly = _allBookingIds.Select(b => b.BookingId).ToList();
                TestContext.Out.WriteLine(string.Join(", ", bookingIdsOnly));
                TestContext.Out.WriteLine("===============================================");
            }
        }

        /// <summary>
        /// Get booking IDs grouped by test name
        /// </summary>
        /// <returns>Dictionary with test names as keys and booking lists as values</returns>
        public static Dictionary<string, List<(string EnvelopeType, string BookingId, DateTime CreatedAt)>> GetBookingsByTest()
        {
            lock (_bookingIdsLock)
            {
                return _allBookingIds
                    .GroupBy(b => b.TestName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(b => (b.EnvelopeType, b.BookingId, b.CreatedAt)).ToList()
                    );
            }
        }

        /// <summary>
        /// Get booking IDs for a specific test
        /// </summary>
        /// <param name="testName">Name of the test</param>
        /// <returns>List of bookings for the specified test</returns>
        public static List<(string EnvelopeType, string BookingId, DateTime CreatedAt)> GetBookingsForTest(string testName)
        {
            lock (_bookingIdsLock)
            {
                return _allBookingIds
                    .Where(b => b.TestName == testName)
                    .Select(b => (b.EnvelopeType, b.BookingId, b.CreatedAt))
                    .ToList();
            }
        }
    }
}
