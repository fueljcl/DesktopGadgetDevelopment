# DesktopGadget 2.7 preview for creators — network metrics and programme listings

[日本語](../ja/preview-2.7.md) · [Creator Kit 2.1.0 reference](reference.md) · [Contents](../../README.md)

**As of December 15, 2026, version 2.7 is in development.** DesktopGadget 2.7, Sensor Pack 2.7.0 and Creator Kit 2.7 are unavailable. This preview describes proposed changes since DesktopGadget 2.6.1. Field names and behavior may change.

## What this means for your add-on

The published Creator Kit is 2.1.0. The current design keeps the version 1 add-on formats and the C# entry point `public static string Run(string input)`. We expect no changes to existing add-ons for these features. Compatibility with the final 2.7 release has yet to be verified.

The six fields below are display choices for the app's meters and graphs. Putting a field name in your JSON does not give your add-on access to the app's measurements. Plug-in permissions stay the same. File and HTTPS resources still require [a resource declaration and user approval](reference.md).

## Built-in network metrics

| Measurement | Field under the built-in source `windows.system` | Native unit |
|---|---|---|
| Receive rate | `network.receive` | B/s |
| Send rate | `network.send` | B/s |
| Combined rate | `network.total` | B/s |
| Receive utilization | `network.receive-used` | % |
| Send utilization | `network.send-used` | % |
| Network utilization | `network.used` | % |

The app aggregates adapters that Windows reports as connected physical devices. It excludes loopback and tunnel interfaces. The `network.0.*` fields under `hardware.local` represent the same measurements. Adding both sources would double-count traffic.

- **Rates** use the sum of the byte counter changes in each direction divided by the actual elapsed seconds. The combined rate adds both directions. The default display unit is Mbit/s. One Mbit/s equals 125,000 B/s. You can also select B/s, KiB/s or MiB/s.
- **Utilization** divides each direction's transfer rate in bits per second by the sum of link speeds in that direction. The result is capped at 100%. The overall value is the higher of the two percentages. These measurements do not establish your internet plan limit or test internet performance.

For example, take a 1,000 Mbit/s receive link and a 200 Mbit/s send link. Receiving at 200 Mbit/s and sending at 100 Mbit/s gives a combined rate of **300 Mbit/s**. Receive utilization is 20% and send utilization is 50%, so overall utilization is **50%**.

### Missing readings and zero values

Sampling needs a new baseline on startup, after monitoring resumes, when the adapter set changes or after a gap of more than 10 seconds. A counter reset makes that direction's rate unavailable for the interval. If any adapter's link speed is unknown or changes, utilization for that direction and the overall percentage are unavailable. Rates can still be displayed wherever byte counter changes are available.

In your own Provider, distinguish measured zero traffic from unknown utilization. The following synthetic display test uses the same version 1 format as the [Provider and Renderer sample](../../samples/provider-renderer/README.md).

```json
{
  "Schema": 1,
  "Values": [
    { "Field": "demo.rate", "Label": "Receive rate", "Value": 0, "Unit": "B/s", "Quality": "Valid", "Reason": null },
    { "Field": "demo.usage", "Label": "Receive utilization", "Value": null, "Unit": "%", "Quality": "Unavailable", "Reason": "Link speed unknown" }
  ]
}
```

## Saved radio and TV listings

For a dated board, use a CSV like this example with fictional stations and programmes.

```csv
service_date,start_time,end_time,channel,title
2026-12-14,23:00,24:00,Sky TV,City Lights
2026-12-14,23:00,25:00,Star Radio,Stargazing
2026-12-14,25:00,25:30,Star Radio,Music at Night
```

Choose `service_date` for the broadcast date, `start_time` and `end_time` for the times, and include `channel` and `title` among the displayed fields. With a 05:00 cutoff, a programme starting at 01:00 on December 15 belongs to December 14 at 25:00. Recurring schedules can use weekdays in place of specific dates.

**View programme guide** shows stations across the top and times down the left. It outlines current broadcasts and places overlapping programmes side by side within the same station. It uses saved data without opening a website or requesting new data. The Import and Export actions on calendars and agendas handle schedule files. They use a different format from the programme CSV.

## Data handling and Sensor Pack

Network monitoring reads local Windows counters while a relevant gadget is enabled. It generates no measurement traffic. It does not read packet contents, IP addresses, MAC addresses or adapter names. Numeric interface identifiers used to match successive samples stay in memory only.

Network monitoring requires neither Sensor Pack nor administrator privileges. The optional Sensor Pack provides CPU and GPU temperatures and SMART data for supported drives. The 2.7.0 design separates drive polling from temperature updates to reduce delays when drives respond slowly. Installing or updating the sensor service requires Windows administrator privileges.
