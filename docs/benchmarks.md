Both UaDetector and UaDetector.Lite load regular expressions into memory for parsing.
If memory usage is a concern, UaDetector.Lite uses **6.4× less memory** (31.00 MB vs 197.64 MB)
than UaDetector while maintaining the same functionality at the cost of parsing speed.

!!! note
    UAParser is faster because it matches against a smaller set of regular expressions. UaDetector
    uses the larger [Matomo Device Detector](https://github.com/matomo-org/device-detector) ruleset,
    trading some speed for broader and more precise detection.

    Detection rules: [Device Detector](https://github.com/matomo-org/device-detector/tree/master/regexes) (used by UaDetector) · [uap-core](https://github.com/ua-parser/uap-core/blob/master/regexes.yaml) (used by UAParser)

### Library Comparison

| Method             | Mean       | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|------------------- |-----------:|---------:|---------:|------:|----------:|------------:|
| UAParser           |   354.0 us |  1.89 us |  1.67 us |  0.41 |  36.08 KB |       18.25 |
| UaDetector         |   863.0 us |  6.96 us |  6.17 us |  1.00 |   1.98 KB |        1.00 |
| UaDetector.Lite    | 2,564.9 us | 31.21 us | 27.67 us |  2.97 |   1.98 KB |        1.00 |
| DeviceDetector.NET | 2,047.5 us | 23.50 us | 20.83 us |  2.37 | 352.94 KB |      178.48 |

### Individual Parser Performance

#### UaDetector

| Method                 | Mean      | Error    | StdDev   | Allocated |
|----------------------- |----------:|---------:|---------:|----------:|
| UaDetector_TryParse    | 857.61 us | 3.929 us | 3.281 us |    2024 B |
| OsParser_TryParse      | 106.90 us | 0.534 us | 0.446 us |     619 B |
| BrowserParser_TryParse | 198.56 us | 1.475 us | 1.380 us |    1177 B |
| ClientParser_TryParse  | 117.19 us | 0.555 us | 0.520 us |     451 B |
| BotParser_TryParse     |  47.91 us | 0.248 us | 0.207 us |      47 B |
| BotParser_IsBot        |  46.72 us | 0.195 us | 0.182 us |         - |

#### UaDetector.Lite

| Method                 | Mean       | Error    | StdDev   | Allocated |
|----------------------- |-----------:|---------:|---------:|----------:|
| UaDetector_TryParse    | 2,520.4 us | 32.04 us | 29.97 us |    2027 B |
| OsParser_TryParse      |   686.4 us |  4.11 us |  3.64 us |     619 B |
| BrowserParser_TryParse |   876.3 us |  8.90 us |  8.32 us |    1179 B |
| ClientParser_TryParse  |   496.7 us |  4.06 us |  3.39 us |     450 B |
| BotParser_TryParse     |   289.1 us |  0.70 us |  0.58 us |      47 B |
| BotParser_IsBot        |   260.0 us |  2.17 us |  1.93 us |         - |
