namespace ExampleRental.Extras;

public static class Extensions
{
    public static T DefaultIfNull<T>(this T? value, T defaultValue)
    {
        return value ?? defaultValue;
    }

    public static bool IsNull(this object? value)
    {
        return value == null;
    }
    
    public static bool IsNotNull(this object? value)
    {
        return value != null;
    }
}

/*

Draw a diagram for how the Interchangable will work, and how we will deal with half way down vs all the way down tests.
Need an Interchangable and setup method for each thing, so we can set it as a Mock or a real thing and the setup puts it into DI for us.

Can I create a Roslyn generator where I point it at a service/class and it creates a set of Interchangables for it, including default Fake behaviour and storing of values in InMemoryConcurrentCollections

Is there a way to mock out the DbContext? Maybe an InMemeoryDbContext? 
Using sqlite as unit tests are slower than InMemory, and sqlite doesn't support concurrent test runs

Crazy idea Mock out an ISqlConnection with .GetValue etc

I wonder if it's feasible to create a linq library which lets you do things like ReturnObject.Property.ShouldBe(true) and in the implementation it actually uses Fake.WasCalled(m => m.name == "" && m.argument.matchaes())?

Create a class which extends TestContext which can then have factories/lazy of the test.

Anamorphism is where the viewing angle changes what you see, so I think I might call this test pattern anamorphism test pattern 

*/