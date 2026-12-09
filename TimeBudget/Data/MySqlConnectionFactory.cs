using MySqlConnector;
using System.Text.Json;

namespace TimeBudget.Data;

/// <summary>
/// DB 설정을 읽을 수 없거나 연결 문자열 형식이 잘못되었을 때 발생합니다.
/// 실제 연결 문자열은 예외 메시지에 포함하지 않습니다.
/// </summary>
public sealed class DatabaseConfigurationException : InvalidOperationException
{
    public DatabaseConfigurationException(string message)
        : base(message)
    {
    }

    public DatabaseConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// 안전한 외부 설정에서 연결 문자열을 읽고 MySQL 연결 객체를 만드는 클래스입니다.
/// 실제 비밀값은 프로젝트 파일에 포함하지 않습니다.
/// </summary>
public sealed class MySqlConnectionFactory
{
    public const string ConnectionStringEnvironmentVariable =
        "TIMEBUDGET_DB_CONNECTION_STRING";
    public const string SettingsPathEnvironmentVariable =
        "TIMEBUDGET_DBSETTINGS_PATH";

    private const string SettingsFileName = "dbsettings.json";
    private const string ExampleSettingsFileName = "dbsettings.example.json";
    private const string PlaceholderPassword = "CHANGE_ME";

    private readonly string _connectionString;

    /// <summary>
    /// 우선순위에 따라 연결 문자열을 읽고 형식을 미리 검사합니다.
    /// 따라서 잘못된 연결 문자열이 나중에 Form 이벤트에서 ArgumentException으로
    /// 갑자기 전달되지 않습니다.
    /// </summary>
    public MySqlConnectionFactory()
    {
        _connectionString = LoadConnectionString();
    }

    /// <summary>사용자가 실제 설정을 둘 수 있는 기본 사용자 전용 경로입니다.</summary>
    public static string GetUserSettingsPath()
    {
        string localApplicationData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        return Path.Combine(
            localApplicationData,
            "TimeBudget",
            SettingsFileName);
    }

    /// <summary>비밀값을 포함하지 않는 DB 설정 안내를 반환합니다.</summary>
    public static string GetConfigurationGuide()
    {
        string userSettingsPath = GetUserSettingsPath();
        string legacyOutputPath = Path.Combine(
            AppContext.BaseDirectory,
            SettingsFileName);
        string examplePath = Path.Combine(
            AppContext.BaseDirectory,
            ExampleSettingsFileName);

        return string.Join(
            Environment.NewLine,
            "DB 설정 우선순위:",
            $"1. 환경 변수 {ConnectionStringEnvironmentVariable}",
            $"2. 환경 변수 {SettingsPathEnvironmentVariable}가 가리키는 JSON 파일",
            $"3. 사용자 전용 파일 {userSettingsPath}",
            $"4. 기존 개발 환경용 파일 {legacyOutputPath}",
            $"예제 파일 {examplePath}을 사용자 전용 경로에 복사한 뒤 값을 입력하세요.",
            "실제 dbsettings.json은 프로젝트에 추가하지 마세요.");
    }

    private static string LoadConnectionString()
    {
        string? environmentConnectionString = Environment.GetEnvironmentVariable(
            ConnectionStringEnvironmentVariable);

        if (!string.IsNullOrWhiteSpace(environmentConnectionString))
        {
            return ValidateConnectionString(
                environmentConnectionString,
                $"환경 변수 {ConnectionStringEnvironmentVariable}");
        }

        string? configuredSettingsPath = Environment.GetEnvironmentVariable(
            SettingsPathEnvironmentVariable);

        if (!string.IsNullOrWhiteSpace(configuredSettingsPath))
        {
            string fullPath;
            try
            {
                string expandedPath = Environment.ExpandEnvironmentVariables(
                    configuredSettingsPath.Trim());
                fullPath = Path.GetFullPath(expandedPath);
            }
            catch (Exception exception) when (
                exception is ArgumentException or
                NotSupportedException or
                PathTooLongException)
            {
                throw new DatabaseConfigurationException(
                    $"환경 변수 {SettingsPathEnvironmentVariable}의 경로 형식이 올바르지 않습니다.",
                    exception);
            }

            return LoadFromSettingsFile(fullPath, pathWasExplicitlyConfigured: true);
        }

        string userSettingsPath = GetUserSettingsPath();
        if (File.Exists(userSettingsPath))
        {
            return LoadFromSettingsFile(
                userSettingsPath,
                pathWasExplicitlyConfigured: false);
        }

        string legacyOutputPath = Path.Combine(
            AppContext.BaseDirectory,
            SettingsFileName);
        if (File.Exists(legacyOutputPath))
        {
            return LoadFromSettingsFile(
                legacyOutputPath,
                pathWasExplicitlyConfigured: false);
        }

        throw new DatabaseConfigurationException(
            "DB 설정을 찾지 못했습니다." +
            Environment.NewLine +
            GetConfigurationGuide());
    }

    private static string LoadFromSettingsFile(
        string path,
        bool pathWasExplicitlyConfigured)
    {
        if (!File.Exists(path))
        {
            string prefix = pathWasExplicitlyConfigured
                ? $"환경 변수 {SettingsPathEnvironmentVariable}가 가리키는"
                : "필요한";

            throw new DatabaseConfigurationException(
                $"{prefix} DB 설정 파일을 찾지 못했습니다: {path}");
        }

        try
        {
            using FileStream stream = File.OpenRead(path);
            using JsonDocument document = JsonDocument.Parse(stream);

            if (!document.RootElement.TryGetProperty(
                    "ConnectionStrings",
                    out JsonElement connectionStrings) ||
                !connectionStrings.TryGetProperty(
                    "TimeBudgetDb",
                    out JsonElement timeBudgetDb) ||
                timeBudgetDb.ValueKind != JsonValueKind.String)
            {
                throw new DatabaseConfigurationException(
                    $"DB 설정 파일에 ConnectionStrings:TimeBudgetDb 문자열이 없습니다: {path}");
            }

            return ValidateConnectionString(
                timeBudgetDb.GetString(),
                $"DB 설정 파일 {path}");
        }
        catch (DatabaseConfigurationException)
        {
            throw;
        }
        catch (JsonException exception)
        {
            throw new DatabaseConfigurationException(
                $"DB 설정 파일의 JSON 형식이 올바르지 않습니다: {path}",
                exception);
        }
        catch (IOException exception)
        {
            throw new DatabaseConfigurationException(
                $"DB 설정 파일을 읽지 못했습니다: {path}",
                exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new DatabaseConfigurationException(
                $"DB 설정 파일을 읽을 권한이 없습니다: {path}",
                exception);
        }
    }

    private static string ValidateConnectionString(
        string? connectionString,
        string sourceDescription)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new DatabaseConfigurationException(
                $"{sourceDescription}에 TimeBudgetDb 연결 문자열이 비어 있습니다.");
        }

        MySqlConnectionStringBuilder builder;
        try
        {
            builder = new MySqlConnectionStringBuilder(connectionString);
        }
        catch (ArgumentException exception)
        {
            throw new DatabaseConfigurationException(
                $"{sourceDescription}의 MySQL 연결 문자열 형식이 올바르지 않습니다.",
                exception);
        }

        if (string.IsNullOrWhiteSpace(builder.Server) ||
            string.IsNullOrWhiteSpace(builder.Database) ||
            string.IsNullOrWhiteSpace(builder.UserID))
        {
            throw new DatabaseConfigurationException(
                $"{sourceDescription}에는 Server, Database, User ID가 모두 필요합니다.");
        }

        if (string.Equals(
                builder.Password,
                PlaceholderPassword,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new DatabaseConfigurationException(
                $"{sourceDescription}에 예제 비밀번호가 남아 있습니다. 실제 로컬 설정을 별도로 구성해 주세요.");
        }

        // Builder가 다시 만든 문자열을 보관해 생성 시점 이후의 형식 오류를 막습니다.
        return builder.ConnectionString;
    }

    /// <summary>
    /// Repository가 사용할 아직 열리지 않은 새 MySQL 연결 객체를 만듭니다.
    /// </summary>
    public MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}
