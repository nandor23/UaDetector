Both UaDetector and UaDetector.Lite create regular expressions on first use, so memory usage grows
from startup until all of them are loaded. If memory usage is a concern, UaDetector.Lite uses less memory
(13 MB at startup, up to about 92 MB) than UaDetector (30 MB at startup, up to about 159 MB)
while maintaining the same functionality at the cost of parsing speed.

### Library Comparison

| Method             | Mean       | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|------------------- |-----------:|---------:|---------:|------:|----------:|------------:|
| UaDetector         |   255.7 us |  4.18 us |  3.91 us |  1.00 |   2.12 KB |        1.00 |
| UaDetector.Lite    | 1,141.6 us | 10.52 us |  8.79 us |  1.00 |   2.12 KB |        1.00 |
| UAParser           |   303.8 us |  2.31 us |  2.05 us |  1.19 |  35.14 KB |       16.60 |
| DeviceDetector.NET | 1,476.7 us | 12.45 us | 11.65 us |  5.78 |  288.8 KB |      136.41 |

### Individual Parser Performance

#### UaDetector

| Method                 | Mean      | Error    | StdDev   | Allocated |
|----------------------- |----------:|---------:|---------:|----------:|
| UaDetector_TryParse    | 238.79 us | 2.366 us | 2.213 us |    2168 B |
| OsParser_TryParse      |  55.24 us | 0.359 us | 0.336 us |     570 B |
| BrowserParser_TryParse |  71.85 us | 0.623 us | 0.583 us |     875 B |
| ClientParser_TryParse  |  46.57 us | 0.281 us | 0.263 us |      99 B |
| BotParser_TryParse     |  23.61 us | 0.215 us | 0.180 us |      51 B |
| BotParser_IsBot        |  24.00 us | 0.297 us | 0.232 us |         - |

#### UaDetector.Lite

| Method                 | Mean       | Error    | StdDev  | Allocated |
|----------------------- |-----------:|---------:|--------:|----------:|
| UaDetector_TryParse    | 1,132.0 us | 10.90 us | 9.10 us |    2168 B |
| OsParser_TryParse      |   517.7 us |  3.08 us | 2.73 us |     570 B |
| BrowserParser_TryParse |   595.5 us |  4.25 us | 3.98 us |     875 B |
| ClientParser_TryParse  |   380.3 us |  3.04 us | 2.85 us |      99 B |
| BotParser_TryParse     |   224.0 us |  2.07 us | 1.94 us |      51 B |
| BotParser_IsBot        |   222.4 us |  2.29 us | 2.03 us |         - |
