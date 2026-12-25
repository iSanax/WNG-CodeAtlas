## 1. ModConfig – definicja klasyfikacji
```json
{
  "version": 1,
  "block": {
    "flower": {
      "format": "$0 ({color})",
      "variant": ["flower|type", "color"]
    },
    "ore": {
      "format": "$0 ({grade})",
      "variant": ["type"]
    }
  },
  "entity": {}
}
```
ModConfig określa:
- flower, ore – rodzinę obiektów rozpoznawaną po pierwszym członie kodu po game:.
- variant – pola używane do identyfikowania grupy.
- format – szablon nazwy waypointa.
- $0 – miejsce, w którym zostanie wstawiona nazwa wpisana przez gracza w formularzu, po zapisaniu reguły $0 jest zastępowane przez name z dopasowanego wpisu variants.
- {grade}, {color} itd. – wartości pobierane z Variant.

## 2. Proces tworzenia waypointa
Przykład: gracz celuje w:
```txt
game:ore-medium-nativecopper-andesite
```
Variant:
```txt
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
  "version": 1,
  "block": {
    "flower": {
      "format": "$0 ({color})",
      "variants": {
        "flower=edelweiss|color=null": {
          "name": "moja_nazwa",
          "icon": "icon_edelweiss",
          "color": "#32d67c"
        }
      }
    },
    "ore": {
      "format": "$0 ({grade})",
      "variants": {
        "type=nativecopper": {
          "name": "Ruda miedzi rodzimej",
          "icon": "icon_copper",
          "color": "#efa803"
        },
        "type=malachite": {
          "name": "Ruda malachitu",
          "icon": "icon_copper",
          "color": "#32d67c"
        }
      }
    },
    "bonysoil": {
      "format": "$0",
      "variants": {
        "": {
          "name": "Bony soil",
          "icon": "icon_bone",
          "color": "#ffffff"
        }
      }
    }
  },
  "entity": {}
}
```
Tutaj:
- `icon_copper` – identyfikator ikony.
- `ore` - kategoria tuż po np `game:`
- `format` - zapisany format nazwy oraz służy do sprawdzania zmian pliku config
- `type=nativecopper` – klucz klasyfikacji.
- `name` – zapisany format nazwy jest prezentowany za pomocą `$0` w `format`.
- `color` – zapisany kolor waypointa.

ModData nie przechowuje pojedynczych waypointów jako gotowych punktów na mapie, tylko reguły pozwalające automatycznie rozpoznawać kolejne napotkane obiekty.

## 4. Automatyczne rozpoznawanie
Przykładowo gracz wcześniej zapisał:
```json
{
  "version": 1,
  "block": {
    "icon_copper": {
      "ore": {
        "format": "$0 ({grade})",
        "variants": {
          "type=nativecopper": {
            "name": "Ruda miedzi rodzimej",
            "icon": "icon_copper",
            "color": "#efa803"
          }
        }
      }
    }
  }
}
```
Później znajduje nowy blok:
```txt
game:ore-rich-nativecopper-chalk
```
Variant:
```txt
grade = rich
type = nativecopper
rock = chalk
```
Proces rozpoznawania:
1. Mod rozpoznaje rodzinę ore na podstawie kodu bloku.
2. Odczytuje z ModConfig pola klasyfikacji: type.
3. Tworzy klucz type=nativecopper.
4. Znajduje pasujący wpis w variants w ModData.
5. Pobiera zapisaną wartość name: Ruda miedzi rodzimej.
6. Pobiera aktualną wartość grade z Variant: rich.
7. Stosuje format $0 ({grade}).
8. Pobiera nazwe, ikonę i kolor z variantu.
9. Uzupełnia dane waypointa.

Wynik:
Ruda miedzi rodzimej (rich)

## 5. Ważne szczegóły
1. ModConfig nie zawiera danych waypointów gracza. Określa sposób klasyfikacji i formatowania.
2. ModData przechowuje preferencje gracza przypisane do ikon, rodzin i konkretnych kombinacji Variant.
3. `variant` z ModConfig określa pola używane do budowania klucza klasyfikacji.
4. Klucz w `variants` ModData zawiera wartości tych pól.
5. Pola Variant niewymienione w `variant` są ignorowane przy klasyfikacji.
6. `format` jest szablonem nazwy, a `name` przechowuje bazową nazwę wpisaną przez gracza.
7. `$0` jest zastępowane przez `name` z dopasowanego wpisu ModData.
8. `{grade}`, `{color}` i inne placeholdery są zastępowane aktualnymi wartościami z Variant.
9. `flower|type` oznacza alternatywne nazwy tego samego pola logicznego. Pierwsza nazwa jest nazwą kanoniczną używaną w kluczu.
10. Przecinek w tablicy `variant` oznacza dodatkowe wymagane pole (AND).