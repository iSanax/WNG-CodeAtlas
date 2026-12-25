## 1. ModConfig – definicja klasyfikacji
```json
{
  "flower": {
    "format": "$0 ({color})",
    "variant": ["flower|type", "color"]
  },
  "ore": {
    "format": "$0 ({grade})",
    "variant": ["type"]
  }
}
```
ModConfig określa:
- flower, ore – rodzinę obiektów rozpoznawaną po pierwszym członie kodu po game:.
- variant – pola używane do identyfikowania grupy.
- format – szablon nazwy waypointa.
- $0 – miejsce, w którym zostanie wstawiona nazwa wpisana przez gracza w formularzu.
- {grade}, {color} itd. – wartości pobierane z Variant.

## 2. Proces tworzenia waypointa
Przykład: gracz celuje w:
```txt
game:ore-medium-nativecopper-chalk
Variant:
grade = medium
type = nativecopper
rock = andesite
```
Mod pobiera:
- Code
- Variant
- GetPlacedBlockName(capi.World, blockSelection.Position)

Następnie otwiera formularz dodawania waypointa.
    Nazwa: Ruda miedzi rodzimej
    Ikona: icon_copper
    Kolor: #efa803

Podgląd nazwy po zastosowaniu formatu:
    Ruda miedzi rodzimej (medium)

Gracz wpisuje własną nazwę, wybiera ikonę i kolor. Po zapisaniu mod tworzy odpowiednią regułę w ModData.

## 3. ModData – zapisane reguły gracza
Przykładowa struktura:
```json
{
  "icon_edelweiss": {
    "flower": {
      "format": "$0 ({color})",
      "variants": [
        {
          "flower=edelweiss|color=null": {
            "name": "moja_nazwa",
            "color": "#32d67c"
          }
        }
      ]
    }
  },
  "icon_copper": {
    "ore": {
      "format": "$0 ({grade})",
      "variants": [
        {
          "type=nativecopper": {
            "name": "Ruda miedzi rodzimej",
            "color": "#efa803"
          }
        },
        {
          "type=malachite": {
            "name": "Ruda malachitu",
            "color": "#32d67c"
          }
        }
      ]
    }
  }
}
```
Tutaj:
- icon_copper – identyfikator ikony.
- ore|type=nativecopper – klucz klasyfikacji.
- format – zapisany format nazwy.
- color – zapisany kolor waypointa.

ModData nie przechowuje pojedynczych waypointów jako gotowych punktów na mapie, tylko reguły pozwalające automatycznie rozpoznawać kolejne napotkane obiekty.

## 4. Automatyczne rozpoznawanie
Przykładowo gracz wcześniej zapisał:
```json
"ore|type=nativecopper"
```
Później znajduje nowy blok:
```txt
game:ore-rich-nativecopper-chalk
Variant:
grade = rich
type = nativecopper
rock = chalk
```
UserCase:
1. Rozpoznaje rodzinę ore.
2. Pobiera type=nativecopper.
3. Znajduje pasującą regułę w ModData.
4. Pobiera aktualną nazwę bloku.
5. Wstawia ją za $0 i grade za {grade}.
6. Pobiera zapisaną ikonę i kolor.
7. Automatycznie uzupełnia dane waypointa.

Wynik:
Ruda miedzi rodzimej (rich)

## 5. Ważne szczegóły
1. ModConfig nie zawiera danych waypointów gracza. Określa tylko sposób klasyfikacji i formatowania.
2. ModData jest tworzony i uzupełniany przez gracza podczas odkrywania nowych obiektów.
3. variant z ModConfig służy do ustalenia, jakie pola mają identyfikować grupę.
4. Klucz w ModData zawiera konkretne wartości tych pól.
5. Pola niewymienione w variant są ignorowane przy klasyfikacji.
6. format w ModData może różnić się od domyślnego formatu ModConfig, ponieważ gracz może ustawić własną nazwę.
7. Wartości takie jak medium, poor, rich są dynamicznie pobierane z Variant, a nie zapisane na stałe w formacie.
8. flower|type oznacza alternatywne nazwy tego samego pola logicznego, natomiast przecinek w tablicy variant oznacza dodatkowe wymagane pole.