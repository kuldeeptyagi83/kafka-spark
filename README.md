# MTI Driver App Test Automation

This project contains automated tests for the MTI Driver App using Appium and TestNG.

## Project Structure

The project follows a standard Java project structure:

```
src/
├── main/
│   ├── java/
│   │   └── A2BTA/
│   │       └── DriverApp/
│   │           ├── pages/       # Page objects for the app
│   │           └── utils/       # Utility classes
│   └── resources/
│       └── config.properties    # Configuration properties
└── test/
    └── java/
        └── A2BTA/
            └── DriverApp/
                ├── listeners/   # TestNG listeners
                └── ...          # Test classes
```

## Maven to Gradle Migration

This project has been migrated from Maven to Gradle. The following files were created/modified:

- `build.gradle` - Main build file with dependencies and configurations
- `settings.gradle` - Project settings
- `gradle/wrapper/` - Gradle wrapper files
- `gradlew` and `gradlew.bat` - Gradle wrapper scripts

## Dependencies

The project uses the following main dependencies:

- Java 11 or higher
- Appium Java Client 9.3.0
- TestNG 7.10.2
- Selenium Support 4.23.1
- Apache Commons IO 2.16.1
- Jackson Databind 2.17.2
- JUnit Jupiter (for additional testing capabilities)

## Building the Project

To build the project, run:

```bash
./gradlew build
```

## Running Tests

To run the tests, use:

```bash
./gradlew test
```

## Creating a JAR with Dependencies

To create a JAR file with all dependencies included:

```bash
./gradlew fatJar
```

The JAR will be created in the `build/libs/` directory with the name `DriverApp-0.0.1-SNAPSHOT-all.jar`.

## IDE Support

The project can be imported into any IDE that supports Gradle, such as IntelliJ IDEA or Eclipse.

### IntelliJ IDEA

1. Select "Import Project"
2. Navigate to the project directory
3. Select "Import project from external model" and choose "Gradle"
4. Follow the prompts to complete the import

### Eclipse

1. Select "Import" > "Gradle" > "Existing Gradle Project"
2. Navigate to the project directory
3. Follow the prompts to complete the import
