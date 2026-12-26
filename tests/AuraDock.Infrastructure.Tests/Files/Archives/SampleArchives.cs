namespace AuraDock.Infrastructure.Tests.Files.Archives;

// Small files made for these tests with 7-Zip, because .NET does not create this format. The password is "secret".
internal static class SampleArchives
{
    // "pasta/nota.txt" with "hello", and "日本 é.txt" with "mundo".
    public const string Plain = "N3q8ryccAASEy3pNfwAAAAAAAAAhAAAAAAAAADiUeP4BAAloZWxsb211bmRvAAAAgTMHrg/Ox1yBCSqu06qFJigV5+7h5KJ205XIjDVKPRR8br/IiFvLQ38KfInXj0DCScFxflm+oGy7ULqK0/OCP/QVColDtkMc+OWPHMWDJeqwNFqiGfufRXhHz0g9vKXzWSa/REr8zp1f06GVqEgAFwYOAQlxAAcLAQABIwMBAQVdABAAAAyAmgoBKldPWgAA";
    public const string Locked = "N3q8ryccAARLYm2uhAAAAAAAAAAhAAAAAAAAAHUggatOOwfcQEjzFgv9LovQHtq7AACBMweuD87ysgwHsMPa919FiphISvdenNkapFINhQfzECtR112PXIbvaq7H8CA/yjgs7LPZN911qQ2o4+ZCY/o2c/gG3r75War3ugueFIckLnvgcRb3HeyxsWTEwzgq8p5miYfxQ6K2hPVc8AQW9PsthAAXBhABCXQABwsBAAEjAwEBBV0AEAAADICOCgF6+hSGAAA=";
    // The names of the files are hidden too.
    public const string LockedWithNames = "N3q8ryccAARwtfrRkAAAAAAAAAA9AAAAAAAAAPH53ECaBCAI5VI/nArrmC0qqLHYdVQoDdDWE7VDEd/OyWQGsTmckfUTZcig5VAYE5U9WJRiODfWxcyJBcXy1tgXL16ZJWTDzkn+RAnCr/4XanDXUY3S0u6DoCneiycVj6vzzlo8zK9p/YT+eKvi3e4LknrD9s7b6taeDiEI2CJCw+hw3WgYSeJ6shvm+bgVaQU8bycXBhABCYCAAAcLAQACJAbxBwESUw9NCbPJIZDKhLTAhBoegNsYIwMBAQVdABAAAAEADHSAjgoB7BcMkgAA";
}
