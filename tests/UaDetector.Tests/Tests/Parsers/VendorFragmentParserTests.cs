using Shouldly;
using UaDetector.Parsers;
using UaDetector.Tests.Fixtures.Models;
using UaDetector.Tests.Helpers;

namespace UaDetector.Tests.Tests.Parsers;

public class VendorFragmentParserTests
{
    [Test]
    public async Task TryParseBrand_WithFixtureData_ShouldReturnExpectedBrand()
    {
        var fixturePath = Path.Combine("Fixtures", "Resources", "vendor_fragments.json");
        var fixtures = await FixtureLoader.LoadAsync<VendorFragmentFixture>(fixturePath);

        FixtureAssert.ForEach(fixturePath, fixtures, fixture =>
        {
            VendorFragmentParser.TryParseBrand(fixture.UserAgent, out var result).ShouldBeTrue();

            result.ShouldNotBeNull();
            result.ShouldBe(fixture.Vendor);
        });
    }

    [Test]
    [Arguments("Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; MASMXYZ; rv:11.0) like Gecko")]
    [Arguments("Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; LEN2000; rv:11.0) like Gecko")]
    public void TryParseBrand_WhenFragmentIsPartOfLongerWord_ShouldReturnFalse(string userAgent)
    {
        VendorFragmentParser.TryParseBrand(userAgent, out var result).ShouldBeFalse();

        result.ShouldBeNull();
    }
}
