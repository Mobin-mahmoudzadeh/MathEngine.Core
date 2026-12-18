# `MathConstants`

Part of `MathEngine.Core` (`v0.1.0`). Implemented as a stateless `static` class providing core numerical constants and small tolerance values used in numerical stability checks.

## Overview
* **Role:** Holds shared mathematical and floating-point reference constants without mutable state.
* **Design:** Pure, deterministic constants with clear XML documentation.

## Key Constants
* **Floating-point tolerance (`Epsilon` / small threshold):** Used to compare floating-point values safely where exact equality can suffer from representation drift.