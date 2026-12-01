# MathEngine Core

`MathEngine.Core` is a professional, high-performance, zero-dependency C# mathematical kernel designed as a scalable foundation for scientific computing. 

Rather than relying on high-level wrapper functions, this library is built from the ground up using a **bottom-up architectural approach**, prioritizing fundamental math primitives, robust numerical stability, and clean modular boundaries.

---

## 🏗️ Architectural Vision

The ecosystem follows a **Core-and-Satellites Architecture**:
1. **The Kernel (`MathEngine.Core`)**: Manages absolute minimum primitives, bounds, basic set theory, and elementary number theory. It remains strictly zero-dependency and stateless.
2. **Satellite Libraries (Future Extensions)**: Advanced domains (such as linear algebra, advanced number theory, and analytical functions like logarithms and powers) will be built as dedicated companion libraries depending on this core kernel.

---

## 🗺️ Development Roadmap (v0.x Core Series)

| Version | Module / Focus | Description | Status |
| :--- | :--- | :--- | :--- |
| **v0.1.0** | Primitives & Bounds | Basic utilities (`Abs`, `Sign`, `Min`, `Max`, `Clamp`, `Floor`, `Ceiling`, and `Epsilon`). | 🚧 **In Progress** |
| **v0.2.0** | Basic Set Operations | Finite set theory operations (Membership, Union, Intersection, Difference). | ⏳ Planned |
| **v0.3.0** | Elementary Number Theory | Divisibility, Euclidean Algorithm (`GCD`), `LCM`, and `Factorial`. | ⏳ Planned |
| **v0.4.0** | Integer Power & Safety | Integer exponentiation and strict boundary safety checks. | ⏳ Planned |
| **v0.5.0** | Performance & AOT Prep | Memory optimizations with `Span<T>` and Native AOT readiness. | ⏳ Planned |


## License

This project is licensed under the MIT License - free for personal and commercial use.
