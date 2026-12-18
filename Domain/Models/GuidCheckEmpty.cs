namespace Domain.Models;

public static class GuidCheckEmpty
{
    public static Guid CheckEmpty(Guid id)
    {
        if(id == Guid.Empty)
            throw new ArgumentNullException("Id Не может быть пустым");

        return id;
    }
}
