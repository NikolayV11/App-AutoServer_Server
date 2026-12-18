using Domain.Models;

namespace Domain.Tests.Models;

public class GuidChekEmptyTest
{
    [Fact]
    public void Test_Guid_IntoEmpty()
    {
        Action result = () => GuidCheckEmpty.CheckEmpty(Guid.Empty);

        Assert.Throws<ArgumentNullException>(result);
    }
}
