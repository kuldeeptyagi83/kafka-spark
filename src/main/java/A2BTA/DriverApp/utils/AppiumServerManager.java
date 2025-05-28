package A2BTA.DriverApp.utils;

import java.io.File;
import java.net.URL;
import java.util.logging.Level;
import java.util.logging.Logger;

import io.appium.java_client.service.local.AppiumDriverLocalService;
import io.appium.java_client.service.local.AppiumServiceBuilder;

/**
 * Centralized Appium server management class
 */
public class AppiumServerManager {
    private static final Logger LOGGER = Logger.getLogger(AppiumServerManager.class.getName());
    private static AppiumDriverLocalService service;

    /**
     * Start the Appium server with the specified configuration
     * @param appiumJsPath Path to the Appium JS file
     * @param serverIp Server IP address
     * @param serverPort Server port
     */
    public static void startServer(String appiumJsPath, String serverIp, int serverPort) {
            try {
                service = new AppiumServiceBuilder()
                        .withAppiumJS(new File(appiumJsPath))
                        .withIPAddress(serverIp)
                        .usingPort(serverPort)
                        .withArgument(() -> "--session-override")
                        .build();
                service.start();

                LOGGER.log(Level.INFO, "Appium server started successfully");
            } catch (Exception e) {
                LOGGER.log(Level.SEVERE, "Failed to start Appium server", e);
                throw new RuntimeException("Failed to start Appium server", e);
            }
    }

    /**
     * @return URL of the Appium server
     */
    public static URL getServiceUrl() {
        return service.getUrl();
    }


    /**
     * Stop the Appium server
     */
    public static void stopServer() {
        if (service != null ) {
            service.stop();
            LOGGER.log(Level.INFO, "Appium server stopped successfully");
        }
    }




}
