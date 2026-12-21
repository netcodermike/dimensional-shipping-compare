# Dimensional Shipping Compare

Compare the billable weight and estimated costs of packing the same order in different boxes.

![Sample run from Dimensional Shipping Compare](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Use cm and kg. Billable weight rounds up to the chosen step after taking the larger of actual and dimensional weight. Enter your own pricing and divisor.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

## Report field `potentialSavings`

Difference between the highest and lowest rounded shipping estimates, zero for fewer than two boxes.

Each JSON object must use unique field names, including nested records.
