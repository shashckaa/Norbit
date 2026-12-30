using Microsoft.EntityFrameworkCore;

namespace DanceSchoolCrud;

/// <summary>Доступ к данным через Entity Framework Core.</summary>
public sealed class EfRepository : IStyleRepository
{
    private readonly DanceSchoolContext _context;

    public EfRepository(DanceSchoolContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public int Create(DanceStyle style)
    {
        _context.Styles.Add(style);
        _context.SaveChanges();
        return style.Id;
    }

    /// <inheritdoc />
    public DanceStyle Read(int id)
    {
        return _context.Styles.AsNoTracking()
            .SingleOrDefault(style => style.Id == id)
            ?? throw new InvalidOperationException(
                "Направление не найдено.");
    }

    /// <inheritdoc />
    public void Update(DanceStyle style)
    {
        var entity = Find(style.Id);
        entity.Name = style.Name;
        entity.Price = style.Price;
        entity.IsActive = style.IsActive;
        _context.SaveChanges();
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        _context.Styles.Remove(Find(id));
        _context.SaveChanges();
    }

    private DanceStyle Find(int id)
    {
        return _context.Styles.Find(id)
            ?? throw new InvalidOperationException(
                "Направление не найдено.");
    }
}
