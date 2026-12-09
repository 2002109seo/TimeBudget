using System.Globalization;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 일정 추가 화면과 카테고리 설정 화면에서 사용하는 카테고리 기능을 담당합니다.
/// SQL은 CategoryRepository가 실행하고 이 클래스는 입력 검사와 호출 순서를 담당합니다.
/// </summary>
public sealed class CategoryService
{
    private readonly CategoryRepository _categoryRepository;

    /// <summary>카테고리 DB 기능을 가진 Repository를 전달받아 보관합니다.</summary>
    public CategoryService(CategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// 일정 추가와 색상 설정 화면에 표시할 사용 중인 카테고리를 가져옵니다.
    /// 구현할 때 CategoryRepository.GetActiveAsync()를 호출하고 빈 목록도 그대로 반환합니다.
    /// </summary>
    /// <returns>화면 표시 순서로 정렬된 활성 Category 목록입니다.</returns>
    public Task<List<Category>> GetActiveAsync()
    {
        return _categoryRepository.GetActiveAsync();
    }

    /// <summary>
    /// 기존 일정이 참조하는 카테고리를 활성 여부와 관계없이 한 건 조회합니다.
    /// 수정 화면에서 사용 중지된 기존 카테고리를 임의로 다른 값으로 바꾸지 않기 위해 사용합니다.
    /// </summary>
    public Task<Category?> GetByIdAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(categoryId),
                "카테고리 ID는 1 이상이어야 합니다.");
        }

        return _categoryRepository.GetByIdAsync(categoryId);
    }

    /// <summary>
    /// 사용자 정의 카테고리를 추가합니다.
    /// 구현할 때 이름을 Trim하고 1~30자인지, 색상이 #RRGGBB 형식인지 검사한 뒤 Repository를 호출합니다.
    /// </summary>
    /// <param name="name">사용자가 입력한 카테고리 이름입니다.</param>
    /// <param name="colorKey">사용자가 선택한 #RRGGBB 형식의 색상입니다.</param>
    /// <returns>새로 추가되거나 다시 활성화된 Category 객체입니다.</returns>
    public Task<Category> AddAsync(string name, string colorKey)
    {
        string normalizedName = NormalizeName(name);
        string normalizedColorKey = NormalizeColorKey(colorKey);

        return _categoryRepository.AddAsync(normalizedName, normalizedColorKey);
    }

    /// <summary>
    /// 사용자 정의 카테고리를 실제 삭제하지 않고 사용 중지 상태로 바꿉니다.
    /// 구현할 때 CategoryRepository.DeactivateAsync()를 호출합니다.
    /// </summary>
    /// <param name="categoryId">사용 중지할 categories.category_id입니다.</param>
    /// <returns>변경된 카테고리가 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> DeactivateAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(categoryId),
                "카테고리 ID는 1 이상이어야 합니다.");
        }

        return _categoryRepository.DeactivateAsync(categoryId);
    }

    /// <summary>
    /// 카테고리 표시 색상을 변경합니다.
    /// 구현할 때 ID와 색상 형식을 검사한 뒤 CategoryRepository.UpdateColorAsync()를 호출합니다.
    /// </summary>
    /// <param name="categoryId">색상을 변경할 categories.category_id입니다.</param>
    /// <param name="colorKey">새 #RRGGBB 형식의 색상입니다.</param>
    /// <returns>변경된 카테고리가 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> ChangeColorAsync(int categoryId, string colorKey)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(categoryId),
                "카테고리 ID는 1 이상이어야 합니다.");
        }

        string normalizedColorKey = NormalizeColorKey(colorKey);
        return _categoryRepository.UpdateColorAsync(categoryId, normalizedColorKey);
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
        bool isHexColor = normalizedColorKey.Length == 7
            && normalizedColorKey[0] == '#'
            && int.TryParse(
                normalizedColorKey.AsSpan(1),
                NumberStyles.HexNumber,
                CultureInfo.InvariantCulture,
                out _);

        if (!isHexColor)
        {
            throw new ArgumentException(
                "색상은 #RRGGBB 형식이어야 합니다.",
                nameof(colorKey));
        }

        return normalizedColorKey;
    }
}
