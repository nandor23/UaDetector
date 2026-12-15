Both UaDetector and UaDetector.Lite create regular expressions on first use, so memory usage grows
from startup until all of them are loaded. If memory usage is a concern, UaDetector.Lite uses less memory
(13 MB at startup, up to about 92 MB) than UaDetector (30 MB at startup, up to about 159 MB)
while maintaining the same functionality at the cost of parsing speed.

!!! note
    UAParser is faster because it matches against a smaller set of regular expressions. UaDetector
    uses the larger [Matomo Device Detector](https://github.com/matomo-org/device-detector) ruleset,
    trading some speed for broader and more precise detection.

    Detection rules: [Device Detector](https://github.com/matomo-org/device-detector/tree/master/regexes) (used by UaDetector) · [uap-core](https://github.com/ua-parser/uap-core/blob/master/regexes.yaml) (used by UAParser)

### Library Comparison

| Method             | Mean       | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|------------------- |-----------:|---------:|---------:|------:|----------:|------------:|
| UAParser           |   309.5 us |  6.13 us |  7.53 us |  0.80 |  36.08 KB |       18.25 |
| UaDetector         |   385.1 us |  5.21 us |  5.58 us |  1.00 |   1.98 KB |        1.00 |
| UaDetector.Lite    | 1,181.7 us | 14.54 us | 12.89 us |  3.07 |   1.98 KB |        1.00 |
| DeviceDetector.NET | 1,649.5 us | 17.71 us | 15.70 us |  4.28 | 352.94 KB |      178.48 |

### Individual Parser Performance

#### UaDetector

| Method                 | Mean      | Error    | StdDev   | Allocated |
|----------------------- |----------:|---------:|---------:|----------:|
| UaDetector_TryParse    | 378.69 us | 7.202 us | 9.108 us |    2027 B |
| OsParser_TryParse      |  58.44 us | 0.613 us | 0.543 us |     619 B |
| BrowserParser_TryParse |  78.51 us | 1.300 us | 1.216 us |    1178 B |
| ClientParser_TryParse  |  49.36 us | 0.293 us | 0.274 us |     451 B |
| BotParser_TryParse     |  22.67 us | 0.128 us | 0.114 us |      47 B |
| BotParser_IsBot        |  22.41 us | 0.290 us | 0.243 us |         - |

#### UaDetector.Lite

| Method                 | Mean       | Error    | StdDev   | Allocated |
|----------------------- |-----------:|---------:|---------:|----------:|
| UaDetector_TryParse    | 1,191.1 us | 21.46 us | 19.02 us |    2029 B |
| OsParser_TryParse      |   464.5 us |  4.47 us |  4.18 us |     619 B |
| BrowserParser_TryParse |   522.6 us |  9.75 us |  9.12 us |    1177 B |
| ClientParser_TryParse  |   363.6 us |  4.62 us |  4.32 us |     451 B |
| BotParser_TryParse     |   210.6 us |  2.03 us |  1.89 us |      46 B |
| BotParser_IsBot        |   213.9 us |  2.28 us |  2.13 us |         - |
