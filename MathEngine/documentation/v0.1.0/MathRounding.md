# `MathRounding`

Part of `MathEngine.Core` (`v0.1.0`). Implemented as a stateless `static` class for converting real numbers to whole-number values.

## Methods

### `Floor`
* **Purpose:** Rounds a value down toward negative infinity to the nearest whole number.
* **Behavior:** Pure function preserving type consistency across the rounding suite.

### `Ceiling`
* **Purpose:** Rounds a value up toward positive infinity to the nearest whole number.
* **Behavior:** Pure function preserving type consistency across the rounding suite.

### `Truncate`
* **Purpose:** Drops the fractional portion and keeps the integer part toward zero.
* **Behavior:** Pure function separating the whole part cleanly without adjusting for direction.

### `Round`
* **Purpose:** Rounds a value to the nearest whole number across positive and negative inputs.
* **Behavior:** Pure function evaluating integer part and fractional distance with explicit handling for negative values and half-way cases.