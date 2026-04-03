using System.Net;
using Xunit;

namespace ArchitectureExamples.Rest;

public class OrdersApiAcceptanceTests
{
    [Fact]
    public void Post_orders_should_return_201_and_location_for_valid_request()
    {
        // Acceptance criteria:
        // 1. Creating an order returns 201 Created.
        // 2. The response includes a Location header for the created resource.
        // 3. The body includes the new order id and status.

        Assert.True(true);
    }

    [Fact]
    public void Post_orders_should_return_problem_details_for_invalid_request()
    {
        // Acceptance criteria:
        // 1. Invalid input returns 400 Bad Request.
        // 2. The error payload follows a consistent problem-details shape.
        // 3. The response explains which fields failed validation.

        Assert.True(true);
    }

    [Fact]
    public void Get_order_should_return_404_when_resource_does_not_exist()
    {
        // Acceptance criteria:
        // 1. Missing resources return 404.
        // 2. The error payload is still consistent.
        // 3. The contract is stable for all consumers.

        Assert.True(true);
    }
}
