# OrderService Test Suite

This directory contains comprehensive unit tests for the OrderService class, following best practices for test-driven development and ensuring code quality.

## Test Structure

### TestBase.cs
Base test fixture providing common setup and utilities:
- Repository mocking with NSubstitute
- Service instantiation
- Test data generation helpers
- Common assertion methods

### OrderServiceTests.cs
Comprehensive test suite covering all OrderService functionality:

#### Order Creation Tests
- **Successful creation**: Valid data creates order with correct properties
- **Total calculation**: Multiple items are summed correctly
- **Item creation**: Order items are created with proper relationships

#### Validation Tests
- **Customer name validation**: Empty, null, and whitespace-only names
- **Customer email validation**: Empty, null, and invalid format emails
- **Items validation**: Empty and null item collections

#### Order Retrieval Tests
- **Single order retrieval**: Valid and invalid order IDs
- **All orders retrieval**: Multiple orders and empty collections
- **Item mapping**: Order items are correctly mapped to response objects

#### Order Update Tests
- **Status updates**: Valid and invalid order ID scenarios
- **Status transitions**: Different order status values

#### Edge Cases
- **Single item orders**: Orders with only one item
- **Large quantities**: Bulk orders with high quantities
- **Zero prices**: Items with zero unit prices

### OrderServiceScenarioTests.cs
Specific business scenario tests:

#### Scenario 1: Successful Order Creation
- Complete order creation flow with valid data
- Order retrieval and data verification
- Business rule application

#### Scenario 2: Insufficient Stock
- Stock validation failures
- Partial stock availability
- Pre-order stock checking

#### Scenario 3: Invalid User ID/Customer Information
- Invalid email formats
- Non-existent customers
- Blocked/suspended customers
- Customer validation edge cases

#### Integration Scenarios
- Multiple validation rules working together
- Complete order lifecycle management

### TestDataFactory.cs
Test data generation utilities:
- Consistent test data creation
- Pre-built scenarios for common test cases
- Helper methods for calculations and validations

## Running Tests

### Prerequisites
- .NET 8.0 SDK
- xUnit test runner

### Running All Tests
```bash
dotnet test Tests/OrderServiceTests/OrderServiceTests.csproj
```

### Running Specific Test Categories
```bash
# Run only high priority tests
dotnet test Tests/OrderServiceTests/OrderServiceTests.csproj --filter "Priority=High"

# Run only validation tests
dotnet test Tests/OrderServiceTests/OrderServiceTests.csproj --filter "Category=Validation"

# Run specific scenario tests
dotnet test Tests/OrderServiceTests/OrderServiceTests.csproj --filter "Scenario=Successful Order Creation"
```

### Running with Coverage
```bash
dotnet test Tests/OrderServiceTests/OrderServiceTests.csproj --collect:"XPlat Code Coverage"
```

## Test Categories and Priorities

### Critical Priority
- Successful order creation with valid data
- Core validation rules (name, email, items)
- Order retrieval functionality

### High Priority
- Invalid data handling
- Edge cases and error scenarios
- Business rule validation

### Medium Priority
- Order status management
- Multiple item handling
- Integration scenarios

### Low Priority
- Performance edge cases
- Complex validation scenarios
- Detailed assertion verification

## Test Naming Conventions

### Unit Tests
- `[Fact]` for tests without parameters
- `[Theory]` with `[InlineData]` for parameterized tests
- Descriptive test names following `MethodName_StateUnderTest_ExpectedBehavior` pattern

### Scenario Tests
- `[Trait("Scenario", "Scenario Name")]` for scenario categorization
- `[Trait("Priority", "Priority Level")]` for test prioritization
- Detailed test descriptions in comments

## Mocking Strategy

### NSubstitute Usage
- Repository interfaces are mocked using `Substitute.For<IOrderRepository>()`
- Async methods use `Returns()` and `When().Do()` for setup
- Received calls are verified using `Received()` assertions

### Test Data
- Consistent test data using `TestDataFactory`
- Realistic business scenarios
- Edge case data for comprehensive coverage

## Code Coverage Goals

### Target Coverage
- **Minimum**: 80% line coverage
- **Target**: 90% line coverage
- **Branch Coverage**: 85% for complex logic paths

### Coverage Areas
- All public methods in OrderService
- All validation logic paths
- Error handling and exception scenarios
- Business rule enforcement

## Best Practices

### Test Isolation
- Each test is independent and can run in any order
- Repository mocks are reset between tests
- No shared state between test methods

### Assertion Clarity
- Clear, descriptive assertion messages
- Specific assertions for each expected behavior
- Use of `Assert` methods with appropriate error messages

### Test Data Management
- Consistent test data using factory methods
- Minimal test data for focused tests
- Realistic data for integration scenarios

## Troubleshooting

### Common Issues
1. **NSubstitute exceptions**: Ensure proper mock setup and call verification
2. **Async test failures**: Use `await` consistently and proper async test patterns
3. **Test isolation**: Reset mocks and avoid shared state between tests

### Performance
- Tests should complete in under 5 seconds
- Avoid database or external service dependencies
- Use in-memory mocks for all dependencies

## Contributing

### Adding New Tests
1. Follow existing naming conventions
2. Use appropriate test categories and priorities
3. Add corresponding test data to TestDataFactory
4. Ensure test isolation and proper cleanup

### Test Maintenance
- Update tests when business logic changes
- Maintain test data consistency
- Review test performance and optimize as needed