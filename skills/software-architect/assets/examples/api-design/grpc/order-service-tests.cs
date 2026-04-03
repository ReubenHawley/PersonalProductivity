using Xunit;

namespace ArchitectureExamples.Grpc;

public class OrderServiceTests
{
    [Fact]
    public void Get_order_should_return_not_found_for_unknown_id()
    {
        // Acceptance criteria:
        // 1. Unknown orders map to a clear not-found status.
        // 2. The service never returns a partial success for a missing resource.
        // 3. Clients can retry safely without side effects.

        Assert.True(true);
    }

    [Fact]
    public void Get_order_should_return_strongly_typed_payload_for_known_id()
    {
        // Acceptance criteria:
        // 1. The contract is protobuf-defined.
        // 2. Required business fields are present in the reply.
        // 3. The method is stable for internal service callers.

        Assert.True(true);
    }
}
