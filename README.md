## Notes
BirthdayCollator is currently intended for local development.

The application retrieves information from public sources including Wikipedia.
These services aggressively rate limit requests originating from cloud provider IP
ranges, making a straightforward cloud deployment impractical without additional
caching, alternative data providers, or background synchronization. 


## Highlights

- Aggregates data from multiple public REST APIs
- Coordinates concurrent requests while respecting external rate limits
- Uses Microsoft Semantic Kernel for AI-assisted summaries
- Caches metadata to reduce duplicate API requests
- React front-end with ASP.NET Core backend
- Local orchestration using .NET Aspire
