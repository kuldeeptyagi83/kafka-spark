using Microsoft.Extensions.Logging;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace MTIDriverAppTestAutomation.Utils
{
    /// <summary>
    /// Utility class for Android-specific actions
    /// </summary>
    public class AndroidActions : UiAutomatorUtils
    {
        private static readonly ILogger<AndroidActions> Logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<AndroidActions>();
        protected PointerInputDevice Finger;

        public AndroidActions(AndroidDriver driver) : base(driver)
        {
            Finger = new PointerInputDevice(PointerKind.Touch, "finger");
        }

        /// <summary>
        /// Create and perform a click action at specific coordinates
        /// </summary>
        /// <param name="offsetX">X coordinate</param>
        /// <param name="offsetY">Y coordinate</param>
        public void CreateClickAction(int offsetX, int offsetY)
        {
            Logger.LogInformation("Creating click action at coordinates: {X},{Y}", offsetX, offsetY);
            
            var clickSequence = new ActionSequence(Finger, 0);
            clickSequence.AddAction(Finger.CreatePointerMove(CoordinateOrigin.Viewport, offsetX, offsetY, TimeSpan.FromMilliseconds(100)));
            clickSequence.AddAction(Finger.CreatePointerDown(MouseButton.Left));
            clickSequence.AddAction(Finger.CreatePause(TimeSpan.FromMilliseconds(250)));
            clickSequence.AddAction(Finger.CreatePointerUp(MouseButton.Left));

            Driver.PerformActions(new List<ActionSequence> { clickSequence });
        }

        /// <summary>
        /// Click on element using coordinates instead of Selenium click
        /// </summary>
        /// <param name="element">WebElement to click</param>
        public void TapElement(IWebElement element)
        {
            Logger.LogInformation("Tapping element");
            var location = element.Location;
            var size = element.Size;
            int centerX = location.X + size.Width / 2;
            int centerY = location.Y + size.Height / 2;
            CreateClickAction(centerX, centerY);
        }

        /// <summary>
        /// Swipe from one point to another
        /// </summary>
        /// <param name="startX">Starting X coordinate</param>
        /// <param name="startY">Starting Y coordinate</param>
        /// <param name="endX">Ending X coordinate</param>
        /// <param name="endY">Ending Y coordinate</param>
        /// <param name="durationMs">Duration of swipe in milliseconds</param>
        public void Swipe(int startX, int startY, int endX, int endY, int durationMs)
        {
            Logger.LogInformation("Swiping from ({StartX},{StartY}) to ({EndX},{EndY})", startX, startY, endX, endY);
            
            var swipeSequence = new ActionSequence(Finger, 0);
            swipeSequence.AddAction(Finger.CreatePointerMove(CoordinateOrigin.Viewport, startX, startY, TimeSpan.FromMilliseconds(0)));
            swipeSequence.AddAction(Finger.CreatePointerDown(MouseButton.Left));
            swipeSequence.AddAction(Finger.CreatePointerMove(CoordinateOrigin.Viewport, endX, endY, TimeSpan.FromMilliseconds(durationMs)));
            swipeSequence.AddAction(Finger.CreatePointerUp(MouseButton.Left));
            
            Driver.PerformActions(new List<ActionSequence> { swipeSequence });
        }

        /// <summary>
        /// Scroll down on the screen
        /// </summary>
        public void ScrollDown()
        {
            Logger.LogInformation("Scrolling down");
            var size = Driver.Manage().Window.Size;
            int startX = size.Width / 2;
            int startY = (int)(size.Height * 0.7);
            int endY = (int)(size.Height * 0.3);
            Swipe(startX, startY, startX, endY, 500);
        }

        /// <summary>
        /// Scroll up on the screen
        /// </summary>
        public void ScrollUp()
        {
            Logger.LogInformation("Scrolling up");
            var size = Driver.Manage().Window.Size;
            int startX = size.Width / 2;
            int startY = (int)(size.Height * 0.3);
            int endY = (int)(size.Height * 0.7);
            Swipe(startX, startY, startX, endY, 500);
        }

        /// <summary>
        /// Long press on an element
        /// </summary>
        /// <param name="element">WebElement to long press</param>
        /// <param name="durationMs">Duration of long press in milliseconds</param>
        public void LongPress(IWebElement element, int durationMs)
        {
            Logger.LogInformation("Long pressing element for {Duration}ms", durationMs);
            var location = element.Location;
            var size = element.Size;
            int centerX = location.X + size.Width / 2;
            int centerY = location.Y + size.Height / 2;

            var longPressSequence = new ActionSequence(Finger, 0);
            longPressSequence.AddAction(Finger.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.FromMilliseconds(0)));
            longPressSequence.AddAction(Finger.CreatePointerDown(MouseButton.Left));
            longPressSequence.AddAction(Finger.CreatePause(TimeSpan.FromMilliseconds(durationMs)));
            longPressSequence.AddAction(Finger.CreatePointerUp(MouseButton.Left));
            
            Driver.PerformActions(new List<ActionSequence> { longPressSequence });
        }

        /// <summary>
        /// Pinch (Zoom Out)
        /// </summary>
        /// <param name="centerX">Center X coordinate</param>
        /// <param name="centerY">Center Y coordinate</param>
        /// <param name="distance">Distance between fingers</param>
        public void Pinch(int centerX, int centerY, int distance)
        {
            Logger.LogInformation("Performing pinch gesture at ({X},{Y}) with distance {Distance}", centerX, centerY, distance);
            
            // First finger
            var finger1 = new PointerInputDevice(PointerKind.Touch, "finger1");
            var sequence1 = new ActionSequence(finger1, 0);

            // Second finger
            var finger2 = new PointerInputDevice(PointerKind.Touch, "finger2");
            var sequence2 = new ActionSequence(finger2, 0);

            // Move fingers to starting positions (apart)
            sequence1.AddAction(finger1.CreatePointerMove(CoordinateOrigin.Viewport, centerX + distance, centerY, TimeSpan.FromMilliseconds(0)));
            sequence2.AddAction(finger2.CreatePointerMove(CoordinateOrigin.Viewport, centerX - distance, centerY, TimeSpan.FromMilliseconds(0)));

            // Press down with both fingers
            sequence1.AddAction(finger1.CreatePointerDown(MouseButton.Left));
            sequence2.AddAction(finger2.CreatePointerDown(MouseButton.Left));

            // Move both fingers to center (pinch)
            sequence1.AddAction(finger1.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.FromMilliseconds(500)));
            sequence2.AddAction(finger2.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.FromMilliseconds(500)));

            // Release both fingers
            sequence1.AddAction(finger1.CreatePointerUp(MouseButton.Left));
            sequence2.AddAction(finger2.CreatePointerUp(MouseButton.Left));

            // Perform both sequences
            Driver.PerformActions(new List<ActionSequence> { sequence1, sequence2 });
        }

        /// <summary>
        /// Spread (Zoom In)
        /// </summary>
        /// <param name="centerX">Center X coordinate</param>
        /// <param name="centerY">Center Y coordinate</param>
        /// <param name="distance">Distance between fingers</param>
        public void Spread(int centerX, int centerY, int distance)
        {
            Logger.LogInformation("Performing spread gesture at ({X},{Y}) with distance {Distance}", centerX, centerY, distance);
            
            // First finger
            var finger1 = new PointerInputDevice(PointerKind.Touch, "finger1");
            var sequence1 = new ActionSequence(finger1, 0);

            // Second finger
            var finger2 = new PointerInputDevice(PointerKind.Touch, "finger2");
            var sequence2 = new ActionSequence(finger2, 0);

            // Move fingers to starting positions (center)
            sequence1.AddAction(finger1.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.FromMilliseconds(0)));
            sequence2.AddAction(finger2.CreatePointerMove(CoordinateOrigin.Viewport, centerX, centerY, TimeSpan.FromMilliseconds(0)));

            // Press down with both fingers
            sequence1.AddAction(finger1.CreatePointerDown(MouseButton.Left));
            sequence2.AddAction(finger2.CreatePointerDown(MouseButton.Left));

            // Move fingers apart
            sequence1.AddAction(finger1.CreatePointerMove(CoordinateOrigin.Viewport, centerX + distance, centerY, TimeSpan.FromMilliseconds(500)));
            sequence2.AddAction(finger2.CreatePointerMove(CoordinateOrigin.Viewport, centerX - distance, centerY, TimeSpan.FromMilliseconds(500)));

            // Release both fingers
            sequence1.AddAction(finger1.CreatePointerUp(MouseButton.Left));
            sequence2.AddAction(finger2.CreatePointerUp(MouseButton.Left));

            // Perform both sequences
            Driver.PerformActions(new List<ActionSequence> { sequence1, sequence2 });
        }
    }
}
