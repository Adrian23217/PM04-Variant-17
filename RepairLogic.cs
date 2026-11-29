
namespace Shop;
public static class RepairLogic
{
    public static TUser? Authenticate<TUser>(IEnumerable<TUser> users, string login)
        where TUser : class, IRegisteredUser
    {
        // D1: проверка зарегистрированного логина.
        if (string.IsNullOrWhiteSpace(login))
            return null;

        return users.FirstOrDefault(u => u.Login == login.Trim());
    }

    public static void Back<TLine>(ICollection<TLine> draft)
    {
        // D2: сохранение неподтвержденной заявки при возврате.
    }

    public static List<TItem> Catalog<TItem>(IEnumerable<TItem> items, string query,
        string category, bool descending) where TItem : ICatalogItem
    {
        // D3: совместная фильтрация и числовая сортировка.
        query = query.Trim();

        var filtered = items.Where(p =>
            (category == "Все категории" || p.Category == category) &&
            (p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             p.Description.Contains(query, StringComparison.OrdinalIgnoreCase)));

        return descending
            ? filtered.OrderByDescending(p => p.DiscountPrice).ThenBy(p => p.Id).ToList()
            : filtered.OrderBy(p => p.DiscountPrice).ThenBy(p => p.Id).ToList();
    }
}
