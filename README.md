# C# Algorithms & OOP Practice

My C# coursework and practice code from the first year of Computer Engineering at **Balıkesir University** (2025–2026):
loops, arrays and matrices, methods and recursion, then object-oriented programming (classes, properties, constructors, operator overloading, indexers, structs).

Bilgisayar Mühendisliği 1. sınıfta yazdığım C# ödevleri, ders içi alıştırmalar ve küçük konsol projeleri.

> Code comments and identifiers are in Turkish.

## Highlights

| Project | Topic | Folder |
|---|---|---|
| Chess board indexer | Custom indexer `this[char, int]`, 2D arrays | [Odev4_SatrancIndeksleyici](02-programlama-2/odevler/Odev4_SatrancIndeksleyici) |
| Caesar cipher | Operator overloading (`+` / `-` to encrypt and decrypt) | [Odev3_SezarSifreleme](02-programlama-2/odevler/Odev3_SezarSifreleme) |
| Library system | Classes, constructor overloading, properties with private setters | [Odev2_KutuphaneSistemi](02-programlama-2/odevler/Odev2_KutuphaneSistemi) |
| Brute-force password finder | Nested loops over printable ASCII | [Odev2_SifreKirici](01-programlama-1/odevler/Odev2_SifreKirici) |
| Genetic sequence simulation | Char arrays, randomness | [Odev3_GenetikDizilim](01-programlama-1/odevler/Odev3_GenetikDizilim) |
| Word search | 2D char matrix, search in rows and columns | [Odev4_KelimeAvi](01-programlama-1/odevler/Odev4_KelimeAvi) |
| Minesweeper / Pac-Man (console) | 2D arrays, game loop | [mini-projeler](01-programlama-1/mini-projeler) |

## Structure

```
01-programlama-1/          Programming I (Fall 2025)
  odevler/                 homework, each a runnable .NET project
  mini-projeler/           small console games and tools
  ders-notlari/            in-class exercises (snippets, not single compilable files)
  python/                  one Python exercise
02-programlama-2/          Programming II (Spring 2026), OOP
  odevler/                 homework, each a runnable .NET project
  mini-projeler/           encapsulation and enum examples
  haftalik/                weekly lecture and lab projects (.NET Framework 4.7.2, Visual Studio)
  ders-notlari/            in-class exercises and exam prep
```

## Run

Projects under `odevler/` and `mini-projeler/` target **.NET 9**:

```bash
cd 02-programlama-2/odevler/Odev4_SatrancIndeksleyici
dotnet run
```

Projects under `haftalik/` are classic .NET Framework console apps: open the `.sln` in Visual Studio on Windows.

## Topics covered

Control flow and loops · 1D / 2D arrays · `Array` methods · methods, `params`, overloading · value vs reference types · recursion · classes and objects · properties (`get` / `set`) · constructors and copy constructors · static members · operator overloading · indexers · structs · enums

## Author

**Hasan Buğra Kıbık** · Computer Engineering, Balıkesir University
[LinkedIn](https://www.linkedin.com/in/hasan-bu%C4%9Fra-k%C4%B1b%C4%B1k-eng/) · [GitHub](https://github.com/bugra-source)
