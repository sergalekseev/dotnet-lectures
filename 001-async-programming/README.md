## Overview

This repository contains a practical assignment for university students learning .NET C# programming. This is designed for beginners who have just learned the basic C# language knowledge. 

## Assignment Instructions: What Needs to be Done

Your task is to transform this synchronous code into a fully asynchronous version using Task and async/await. Add features for progress reporting, cancellation, and error handling. Time: 60-90 minutes.

## Steps:

  - Transform to Asynchronous (20-25 min):
  - Add Progress Reporting and Responsiveness (20-25 min):
  - (Optional) Add Cancellation and Error Handling (15-20 min):
  - (Advanced) Enhance per-file progress: Use httpClient.GetAsync with stream reading to report downloaded bytes incrementally (get Content-Length from headers).


## Testing and Report:

Run the sync version first—note the blocking and total time.
Test async: Verify parallel downloads (time ≈ slowest file), progress updates, cancellation (press key mid-download), and error handling (e.g., change a URL to invalid).
In code comments, note observations: e.g., "Async time: 2.5 sec vs Sync: 10 sec; main thread responsive during downloads."

Submit your final Program.cs and a brief report (in comments or separate file) on what you learned.