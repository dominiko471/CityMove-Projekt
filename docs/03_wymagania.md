# Specyfikacja wymagań systemowych

## 1. Wymagania funkcjonalne (User Stories)

### US-01: Wyszukiwanie pojazdów na mapie
* *Priorytet MoSCoW:* Must Have
* *Opis:* Jako Użytkownik chcę widzieć dostępne pojazdy w mojej okolicy na interaktywnej mapie, aby szybko znaleźć najbliższy środek transportu.
* *Kryteria akceptacji:*
  * *Given:* Użytkownik posiada włączony moduł GPS i otworzył aplikację.
  * *When:* Wyświetla ekran główny z mapą.
  * *Then:* System prezentuje ikony dostępnych rowerów i hulajnóg z podziałem na typ oraz aktualny poziom naładowania baterii.

### US-02: Odblokowanie pojazdu kodem QR
* *Priorytet MoSCoW:* Must Have
* *Opis:* Jako Użytkownik chcę zeskanować kod QR umieszczony na pojeździe, aby go odblokować i rozpocząć przejazd.
* *Kryteria akceptacji:*
  * *Given:* Użytkownik ma aktywne konto, podpiętą metodę płatności (min. 10 PLN) i stoi przy dostępnym pojeździe.
  * *When:* Skanuje poprawny kod QR pojazdu.
  * *Then:* Zamek pojazdu zostaje odblokowany w ciągu maksymalnie 3 sekund, a w aplikacji uruchamia się licznik czasu przejazdu.

### US-03: Zakończenie przejazdu w strefie parkowania
* *Priorytet MoSCoW:* Must Have
* *Opis:* Jako Użytkownik chcę zakończyć przejazd i zablokować pojazd, aby zatrzymać naliczanie opłat.
* *Kryteria akceptacji:*
  * *Given:* Użytkownik znajduje się w trakcie aktywnego przejazdu wewnątrz dozwolonej strefy na mapie.
  * *When:* Zatrzymuje pojazd i zatwierdza opcję „Zakończ przejazd”.
  * *Then:* System blokuje zamek, kończy sesję, oblicza koszt na podstawie cennika i obciąża konto użytkownika.

### US-04: Zgłoszenie usterki pojazdu
* *Priorytet MoSCoW:* Should Have
* *Opis:* Jako Użytkownik chcę zgłosić uszkodzenie pojazdu (np. przebitą oponę, niesprawny hamulec), aby nie ponosić kosztów za wadliwy sprzęt i ostrzec innych.
* *Kryteria akceptacji:*
  * *Given:* Użytkownik wybrał pojazd lub jest w trakcie przejazdu.
  * *When:* Wybiera opcję „Zgłoś usterkę”, zaznacza kategorię problemu i wysyła formularz.
  * *Then:* System przerywa ewentualny przejazd, zmienia status pojazdu na „W serwisie” (ukrywając go na mapie klientów) i generuje zlecenie dla serwisanta.

### US-05: Czasowa rezerwacja pojazdu
* *Priorytet MoSCoW:* Should Have
* *Opis:* Jako Użytkownik chcę zarezerwować wybrany pojazd na 10 minut, aby mieć pewność, że nikt inny go nie wypożyczy, zanim do niego dojdę.
* *Kryteria akceptacji:*
  * *Given:* Pojazd ma status „Dostępny”.
  * *When:* Użytkownik klika „Rezerwuj”.
  * *Then:* Pojazd zmienia status na „Zarezerwowany” na 10 minut; jeśli po tym czasie nie zostanie zeskanowany, wraca do puli dostępnych.

### US-06: Zarządzanie strefami parkowania i zakazu
* *Priorytet MoSCoW:* Must Have
* *Opis:* Jako Administrator chcę rysować i edytować wielokąty stref na mapie, aby kontrolować obszar działania floty.
* *Kryteria akceptacji:*
  * *Given:* Administrator jest zalogowany do panelu webowego.
  * *When:* Zapisuje nową strefę dozwolonego parkowania lub strefę dodatkowej opłaty.
  * *Then:* Nowe granice geograficzne są natychmiast aktualizowane w bazie danych i widoczne w aplikacji mobilnej.

### US-07: Podgląd pojazdów wymagających serwisu lub ładowania
* *Priorytet MoSCoW:* Must Have
* *Opis:* Jako Serwisant chcę widzieć listę i mapę pojazdów z baterią poniżej 15% lub zgłoszoną awarią, aby zaplanować trasę serwisową.
* *Kryteria akceptacji:*
  * *Given:* Serwisant jest zalogowany do widoku technicznego.
  * *When:* Otwiera panel floty.
  * *Then:* System wyświetla przefiltrowane pojazdy wymagające interwencji wraz z ich ostatnią znaną pozycją GPS.

### US-08: Historia przejazdów i faktury
* *Priorytet MoSCoW:* Could Have
* *Opis:* Jako Użytkownik chcę przeglądać historię swoich przejazdów wraz z trasą i kwotą, aby kontrolować wydatki.
* *Kryteria akceptacji:*
  * *Given:* Użytkownik zakończył co najmniej jeden przejazd.
  * *When:* Wchodzi w zakładkę „Historia”.
  * *Then:* System wyświetla listę przejazdów z datą, czasem trwania, dystansem i pobraną kwotą.

## 2. Wymagania niefunkcjonalne
* *Wydajność:* Czas odpowiedzi API dla operacji krytycznych (odblokowanie zamka, zakończenie przejazdu) nie może przekraczać 500 ms (95. percentyl).
* *Dostępność:* System musi zapewniać dostępność na poziomie minimum 99,9% w skali miesiąca.
* *Bezpieczeństwo:* Cała komunikacja między aplikacją mobilną, modułami IoT a serwerem musi być szyfrowana protokołem TLS 1.3. Dane kart płatniczych nie są przechowywane lokalnie (zgodność ze standardem PCI-DSS poprzez zewnętrznego operatora).
* *Skalowalność:* Architektura musi umożliwiać jednoczesną obsługę do 10 000 aktywnych pojazdów wysyłających telemetrię GPS co 10 sekund.
* *Niezawodność danych:* W przypadku chwilowej utraty zasięgu GSM przez pojazd, moduł IoT musi buforować zdarzenia lokalnie i zsynchronizować je natychmiast po odzyskaniu połączenia.
