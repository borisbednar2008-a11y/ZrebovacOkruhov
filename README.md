# Žrebovač maturitných okruhov

Aplikácia na nácvik ústnej maturity zo slovenčiny. Vyžrebuje okruh, odpočíta čas na prípravu a odpoveď a uloží známku. Po odpovedi ukáže kontrolný zoznam bodov, ktoré bolo treba spomenúť, a podľa neho navrhne známku. Okruhy s horšou známkou žrebuje častejšie.

## Spustenie
1. Otvor `ZrebovacOkruhov.sln` vo Visual Studiu 2022.
2. Stlač F5. Projekt používa .NET Framework 4.7.2.

## Vlastné okruhy
Okruh sa dá pridať v okne. Body na spomenutie sa dopisujú v súbore `moje_okruhy.txt` (vedľa spusteného programu, vznikne po prvej zmene alebo známke), keď je aplikácia zavretá. Jeden riadok je jeden okruh, známka a body na spomenutie sú nepovinné:

```
Literatúra;Humanizmus a renesancia;2;Znaky renesancie|Predstavitelia|Hamlet
Jazyk a sloh;Hovorový štýl
```

Do toho istého súboru sa ukladajú aj známky.
