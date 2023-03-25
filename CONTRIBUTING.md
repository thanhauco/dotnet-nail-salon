# Contributing to Nail Salon Management System

## Getting Started

1. Fork the repository
2. Clone your fork
3. Create a feature branch
4. Make your changes
5. Submit a pull request

## Development Guidelines

### Code Style
- Follow C# coding conventions
- Use meaningful variable names
- Add XML documentation for public APIs
- Keep methods focused and small

### Commit Messages
Follow conventional commits format:
- `feat:` New feature
- `fix:` Bug fix
- `docs:` Documentation changes
- `style:` Code style changes
- `refactor:` Code refactoring
- `test:` Adding tests
- `chore:` Maintenance tasks

Example:
```
feat: Add customer loyalty program

- Implemented loyalty points tracking
- Added points redemption logic
- Created loyalty tier system
```

### Testing
- Write unit tests for business logic
- Add integration tests for API endpoints
- Ensure >80% code coverage

### Pull Request Process
1. Update documentation
2. Add tests for new features
3. Ensure all tests pass
4. Update CHANGELOG.md
5. Request review from maintainers

## Project Structure
```
NailSalonManager/
├── NailSalonManager.Domain/        # Domain entities and interfaces
├── NailSalonManager.Application/   # Business logic and DTOs
├── NailSalonManager.Infrastructure/ # Data access and external services
├── NailSalonManager.ApiService/    # REST API
├── NailSalonManager.Web/           # Blazor frontend
└── NailSalonManager.AppHost/       # Aspire orchestration
```

## Questions?
Open an issue or contact the maintainers.
