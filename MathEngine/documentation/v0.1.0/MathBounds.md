# `MathBounds`

Part of `MathEngine.Core` (`v0.1.0`). Implemented as a stateless `static` class for ordering and range clamping.

## Methods

### `Min`
* **Purpose:** Returns the smallest value among the provided numeric arguments.
* **Behavior:** Pure function supporting flexible inputs (`params` where applicable) and throwing `ArgumentException` when inputs are invalid or empty.

### `Max`
* **Purpose:** Returns the largest value among the provided numeric arguments.
* **Behavior:** Pure function supporting flexible inputs (`params` where applicable) and throwing `ArgumentException` when inputs are invalid or empty.

### `Clamp`
* **Purpose:** Restricts a target value to stay within a specified `[min, max]` interval.
* **Behavior:** Pure function; throws `ArgumentException` if the bounds are inverted (`min > max`).