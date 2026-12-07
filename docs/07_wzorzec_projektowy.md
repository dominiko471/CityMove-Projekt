# Uzasadnienie wyboru wzorca projektowego: Strategia (Strategy)

## 1. Rozwiązywany problem
W systemie wypożyczania pojazdów miejskich występują różne kategorie sprzętu (rowery tradycyjne, rowery elektryczne, hulajnogi), a każda z nich podlega odmiennym zasadom naliczania opłat:
* **Rower tradycyjny:** brak opłaty startowej, pierwsze 20 minut darmowe, następnie 0,15 PLN za każdą rozpoczętą minutę.
* **Rower elektryczny (e-bike):** opłata startowa 2,50 PLN + 0,45 PLN za minutę jazdy.
* **Hulajnoga elektryczna:** opłata startowa 3,00 PLN + 0,60 PLN za minutę jazdy + opcjonalna dopłata za postój poza strefą.

Umieszczenie wszystkich reguł obliczeniowych wewnątrz jednej klasy rozliczeniowej za pomocą rozbudowanych instrukcji warunkowych (`if/else` lub `switch`) łamałoby zasadę otwarte-zamknięte (Open/Closed Principle). Każde dodanie nowego typu pojazdu lub promocji (np. taryfy nocnej) wymagałoby modyfikacji rdzenia logiki rozliczeniowej i stwarzało ryzyko wprowadzenia błędów w istniejących kalkulacjach.

## 2. Miejsce zastosowania w systemie
Wzorzec został zastosowany w **module wypożyczeń i rozliczeń** (warstwa logiki biznesowej / domeny). Odpowiada on za wyliczenie końcowej kwoty do zapłaty w momencie zakończenia przejazdu przez użytkownika lub podczas symulacji kosztu trasy.

## 3. Uzasadnienie wyboru
Wzorzec **Strategia** pozwala wyodrębnić każdy algorytm obliczania ceny do osobnej, niezależnej klasy implementującej wspólny interfejs `IPricingStrategy`. Klasa kontekstu (`RentalCostCalculator`) nie zna szczegółów obliczeń – deleguje je do aktualnie przypisanej strategii. 

Rozwiązanie to zapewnia:
1. Łatwą rozbudowę systemu o nowe cenniki i pojazdy bez ingerencji w kod kalkulatora.
2. Możliwość zmiany sposobu naliczania opłat w czasie rzeczywistym (np. przełączenie na strategię taryfy nocnej).
3. Pełną izolację logiki biznesowej od bazy danych i interfejsu użytkownika, co pozwala na proste pisanie testów jednostkowych (TDD) dla każdego cennika osobno.