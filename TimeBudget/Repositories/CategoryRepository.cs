using MySqlConnector;
using System.Globalization;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// categories 테이블의 조회와 수정을 담당하는 담당자 A의 Repository입니다.
/// 시스템 카테고리와 여러 사용자 정의 카테고리를 DB에서 가져오거나 변경합니다.
/// </summary>
public sealed class CategoryRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public CategoryRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 사용 중인 카테고리를 화면 표시 순서대로 가져옵니다.
    /// 일정 추가 Form의 카테고리 ComboBox와 카테고리 설정 Form에서 사용합니다.
    /// </summary>
    /// <returns>
    /// Category 객체 목록입니다. 카테고리가 없으면 null이 아니라 빈 List를 반환합니다.
    /// </returns>
    public async Task<List<Category>> GetActiveAsync()
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE user_id = @userId
  AND is_active = TRUE
ORDER BY sort_order, category_id;";

        List<Category> categories = new();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            categories.Add(ReadCategory(reader));
        }

        return categories;
    }

    /// <summary>카테고리 ID로 현재 사용자의 카테고리 한 건을 가져옵니다.</summary>
    /// <param name="categoryId">찾고 싶은 categories.category_id 값입니다.</param>
    /// <returns>찾은 Category 객체이며, 없으면 null입니다.</returns>
    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadCategory(reader);
    }

    /// <summary>
    /// 사용자 정의 카테고리를 추가합니다.
    /// 같은 이름의 비활성 카테고리가 있으면 새 행을 만들지 않고 기존 행을 재활성화합니다.
    /// </summary>
    /// <param name="name">사용자가 입력한 카테고리 이름입니다.</param>
    /// <param name="colorKey">#RRGGBB 형식으로 선택한 색상값입니다.</param>
    /// <returns>새로 추가하거나 재활성화한 Category 객체입니다.</returns>
    /// <exception cref="ArgumentException">이름 또는 색상 형식이 잘못된 경우 발생합니다.</exception>
    /// <exception cref="InvalidOperationException">같은 이름의 활성 카테고리나 시스템 카테고리가 있는 경우 발생합니다.</exception>
    public async Task<Category> AddAsync(string name, string colorKey)
    {
        string normalizedName = NormalizeName(name);
        string normalizedColorKey = NormalizeColorKey(colorKey);
        int userId = _currentUserContext.CurrentUserId;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            Category? existing = await GetByNameForUpdateAsync(
                connection,
                transaction,
                userId,
                normalizedName);

            int categoryId;
            if (existing is not null)
            {
                if (existing.CategoryCode != CategoryCode.Custom)
                {
                    throw new InvalidOperationException(
                        "개인과 업무는 시스템 카테고리이므로 같은 이름으로 추가할 수 없습니다.");
                }

                if (existing.IsActive)
                {
                    throw new InvalidOperationException("같은 이름의 카테고리가 이미 있습니다.");
                }

                const string reactivateSql = @"
UPDATE categories
SET is_active = TRUE,
    color_key = @colorKey
WHERE category_id = @categoryId
  AND user_id = @userId
  AND category_code = 'CUSTOM';";

                await using MySqlCommand reactivateCommand = new(
                    reactivateSql,
                    connection,
                    transaction);
                reactivateCommand.Parameters.Add("@colorKey", MySqlDbType.VarChar).Value =
                    normalizedColorKey;
                reactivateCommand.Parameters.Add("@categoryId", MySqlDbType.Int32).Value =
                    existing.CategoryId;
                reactivateCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;

                await reactivateCommand.ExecuteNonQueryAsync();
                categoryId = existing.CategoryId;
            }
            else
            {
                int sortOrder = await GetNextSortOrderAsync(connection, transaction, userId);

                const string insertSql = @"
INSERT INTO categories
(
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order
)
VALUES
(
    @userId,
    'CUSTOM',
    @name,
    @colorKey,
    TRUE,
    TRUE,
    @sortOrder
);";

                await using MySqlCommand insertCommand = new(insertSql, connection, transaction);
                insertCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                insertCommand.Parameters.Add("@name", MySqlDbType.VarChar).Value = normalizedName;
                insertCommand.Parameters.Add("@colorKey", MySqlDbType.VarChar).Value =
                    normalizedColorKey;
                insertCommand.Parameters.Add("@sortOrder", MySqlDbType.Int32).Value = sortOrder;

                await insertCommand.ExecuteNonQueryAsync();
                categoryId = checked((int)insertCommand.LastInsertedId);
            }

            Category category = await GetByIdAsync(
                connection,
                transaction,
                userId,
                categoryId)
                ?? throw new InvalidOperationException("저장한 카테고리를 다시 조회할 수 없습니다.");

            await transaction.CommitAsync();
            return category;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// 사용자 정의 카테고리를 비활성화합니다.
    /// 카테고리 행과 이를 참조하는 일정은 삭제하지 않습니다.
    /// </summary>
    /// <param name="categoryId">비활성화할 사용자 정의 카테고리 ID입니다.</param>
    /// <returns>비활성화한 경우 true이며, 시스템·없는·이미 비활성인 카테고리는 false입니다.</returns>
    public async Task<bool> DeactivateAsync(int categoryId)
    {
        const string sql = @"
UPDATE categories
SET is_active = FALSE
WHERE category_id = @categoryId
  AND user_id = @userId
  AND category_code = 'CUSTOM'
  AND is_editable = TRUE
  AND is_active = TRUE;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>선택한 카테고리의 화면 색상을 변경합니다.</summary>
    /// <param name="categoryId">색상을 변경할 카테고리 ID입니다.</param>
    /// <param name="colorKey">#3F6FE0처럼 #RRGGBB 형식으로 선택한 색상값입니다.</param>
    /// <returns>수정된 행이 있으면 true, 수정할 행이 없으면 false입니다.</returns>
    public async Task<bool> UpdateColorAsync(int categoryId, string colorKey)
    {
        string normalizedColorKey = NormalizeColorKey(colorKey);

        const string sql = @"
UPDATE categories
SET color_key = @colorKey
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@colorKey", MySqlDbType.VarChar).Value = normalizedColorKey;
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        int affectedRows = await command.ExecuteNonQueryAsync();
        if (affectedRows > 0)
        {
            return true;
        }

        // UseAffectedRows=true에서는 현재 색상과 같은 값을 저장하면 0이 반환됩니다.
        // 실제 카테고리가 없는 경우와 구분하여 같은 색상 선택도 정상 성공으로 처리합니다.
        const string existsSql = @"
SELECT COUNT(*)
FROM categories
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlCommand existsCommand = new(existsSql, connection);
        existsCommand.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        existsCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        object? existsResult = await existsCommand.ExecuteScalarAsync();
        return Convert.ToInt32(existsResult) > 0;
    }

    private static Category ReadCategory(MySqlDataReader reader)
    {
        return new Category
        {
            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            CategoryCode = Enum.Parse<CategoryCode>(
                reader.GetString(reader.GetOrdinal("category_code")),
                ignoreCase: true),
            Name = reader.GetString(reader.GetOrdinal("name")),
            ColorKey = reader.GetString(reader.GetOrdinal("color_key")),
            IsEditable = reader.GetBoolean(reader.GetOrdinal("is_editable")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
            SortOrder = reader.GetInt32(reader.GetOrdinal("sort_order")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    private static async Task<Category?> GetByNameForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        string name)
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE user_id = @userId
  AND name = @name
FOR UPDATE;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        command.Parameters.Add("@name", MySqlDbType.VarChar).Value = name;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadCategory(reader) : null;
    }

    private static async Task<int> GetNextSortOrderAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId)
    {
        const string sql = @"
SELECT COALESCE(MAX(sort_order), 2) + 1
FROM categories
WHERE user_id = @userId;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;

        object? value = await command.ExecuteScalarAsync();
        int nextSortOrder = Convert.ToInt32(value, CultureInfo.InvariantCulture);

        if (nextSortOrder > byte.MaxValue)
        {
            throw new InvalidOperationException(
                "카테고리 정렬 순서가 DB에 저장할 수 있는 최대값 255를 초과했습니다.");
        }

        return nextSortOrder;
    }

    private static async Task<Category?> GetByIdAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        int categoryId)
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadCategory(reader) : null;
    }

    private static string NormalizeName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        string normalizedName = name.Trim();
        if (normalizedName.Length == 0)
        {
            throw new ArgumentException("카테고리 이름을 입력해야 합니다.", nameof(name));
        }

        if (normalizedName.Length > 30)
        {
            throw new ArgumentException("카테고리 이름은 30자 이하여야 합니다.", nameof(name));
        }

        return normalizedName;
    }

    private static string NormalizeColorKey(string colorKey)
    {
        ArgumentNullException.ThrowIfNull(colorKey);

        string normalizedColorKey = colorKey.Trim().ToUpperInvariant();
        if (normalizedColorKey.Length != 7
            || normalizedColorKey[0] != '#'
            || !int.TryParse(
                normalizedColorKey.AsSpan(1),
                NumberStyles.HexNumber,
                CultureInfo.InvariantCulture,
                out _))
        {
            throw new ArgumentException("색상은 #RRGGBB 형식이어야 합니다.", nameof(colorKey));
        }

        return normalizedColorKey;
    }
}
