# `MathAbs`

Part of `MathEngine.Core` (`v0.1.0`). Implemented as a stateless `static` class providing magnitude and sign primitives.

## Methods

### `Abs`
* **Purpose:** Returns the non-negative magnitude of a numeric value.
* **Behavior:** Pure function; does not mutate inputs and handles positive, negative, and zero values consistently.

### `Sign`
* **Purpose:** Indicates the sign direction of a numeric value (`-1`, `0`, or `1` according to sign rules).
* **Behavior:** Pure function returning a clean indicator of whether the input is negative, zero, or positive.