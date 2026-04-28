# Prototype Design Pattern — C#

A simple demonstration of the Prototype pattern using Shallow Copy and Deep Copy.

---

## What is Prototype?

A design pattern that lets you **clone an existing object** instead of creating a new one from scratch.

---

## Shallow Copy vs Deep Copy

| | Shallow Copy | Deep Copy |
|---|---|---|
| Primitive fields (string, int) | Copied | Copied |
| Reference fields (Address) | **Shared** — same object | **New** — independent object |
| Changing original affects copy? | ✔ Yes | ✘ No |

---

## Project Files

| File | Description |
|---|---|
| `Program.cs` | Entry point — runs the demo |
| `Person.cs` | Has `ShallowCopy()` and `DeepCopy()` methods |
| `Address.cs` | Simple class with a City property |

---

## How it Works

```csharp
// Shallow Copy — Address is shared
Person shallow = original.ShallowCopy();

// Deep Copy — Address is a brand new object
Person deep = original.DeepCopy();
```

---

## Output

```
Original: Alice, New York
Shallow:  Alice, New York

After change:
Original: Bob, Los Angeles
Shallow:  Bob, Los Angeles  <- changed (shared reference)

Deep Copy:
Original: Diana, Paris
Deep:     Charlie, Cairo  <- NOT changed
```

---

## Technologies

- C# / .NET 8
- Console Application
