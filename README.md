\# Minutnik



Minutnik pracy i przerwy zrobiony w Avalonii (C#) z pomocą agenta.

Historia skończonych cykli (lista w oknie) jest dopisana własną ręką.



\## Liczby z lekcji (sprawdzone 17.12.2026)



\- Pierwsza wiadomość do agenta po polsku: 163 tokeny (461 znaków).

\- Ta sama wiadomość po angielsku: 99 tokenów (457 znaków).

\- Narzędzie: Tokenizer Playground (huggingface.co/spaces/Xenova/the-tokenizer-playground),

&#x20; tokenizer gpt-4 / gpt-3.5-turbo. To nie jest tokenizer modelu agenta,

&#x20; więc liczby są orientacyjne.

\- Okno kontekstu modelu (Grok 4.7): 256 tys. tokenów standardowo, do 500 tys. w trybie długiego kontekstu (https://cursor.com/docs/models/grok-4-7), sprawdzone 17.12.2026.

\- Maksymalna długość odpowiedzi modelu: nie znalazłam, dokumentacja jej nie podaje (sprawdzone 17.12.2026).

\## Próba z wartością 25,5 i 25.5

\- Wpisałam 25,5 w pole Praca i kliknęłam w pole Przerwa. W polu zostało: 26. Zegar pokazał: 25:00. 

\- Wpisałam 25.5 w pole Praca i kliknęłam w pole Przerwa. W polu zostało: 25. Zegar pokazał: 25:00.

