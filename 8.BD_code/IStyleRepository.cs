namespace DanceSchoolCrud;

/// <summary>Операции с танцевальными направлениями.</summary>
public interface IStyleRepository
{
    int Create(DanceStyle style);
    DanceStyle Read(int id);
    void Update(DanceStyle style);
    void Delete(int id);
}
