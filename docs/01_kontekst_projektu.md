# Kontekst projektu: System wypożyczania miejskich rowerów i hulajnóg (CityMove)

## 1. Opis i wizja systemu
CityMove to zintegrowana platforma mobilno-webowa umożliwiająca krótkoterminowy najem pojazdów mikromobilności miejskiej: rowerów tradycyjnych, rowerów ze wspomaganiem elektrycznym (e-bike) oraz hulajnóg elektrycznych. Celem systemu jest zapewnienie mieszkańcom szybkiego, ekologicznego i taniego transportu na tzw. „ostatniej mili” bez konieczności korzystania z fizycznych stacji dokujących (system typu free-floating z wyznaczonymi strefami parkowania).

Aplikacja mobilna pozwala użytkownikom lokalizować dostępne pojazdy na mapie w czasie rzeczywistym, odblokowywać je za pomocą kodu QR, monitorować czas oraz koszt przejazdu, a także dokonywać bezgotówkowych rozliczeń po zakończeniu podróży. System wspiera również pracę zespołów serwisowych poprzez automatyczne raportowanie niskiego poziomu baterii i usterek technicznych.

## 2. Lista aktorów

* **Użytkownik (Klient):** Osoba korzystająca z aplikacji mobilnej w celu wyszukania, rezerwacji, wypożyczenia oraz zwrotu pojazdu, a także zarządzania swoim portfelem i zgłaszania usterek.
* **Serwisant:** Pracownik terenowy odpowiedzialny za relokację pojazdów do stref o dużym popycie, wymianę/ładowanie baterii oraz naprawę uszkodzonych jednostek.
* **Administrator:** Pracownik zarządzający systemem z poziomu panelu webowego (konfiguracja stref geograficznych, cenników, zarządzanie flotą i kontami użytkowników).
* **Moduł IoT / GPS Pojazdu (Aktor systemowy):** Wbudowany sterownik komunikujący się z serwerem (wysyłanie współrzędnych GPS, poziomu baterii, stanu blokady zamka oraz odbieranie komend odblokowania/zablokowania).
* **Bramka Płatności (Aktor zewnętrzny):** Zewnętrzny operator finansowy obsługujący doładowania konta, autoryzację kart płatniczych oraz automatyczne obciążenia za przejazdy.