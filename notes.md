# Notes

## Hurdles

- anti-bot detection - need to set a realistic user agent and have headers that are not suspicious
- respect robots.txt
- proxy rotation
- IP blocking - might fail due to IP blocking on our IP address
- rate limiting - might fail due to rate limiting on our IP address
- TLS Fingerprinting
- Consent Form / Cookies
- Decompression

## Top Level Implementation Structure

- http client
  - default headers applied via strategy pattern
  - cookies applied via config (appsettings.json)
  - rate limiting handler
  - decompression handler
- scraping service
- url position finder
- in-memory search history repository
- search service

## Rules

- use no third party libraries in the backend
- use clean architecture and domain driven design principles
- use an in-memory repository to store the search history
- make the code as simple as possible
- use vue 3 with typescript, vite and tailwind css and shadcn-vue to create the frontend

- [common anti-bot measures and how to bypass them](https://techjury.net/research/common-anti-bot-measures-and-how-to-bypass-them/)
  
## Attempts

- make the request with browser fetch and pass the html response to the backend
    - we still face the consent form issue
    - consent form presented based on cookies
    - try attaching cookies to the request - cookies are rejected / blocked by the browser
    - Secure cookies like AEC and NID are not available in the browser fetch
    - how do we get these? - redirect / popup / iframe or manual extraction?
  
- use the frontend to capture the legitimate browser TLS fingerprint and pass it to the backend
  - backend then uses the fingerprint to bypass TLS fingerprinting detection
  - try to impersonate the ja3 hash fingerprint - [impersonating ja3 fingerprints](https://medium.com/cu-cyber/impersonating-ja3-fingerprints-b9f555880e42)

- look at successful tls handshake in first request - use same User-Agent / headers and Cookies to make the request

## Optional Improvements

- create a dashboard to display the search history and trends
- use a database to store the search history
- use entity framework core or dapper
- add swagger
- use serilog
  