# Build execution

The build execution layer is split between Application orchestration and Infrastructure process execution.

## Execution flow

1. A build request receives a unique ID and reports the Queued state.
2. The Application service normalizes the build directory and acquires an in-process lock for that directory.
3. CMake configure runs first. A non-zero exit code ends the request as Failed.
4. Only after successful configure does the service report Building and invoke the CMake build command.
5. The final report contains the selected source/build paths, generator, build type, timestamps, phase exit codes, status, message, and captured output lines.

Builds targeting different build directories may run concurrently. Requests targeting the same normalized directory are serialized within the current Studio process. This is not a cross-process lock.

## Process behavior

- Executables are launched directly with ProcessStartInfo.UseShellExecute = false and ArgumentList.
- Standard output and standard error are drained concurrently, line by line.
- Each output record identifies its phase, stream, and timestamp.
- There is no arbitrary build-duration timeout. Large builds can legitimately take a long time.
- Cancellation attempts to terminate the process tree. Confirmation and output-drain waits are bounded to avoid waiting forever if the operating system cannot terminate a process.
- The process inherits the Studio process environment. No command shell is used to activate toolchains.

## Current limitations

- Reports are returned in memory. Persistent JSON report storage is not implemented yet.
- The directory lock protects only concurrent requests inside one Studio process.
- Visual Studio generator builds that require MSVC must run with a Visual Studio Developer environment already configured. This implementation does not yet locate Visual Studio or invoke VsDevCmd/Launch-VsDevShell automatically.
- The engine executes host CMake builds only. A successful host build does not prove that a console SDK, target runtime, deployment path, or release authorization is available.
- UI integration and build history are separate follow-up work. The current service is registered in dependency injection but is not yet exposed in the window.
